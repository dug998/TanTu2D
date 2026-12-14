using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.Item;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Item;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Giao diện Cường hóa trang bị tạm (IMGUI): tự tìm NPC chức năng UPGRADE trong 3 ô (quét 4 lần/giây),
    /// hiện nút "Cường hóa · &lt;tên NPC&gt;" góc phải, đi xa tự đóng; chọn trang bị đang mặc hoặc trong túi,
    /// tính tỉ lệ / đá / phí từ EnhanceRules và khóa nút 0,5 giây sau mỗi lần bấm.
    /// </summary>
    public sealed class EnhanceGui
    {
        private const float RefWidth = 1280f;
        private const float RefHeight = 720f;
        private const float ScanIntervalSeconds = 0.25f;
        private const float InteractRangeTiles = 3f;
        private const float ButtonLockSeconds = 0.5f;
        private const string FuncUpgrade = "UPGRADE";
        private const string CucPhamLtItemId = "MAT_CUCPHAM_LT";

        private const float OpenButtonX = RefWidth - 312f;
        private const float OpenButtonY = 132f;
        private const float OpenButtonWidth = 300f;
        private const float OpenButtonHeight = 34f;

        private const float PanelWidth = 660f;
        private const float PanelHeight = 440f;
        private const float RowHeight = 36f;
        private const float BorderWidth = 2f;

        private static readonly Color PanelBackColor = new Color(0.08f, 0.10f, 0.12f, 0.94f);
        private static readonly Color SubPanelBackColor = new Color(0.11f, 0.14f, 0.16f, 0.92f);
        private static readonly Color RowSelectedColor = new Color(0.24f, 0.28f, 0.34f, 0.96f);
        private static readonly Color TextLightColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        private static readonly Color TextSubColor = new Color(0.76f, 0.80f, 0.84f, 1f);
        private static readonly Color LackColor = new Color(1f, 0.42f, 0.36f, 1f);
        private static readonly Color OkColor = new Color(0.45f, 0.92f, 0.52f, 1f);
        private static readonly Color FailTextColor = new Color(0.74f, 0.76f, 0.80f, 1f);

        private readonly List<ItemView> _equips = new List<ItemView>(24);
        private readonly List<string> _equipLabels = new List<string>(24);

        private WorldView _subscribedWorld;
        private ClientNpcRow _nearNpc;
        private string _nearNpcButtonText = "";
        private string _panelTitle = "Cường hóa";
        private float _nextScanAt;
        private bool _open;
        private long _selectedUid;
        private float _lockedUntil;
        private Vector2 _listScroll;

        private int _cachedInvVersion = -1;
        private long _cachedDetailUid = -1L;
        private int _cachedDetailVersion = -1;

        private ItemView _selectedItem;
        private string _detailName = "";
        private Color _detailNameColor = Color.white;
        private string _detailTierText = "";
        private string _detailLevelText = "";
        private string _detailRateText = "";
        private string _detailAccumText = "";
        private string _detailStoneText = "";
        private bool _hasEnoughStone;
        private string _detailExtraMatText = "";
        private bool _hasEnoughExtraMat = true;
        private string _detailFeeText = "";
        private bool _hasEnoughFee;
        private string _detailFailText = "";
        private bool _isMaxLevel;

        private string _resultText = "";
        private Color _resultColor = Color.white;

        private GUIStyle _titleStyle;
        private GUIStyle _listItemStyle;
        private GUIStyle _detailTitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _resultStyle;

        public bool IsOpen => _open;

        /// <summary>Đóng khung cường hóa ngay lập tức.</summary>
        public void Close()
        {
            _open = false;
            _resultText = "";
        }

        /// <summary>Quét NPC UPGRADE gần nhất (4 lần/giây); tự đóng nếu đi xa quá 3 ô hoặc đổi bản đồ.</summary>
        public void Tick(WorldView world)
        {
            EnsureSubscribed(world);
            if (world == null || !world.HasSelf || world.Kiep.Active || world.IsSelfDead)
            {
                _nearNpc = null;
                Close();
                return;
            }

            float now = Time.unscaledTime;
            if (now < _nextScanAt)
            {
                return;
            }

            _nextScanAt = now + ScanIntervalSeconds;
            ClientNpcRow found = FindNearestUpgradeNpc(world.MapId, world.SelfPosition);
            if (found != _nearNpc)
            {
                _nearNpc = found;
                _nearNpcButtonText = found != null ? $"Cường hóa · {found.Ten}" : "";
                _panelTitle = found != null ? $"Cường hóa · {found.Ten}" : "Cường hóa";
            }

            if (_open && _nearNpc == null)
            {
                Close();
            }
        }

        /// <summary>Vẽ nút mở cường hóa ở góc phải và khung cường hóa khi đang mở.</summary>
        public void Draw(WorldView world, ShopGui shop)
        {
            if (world == null || world.Kiep.Active || world.IsSelfDead || world.Inventory == null)
            {
                return;
            }

            EnsureSubscribed(world);
            EnsureStyles();

            if (_nearNpc != null)
            {
                if (GUI.Button(new Rect(OpenButtonX, OpenButtonY, OpenButtonWidth, OpenButtonHeight), _nearNpcButtonText))
                {
                    _open = !_open;
                    _resultText = "";
                    if (_open)
                    {
                        shop?.Close();
                    }
                }
            }

            if (!_open)
            {
                return;
            }

            RefreshEquipList(world.Inventory);
            RefreshSelectedDetails(world.Inventory);

            float panelX = (RefWidth - PanelWidth) * 0.5f;
            float panelY = (RefHeight - PanelHeight) * 0.5f - 10f;
            var panel = new Rect(panelX, panelY, PanelWidth, PanelHeight);

            DrawRect(panel, PanelBackColor);
            DrawBorder(panel, BorderWidth, ItemColors.HoanMyGold);

            DrawColoredLabel(new Rect(panel.x + 12f, panel.y + 8f, panel.width - 104f, 26f), _panelTitle, _titleStyle, ItemColors.HoanMyGold);
            if (GUI.Button(new Rect(panel.xMax - 84f, panel.y + 6f, 74f, 28f), "Đóng"))
            {
                Close();
                return;
            }

            float contentY = panel.y + 42f;
            float contentH = panel.height - 54f;
            var listRect = new Rect(panel.x + 12f, contentY, 264f, contentH);
            var detailRect = new Rect(listRect.xMax + 10f, contentY, panel.xMax - 12f - (listRect.xMax + 10f), contentH);

            DrawEquipList(listRect);
            DrawEnhancePanel(detailRect);
        }

        private void DrawEquipList(Rect rect)
        {
            DrawRect(rect, SubPanelBackColor);
            if (_equips.Count == 0)
            {
                DrawColoredLabel(new Rect(rect.x + 10f, rect.y + 14f, rect.width - 20f, 40f), "Chưa có trang bị nào.", _bodyStyle, TextSubColor);
                return;
            }

            var scrollArea = new Rect(rect.x + 6f, rect.y + 6f, rect.width - 12f, rect.height - 12f);
            float contentH = Mathf.Max(scrollArea.height - 4f, _equips.Count * (RowHeight + 4f));
            var contentRect = new Rect(0f, 0f, scrollArea.width - 16f, contentH);

            _listScroll = GUI.BeginScrollView(scrollArea, _listScroll, contentRect);
            for (int i = 0; i < _equips.Count; i++)
            {
                ItemView eq = _equips[i];
                var rowRect = new Rect(0f, i * (RowHeight + 4f), contentRect.width, RowHeight);
                bool selected = eq.Uid == _selectedUid;
                DrawRect(rowRect, selected ? RowSelectedColor : PanelBackColor);

                Color phamCol = ItemColors.GetPhamColor(eq.Pham);
                DrawBorder(rowRect, selected ? 2f : 1f, phamCol);

                if (GUI.Button(rowRect, GUIContent.none, GUIStyle.none))
                {
                    _selectedUid = eq.Uid;
                    _resultText = "";
                }

                DrawColoredLabel(new Rect(rowRect.x + 8f, rowRect.y + 2f, rowRect.width - 14f, rowRect.height - 4f), _equipLabels[i], _listItemStyle, phamCol);
            }

            GUI.EndScrollView();
        }

        private void DrawEnhancePanel(Rect rect)
        {
            DrawRect(rect, SubPanelBackColor);
            float x = rect.x + 14f;
            float w = rect.width - 28f;
            float y = rect.y + 12f;

            if (_selectedItem == null)
            {
                DrawColoredLabel(new Rect(x, y, w, 40f), "Chọn một trang bị ở danh sách bên trái.", _bodyStyle, TextSubColor);
                return;
            }

            DrawColoredLabel(new Rect(x, y, w, 26f), _detailName, _detailTitleStyle, _detailNameColor);
            y += 26f;

            DrawColoredLabel(new Rect(x, y, w, 20f), _detailTierText, _bodyStyle, TextSubColor);
            y += 28f;

            DrawColoredLabel(new Rect(x, y, w, 26f), _detailLevelText, _detailTitleStyle, ItemColors.HoanMyGold);
            y += 32f;

            if (!_isMaxLevel)
            {
                DrawColoredLabel(new Rect(x, y, w, 22f), _detailRateText, _bodyStyle, TextLightColor);
                y += 24f;

                DrawColoredLabel(new Rect(x, y, w, 22f), _detailAccumText, _bodyStyle, ItemColors.HoanMyGold);
                y += 26f;

                DrawColoredLabel(new Rect(x, y, w, 22f), _detailStoneText, _bodyStyle, _hasEnoughStone ? OkColor : LackColor);
                y += 24f;

                if (_detailExtraMatText.Length > 0)
                {
                    DrawColoredLabel(new Rect(x, y, w, 22f), _detailExtraMatText, _bodyStyle, _hasEnoughExtraMat ? OkColor : LackColor);
                    y += 24f;
                }

                DrawColoredLabel(new Rect(x, y, w, 22f), _detailFeeText, _bodyStyle, _hasEnoughFee ? TextLightColor : LackColor);
                y += 24f;

                DrawColoredLabel(new Rect(x, y, w, 22f), _detailFailText, _bodyStyle, TextSubColor);
                y += 30f;
            }

            if (_resultText.Length > 0)
            {
                DrawColoredLabel(new Rect(x, rect.yMax - 86f, w, 28f), _resultText, _resultStyle, _resultColor);
            }

            bool coolingDown = Time.unscaledTime < _lockedUntil;
            GUI.enabled = !_isMaxLevel && !coolingDown;
            string btnLabel = _isMaxLevel ? "Đã tối đa" : (coolingDown ? "Đang cường hóa…" : "Cường hóa");
            if (GUI.Button(new Rect(x, rect.yMax - 48f, w, 38f), btnLabel))
            {
                _lockedUntil = Time.unscaledTime + ButtonLockSeconds;
                _resultText = "";
                NetClient.Instance.Request(
                    Op.Enhance,
                    new EnhanceReq { Uid = _selectedItem.Uid, Charms = Array.Empty<string>() },
                    null);
            }

            GUI.enabled = true;
        }

        private void RefreshEquipList(InventoryState inv)
        {
            if (_cachedInvVersion == inv.Version)
            {
                return;
            }

            _cachedInvVersion = inv.Version;
            inv.FillAllEquips(_equips);
            _equipLabels.Clear();

            bool foundSelected = false;
            for (int i = 0; i < _equips.Count; i++)
            {
                ItemView eq = _equips[i];
                if (eq.Uid == _selectedUid)
                {
                    foundSelected = true;
                }

                string prefix = eq.Loc == (byte)ItemLocation.Mac ? "[Mặc] " : "";
                string enh = eq.Enhance > 0 ? $" +{eq.Enhance}" : "";
                _equipLabels.Add($"{prefix}{ClientData.GetItemDisplayName(eq)}{enh}");
            }

            if (!foundSelected)
            {
                _selectedUid = _equips.Count > 0 ? _equips[0].Uid : 0L;
            }
        }

        private void RefreshSelectedDetails(InventoryState inv)
        {
            if (_cachedDetailUid == _selectedUid && _cachedDetailVersion == inv.Version)
            {
                return;
            }

            _cachedDetailUid = _selectedUid;
            _cachedDetailVersion = inv.Version;

            if (_selectedUid == 0L || !inv.TryGet(_selectedUid, out _selectedItem) || _selectedItem == null || string.IsNullOrEmpty(_selectedItem.EqSlot))
            {
                _selectedItem = null;
                return;
            }

            _detailName = ClientData.GetItemDisplayName(_selectedItem);
            _detailNameColor = ItemColors.GetPhamColor(_selectedItem.Pham);
            _detailTierText = $"Bậc {_selectedItem.Bac} · {EquipNames.GetSlotName(_selectedItem.EqSlot)} ({ItemColors.GetPhamName(_selectedItem.Pham)})";

            int cur = _selectedItem.Enhance;
            if (cur >= EnhanceRules.MaxLevel)
            {
                _isMaxLevel = true;
                _detailLevelText = $"Mức hiện tại: +{cur} (Tối đa)";
                return;
            }

            _isMaxLevel = false;
            int target = cur + 1;
            _detailLevelText = $"+{cur}  →  +{target}";

            EquipTables tables = ClientData.EquipTables;
            if (tables.TryGetEnhance(target, out EnhanceRow row))
            {
                int rateBp = EnhanceRules.FinalRateBp(row, _selectedItem.EnhanceAccumBp, 0);
                _detailRateText = $"Tỉ lệ thành công: {rateBp / 100f:0.#}%";
                _detailAccumText = $"Tích lũy: +{_selectedItem.EnhanceAccumBp / 100f:0.#}%";

                string stoneId = EnhanceRules.StoneId(row);
                int haveStone = inv.CountOf(stoneId);
                _hasEnoughStone = haveStone >= 1;
                _detailStoneText = $"Đá cần: {ClientData.GetItemDisplayName(stoneId)} ({haveStone}/1)";

                if (row.CucPhamLinhThach > 0)
                {
                    int haveCp = inv.CountOf(CucPhamLtItemId);
                    _hasEnoughExtraMat = haveCp >= row.CucPhamLinhThach;
                    _detailExtraMatText = $"{ClientData.GetItemDisplayName(CucPhamLtItemId)}: {haveCp}/{row.CucPhamLinhThach}";
                }
                else
                {
                    _hasEnoughExtraMat = true;
                    _detailExtraMatText = "";
                }

                long fee = EnhanceRules.Fee(tables, row, _selectedItem.Bac);
                _hasEnoughFee = inv.Lt + inv.LtKhoa >= fee;
                _detailFeeText = $"Phí: {ItemColors.FormatNumber(fee)} linh thạch";
                _detailFailText = FormatFailRule(row.ThatBai);
            }
            else
            {
                _detailRateText = "";
                _detailAccumText = "";
                _detailStoneText = "";
                _detailExtraMatText = "";
                _detailFeeText = "";
                _detailFailText = "";
            }
        }

        private void EnsureSubscribed(WorldView world)
        {
            if (ReferenceEquals(_subscribedWorld, world))
            {
                return;
            }

            if (_subscribedWorld != null)
            {
                _subscribedWorld.Enhanced -= HandleEnhanced;
                _subscribedWorld.ErrorReceived -= HandleError;
            }

            _subscribedWorld = world;
            if (_subscribedWorld != null)
            {
                _subscribedWorld.Enhanced += HandleEnhanced;
                _subscribedWorld.ErrorReceived += HandleError;
            }
        }

        private void HandleEnhanced(EnhanceOk ok)
        {
            if (ok == null || !_open)
            {
                return;
            }

            if (ok.Success)
            {
                _resultText = $"+{ok.Level} thành công!";
                _resultColor = ItemColors.HoanMyGold;
            }
            else
            {
                _resultText = $"Thất bại (hiện tại +{ok.Level})";
                _resultColor = FailTextColor;
            }
        }

        private void HandleError(string code)
        {
            if (!_open || string.IsNullOrEmpty(code))
            {
                return;
            }

            _resultText = ClientData.Error(code);
            _resultColor = LackColor;
        }

        private static string FormatFailRule(string thatBai)
        {
            if (string.Equals(thatBai, "TUT_1", StringComparison.OrdinalIgnoreCase))
            {
                return "Thất bại: Tụt 1 mức";
            }

            if (string.Equals(thatBai, "VE_12", StringComparison.OrdinalIgnoreCase))
            {
                return "Thất bại: Về +12";
            }

            return "Thất bại: Giữ nguyên mức";
        }

        private static ClientNpcRow FindNearestUpgradeNpc(string mapId, Vector2 playerPos)
        {
            IReadOnlyList<ClientNpcRow> npcs = ClientData.NpcsOf(mapId);
            float bestSqr = InteractRangeTiles * InteractRangeTiles;
            ClientNpcRow nearest = null;

            for (int i = 0; i < npcs.Count; i++)
            {
                ClientNpcRow npc = npcs[i];
                if (!npc.HasFunction(FuncUpgrade))
                {
                    continue;
                }

                float dx = npc.WorldX - playerPos.x;
                float dy = npc.WorldY - playerPos.y;
                float sqr = dx * dx + dy * dy;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    nearest = npc;
                }
            }

            return nearest;
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };

            _listItemStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 13,
                fontStyle = FontStyle.Bold
            };

            _detailTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };

            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 14
            };

            _resultStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }

        private static void DrawRect(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawBorder(Rect rect, float thickness, Color color)
        {
            DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
            DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
            DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
            DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
        }

        private static void DrawColoredLabel(Rect rect, string text, GUIStyle style, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.Label(rect, text, style);
            GUI.color = old;
        }
    }
}
