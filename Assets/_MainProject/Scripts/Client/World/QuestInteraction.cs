using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.Net;
using Game.Shared.Map;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.World
{
    internal sealed class QuestInteraction
    {
        private readonly List<Vec2> _path = new List<Vec2>();
        private WorldView _world;
        private NpcView _destination;
        private int _point;
        private float _deadline;
        private Vector2 _lastPosition;
        private int _pending;
        private float _expires;
        private int _version = -1;
        private int _level;
        private string _sect;

        internal QuestJournal Journal { get; } = new QuestJournal();
        internal NpcView Speaker { get; private set; }
        internal NpcTalkOk Reply { get; private set; }
        internal string Error { get; private set; }
        internal bool Waiting => _pending != 0;

        internal void Enter(WorldView world)
        {
            _world = world;
            Journal.Reset();
            Close();
        }

        internal void Close()
        {
            Speaker = null;
            Reply = null;
            Error = null;
            _pending = 0;
            _path.Clear();
            _destination = null;
        }

        internal void MapChanged()
        {
            Close();
            _version = -1;
        }

        private void RefreshNpcs()
        {
            string sect = _world.Skills.SectId;
            if (_version == Journal.Version && _level == _world.Level && _sect == sect) return;
            _version = Journal.Version;
            _level = _world.Level;
            _sect = sect;
            var map = _world.MapView;
            for (int i = 0; i < map.Npcs.Count; i++)
            {
                var row = map.Npcs[i].Row;
                if (!string.IsNullOrEmpty(row.VisibleQuest))
                    map.SetNpcVisible(row.Id, Journal.IsActive(row.VisibleQuest));
                map.SetQuestMark(row.Id, Journal.Mark(row, sect, _level));
            }
        }

        internal void Approach(NpcView npc)
        {
            if (npc == null || !npc.gameObject.activeSelf || Waiting) return;
            if (Vector2.Distance(npc.Position, _world.SelfPosition) <= 3f)
                Talk(npc);
            else
                Walk(npc.Position, npc);
        }

        internal void Walk(Vector2 target, NpcView npc)
        {
            Close();
            var from = _world.SelfPosition;
            var grid = _world.MapView.Grid;
            if (grid == null || !GridPathFinder.TryFindPath(grid, new Vec2(from.x, from.y),
                new Vec2(target.x, target.y), MoveCollision.BodyHalfExtent, _path))
            {
                _world.Notices.Push("Không tìm được đường đi.");
                return;
            }
            _destination = npc;
            _point = 0;
            _lastPosition = from;
            _deadline = Time.unscaledTime + 5f;
        }

        internal byte Tick(byte manual)
        {
            RefreshNpcs();
            if (manual != MoveDir.Stop || _world.Kiep.Active || _world.IsTypingGm)
            {
                Close();
                return manual;
            }
            if (Waiting && Time.unscaledTime > _expires)
            {
                _pending = 0;
                Fail("Phản hồi quá hạn. Hãy kiểm tra tiến độ trước khi thử lại.");
            }
            if (Speaker != null && (!Speaker.gameObject.activeSelf ||
                Vector2.Distance(_world.SelfPosition, Speaker.Position) > 3f)) Close();
            if (_path.Count == 0) return MoveDir.Stop;
            if (_destination != null && Vector2.Distance(_world.SelfPosition, _destination.Position) <= 2.1f)
            {
                Talk(_destination);
                return MoveDir.Stop;
            }
            while (_point < _path.Count)
            {
                Vec2 to = _path[_point];
                Vector2 diff = new Vector2(to.X, to.Y) - _world.SelfPosition;
                if (diff.sqrMagnitude > 0.04f)
                {
                    if ((_world.SelfPosition - _lastPosition).sqrMagnitude >= 0.25f)
                    {
                        _lastPosition = _world.SelfPosition;
                        _deadline = Time.unscaledTime + 5f;
                    }
                    if (Time.unscaledTime > _deadline)
                    {
                        Close();
                        _world.Notices.Push("Đường đi bị chặn.");
                        return MoveDir.Stop;
                    }
                    return MoveDir.FromVector(diff.x, diff.y);
                }
                _point++;
                _deadline = Time.unscaledTime + 5f;
            }
            Close();
            return MoveDir.Stop;
        }

        private void Talk(NpcView npc)
        {
            Close();
            Speaker = npc;
            npc.FacePlayer(_world.SelfPosition.x);
            Send(Op.NpcTalk, new NpcTalkReq { NpcId = npc.Row.Id });
        }

        internal void Act(string op, string id)
        {
            if (Waiting) return;
            switch (op)
            {
                case Op.QuestAccept: Send(op, new QuestAcceptReq { QuestId = id }); break;
                case Op.QuestSubmit: Send(op, new QuestSubmitReq { QuestId = id }); break;
                case Op.NpcTeleport:
                    if (Speaker != null) Send(op, new NpcTeleportReq { NpcId = Speaker.Row.Id, MapId = id });
                    break;
            }
        }

        private void Send(string op, IMessage message)
        {
            Error = null;
            _expires = Time.unscaledTime + 10;
            _pending = NetClient.Instance.Request(op, message, OnReply);
            if (_pending == 0) Fail("Chưa kết nối máy chủ.");
        }

        private void Fail(string text)
        {
            Error = text;
            if (Speaker == null) _world.Notices.Push(text);
        }

        private void OnReply(PacketHeader header, ByteBuffer body)
        {
            // Đóng hộp thoại hoặc đổi map làm mất hiệu lực yêu cầu cũ.
            if (_pending == 0 || _pending != header.Seq) return;
            _pending = 0;
            if (header.Op == Op.Error)
            {
                Fail(ClientData.Error(PacketCodec.ReadBody<ErrorMsg>(body).Code));
                return;
            }
            if (header.Op == Op.NpcTalk + Op.OkSuffix)
            {
                var talk = PacketCodec.ReadBody<NpcTalkOk>(body);
                if (Speaker != null && Speaker.Row.Id == talk.NpcId) Reply = talk;
                else Close();
                return;
            }
            Close();
        }
    }
}
