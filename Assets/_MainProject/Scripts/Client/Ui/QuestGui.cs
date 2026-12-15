using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Client.Ui
{
    // Màn thử M4 dùng cùng hệ tọa độ 1280×720 với DevLoginGui.
    internal sealed class QuestGui
    {
        private const int PageSize = 3;
        private const string Recruit = "RECRUIT";
        private readonly List<(string op, string id, string label)> _actions =
            new List<(string, string, string)>();
        private static readonly Color Panel = new Color32(46, 58, 54, 248);
        private static readonly Color Gold = new Color32(255, 224, 138, 255);
        private static readonly Color Paper = new Color32(242, 235, 217, 255);
        private static readonly Color Jade = new Color32(46, 74, 68, 255);
        private static readonly Color Copper = new Color32(107, 90, 42, 255);
        private GUIStyle _text;
        private GUIStyle _title;
        private GUIStyle _button;
        private NpcTalkOk _last;
        private int _page;
        private int _index;
        private float _since;
        private bool _whole;

        internal void Tick(WorldView world, bool blocked)
        {
            var interaction = world.Interaction;
            var keys = Keyboard.current;
            if (blocked || world.Kiep.Active || world.IsSelfDead || !world.HasSelf)
            {
                interaction.Close();
                return;
            }
            if (keys == null || world.IsTypingGm) return;
            if (keys.escapeKey.wasPressedThisFrame) interaction.Close();
            else if (keys.eKey.wasPressedThisFrame && interaction.Speaker == null)
                interaction.Approach(world.MapView.FindNearest(world.SelfPosition, 3));
        }

        private void Styles()
        {
            if (_text != null) return;
            _text = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            _text.normal.textColor = Paper;
            _title = new GUIStyle(_text) { fontSize = 20, fontStyle = FontStyle.Bold };
            _title.normal.textColor = Gold;
            _button = new GUIStyle(_text) { alignment = TextAnchor.MiddleCenter };
            _button.hover.textColor = Gold;
            _button.active.textColor = Gold;
        }

        private static void Fill(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private bool Button(Rect rect, string label, bool primary = false)
        {
            Fill(rect, primary ? Gold : new Color32(90, 154, 138, 255));
            Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4), primary ? Copper : Jade);
            return GUI.Button(rect, label, _button);
        }

        internal void Draw(WorldView world, SectGui sect, BagGui bag, ShopGui shop)
        {
            Styles();
            var q = world.Interaction;
            if (q.Speaker != null)
            {
                Dialogue(world, sect, bag, shop);
                return;
            }
            _last = null;
            Tracker(world);
            if (Event.current.type != EventType.MouseDown || Event.current.button != 0) return;
            Camera camera = Camera.main;
            if (camera == null) return;
            Vector2 mouse = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            Vector2 point = camera.ScreenToWorldPoint(new Vector3(mouse.x, Screen.height - mouse.y, 10));
            var npc = world.MapView.FindNearest(point - Vector2.up * 0.8f, 1f);
            if (npc == null) return;
            Event.current.Use();
            q.Approach(npc);
        }

        private void Tracker(WorldView world)
        {
            var q = world.Interaction;
            var journal = q.Journal;
            var entries = journal.Current;
            Fill(new Rect(44, 184, 250, 154), Panel);
            if (!journal.Ready || entries.Count == 0)
            {
                GUI.Label(new Rect(54, 194, 230, 64), journal.Ready ? "Chưa có nhiệm vụ" : "Đang tải nhiệm vụ…", _text);
                return;
            }
            _index = Mathf.Clamp(_index, 0, entries.Count - 1);
            var state = entries[_index];
            var def = ClientData.Quests[state.QuestId];
            ClientData.Objectives.TryGetValue((state.QuestId, state.Step), out var step);
            bool done = state.State == QuestJournal.Complete;
            string detail = done ? "Hoàn thành · Trả nhiệm vụ" : $"{step.text}  {state.Progress}/{state.Target}";
            GUI.Label(new Rect(54, 186, 230, 38), def.name, _title);
            GUI.Label(new Rect(54, 222, 230, 42), detail, _text);
            bool submit = done && def.end.Length == 0;
            string action = submit ? "Trả nhiệm vụ" : "Tự đi tới";
            if (Button(new Rect(44, 266, 162, 72), q.Waiting ? "Đang gửi…" : action, true) && !q.Waiting)
            {
                if (submit) q.Act(Op.QuestSubmit, state.QuestId);
                else Navigate(world, state);
            }
            if (Button(new Rect(218, 266, 76, 72), $"{_index + 1}/{entries.Count}"))
                _index = (_index + 1) % entries.Count;
        }

        private static void Navigate(WorldView world, QuestUpdate state)
        {
            if (!ClientData.Objectives.TryGetValue((state.QuestId, state.Step), out var step)) return;
            var def = ClientData.Quests[state.QuestId];
            bool done = state.State == QuestJournal.Complete;
            string code = done || step.kind == "DELIVER_ITEM" ? def.end : step.target;
            if (step.kind == "CHOOSE_SECT" && !done) code = "NPC_006";
            var npcs = world.MapView.Npcs;
            for (int i = 0; i < npcs.Count; i++)
            {
                var npc = npcs[i];
                if (!npc.gameObject.activeSelf) continue;
                if (QuestJournal.Matches(npc.Row, code, world.Skills.SectId)
                    || (!done && step.kind == "TELEPORT" && npc.Row.HasFunction("TELEPORT")))
                {
                    world.Interaction.Approach(npc);
                    return;
                }
            }
            if (!done && step.map == world.MapId && step.x >= 0 && step.y >= 0)
            {
                world.Interaction.Walk(new Vector2(step.x + 0.5f, ClientData.MapSize(step.map).y - step.y - 0.5f), null);
                return;
            }
            var gates = ClientData.GatesOf(world.MapId);
            for (int i = 0; i < gates.Count; i++)
            {
                if (world.Level < gates[i].Level) continue;
                bool target = !done && gates[i].Destination == step.map;
                if (done)
                {
                    var rows = ClientData.NpcsOf(gates[i].Destination);
                    for (int j = 0; j < rows.Count; j++)
                        if (QuestJournal.Matches(rows[j], code, world.Skills.SectId)) target = true;
                }
                if (!target) continue;
                world.Interaction.Walk(gates[i].Position, null);
                return;
            }
            world.Notices.Push(done ? "Hãy đến NPC trả nhiệm vụ." : step.text);
        }

        private void Options(WorldView world, ClientNpcRow row, NpcTalkOk reply)
        {
            _last = reply;
            _actions.Clear();
            _page = 0;
            _since = Time.unscaledTime;
            _whole = false;
            foreach (NpcQuestOption option in reply.Quests)
            {
                if (option.State == 0) _actions.Add((Op.QuestAccept, option.QuestId, "Nhận · " + option.Name));
                if (option.State == 2) _actions.Add((Op.QuestSubmit, option.QuestId, "Trả · " + option.Name));
            }
            if (row.HasFunction("SECT_SELECT") && !world.Skills.HasSect)
                _actions.Add((Recruit, "", "Chọn tông phái"));
            if (row.HasFunction("SHOP") && row.GetPrimaryShopId().Length > 0)
                _actions.Add((Op.ShopOpen, row.GetPrimaryShopId(), "Cửa hàng"));
            if (row.HasFunction("DUNGEON_ENTRY") && row.ShopId.StartsWith("MAP_", System.StringComparison.Ordinal))
                _actions.Add((Op.NpcTeleport, row.ShopId, ClientData.MapName(row.ShopId)));
            if (!row.HasFunction("TELEPORT")) return;
            if (row.Role == "TRUYENTONG_TONG")
            {
                _actions.Add((Op.NpcTeleport, "MAP_002", ClientData.MapName("MAP_002")));
                return;
            }
            if (world.Skills.HasSect) _actions.Add((Op.NpcTeleport, "SECT_HOME", "Về tông môn"));
            if (row.HasFunction("SECT_GUIDE")) return;
            foreach (var dest in ClientData.Destinations)
                if (dest.id != world.MapId && world.Level >= dest.level)
                    _actions.Add((Op.NpcTeleport, dest.id, ClientData.MapName(dest.id)));
        }

        private void Dialogue(WorldView world, SectGui sect, BagGui bag, ShopGui shop)
        {
            var q = world.Interaction;
            var npc = q.Speaker;
            var reply = q.Reply;
            if (reply != null && reply != _last) Options(world, npc.Row, reply);
            Fill(new Rect(44, 466, 1192, 234), Panel);
            Fill(new Rect(44, 466, 1192, 3), Gold);
            GUI.DrawTexture(new Rect(64, 490, 64, 96), npc.Portrait.texture, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(148, 478, 820, 36), npc.Row.Ten, _title);
            if (Button(new Rect(1116, 484, 100, 64), "Đóng"))
            {
                q.Close();
                return;
            }
            if (q.Waiting || reply == null)
            {
                GUI.Label(new Rect(148, 518, 910, 52), q.Error ?? "Đang chờ phản hồi…", _text);
                return;
            }
            string line = reply.Line ?? "";
            int length = Mathf.FloorToInt((Time.unscaledTime - _since) * 35);
            if (!_whole && length < line.Length) line = line.Substring(0, length);
            if (GUI.Button(new Rect(148, 516, 920, 64), line, _text)) _whole = true;
            string status = q.Error;
            if (status == null)
                foreach (var option in reply.Quests)
                    if (option.State == 1) { status = "Đang làm · " + option.Name; break; }
            GUI.Label(new Rect(148, 578, 920, 32), status ?? "", _text);
            if (_actions.Count > PageSize && Button(new Rect(1080, 612, 136, 72), "Tiếp"))
                _page = (_page + 1) % ((_actions.Count + PageSize - 1) / PageSize);
            for (int i = 0; i < PageSize && _page * PageSize + i < _actions.Count; i++)
            {
                var action = _actions[_page * PageSize + i];
                if (!Button(new Rect(64 + i * 338, 612, 326, 72), action.label, i == 0)) continue;
                if (action.op == Recruit)
                {
                    q.Close();
                    sect.Open();
                }
                else if (action.op == Op.ShopOpen)
                {
                    q.Close();
                    shop.OpenNpc(npc.Row, bag);
                }
                else q.Act(action.op, action.id);
                return;
            }
        }
    }
}
