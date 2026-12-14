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
using UnityEngine.InputSystem;

namespace Game.Client.Ui
{
    /// <summary>
    /// Giao diện Hành trang & Trang bị tạm (IMGUI) mở bằng phím B hoặc nút "Hành trang" cạnh thanh chiêu:
    /// trái 10 ô trang bị, giữa lưới túi 6 cột, phải khung chi tiết (chỉ số chính, dòng phụ + thanh % tối đa, nút Mặc/Tháo/Dùng/Bán),
    /// và dòng linh thạch trên HUD.
    /// </summary>
    public sealed class BagGui
    {
        private const float RefWidth = 1280f;

        private const float HudButtonX = 908f;
        private const float HudButtonY = 656f;
        private const float HudButtonWidth = 132f;
        private const float HudButtonHeight = 44f;

        private const float CurrencyHudX = 644f;
        private const float CurrencyHudY = 64f;
        private const float CurrencyHudWidth = 390f;
        private const float CurrencyHudHeight = 24f;

        private const float PanelWidth = 800f;
        private const float PanelHeight = 476f;
        private const float PanelY = 104f;
        private const float PanelShopX = 468f;
        private const float PanelPad = 12f;

        private const int BagColumns = 6;
        private const float BagCellSize = 54f;
        private const float BagCellGap = 4f;
        private const float EquipCellWidth = 70f;
        private const float EquipCellHeight = 68f;
        private const float EquipCellGap = 6f;
        private const float BorderWidth = 2f;

        private static readonly Color PanelBackColor = new Color(0.08f, 0.10f, 0.12f, 0.94f);
        private static readonly Color SubPanelBackColor = new Color(0.11f, 0.13f, 0.16f, 0.92f);
        private static readonly Color CellBackColor = new Color(0.13f, 0.15f, 0.18f, 0.94f);
        private static readonly Color CellSelectedBackColor = new Color(0.24f, 0.28f, 0.34f, 0.96f);
        private static readonly Color EmptyBorderColor = new Color(0.32f, 0.34f, 0.38f, 0.85f);
        private static readonly Color BarBackColor = new Color(0.05f, 0.06f, 0.08f, 0.90f);
        private static readonly Color BarFillColor = new Color(0.38f, 0.78f, 0.96f, 1f);
        private static readonly Color BarHighFillColor = new Color(1.00f, 0.835f, 0.290f, 1f);
        private static readonly Color TextLightColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        private static readonly Color TextSubColor = new Color(0.76f, 0.80f, 0.84f, 1f);
        private static readonly Color TextMainStatColor = new Color(0.55f, 0.94f, 0.62f, 1f);

        private struct SubStatDisplay
        {
            public string LineText;
            public string DescText;
            public float FillRatio;
            public bool IsSpecial;
        }

        private readonly ItemView[] _equipped = new ItemView[EquipSlots.All.Length];
        private readonly string[] _equipSlotLabels = new string[EquipSlots.All.Length];
        private readonly string[] _equipShortNames = new string[EquipSlots.All.Length];
        private readonly string[] _equipEnhTexts = new string[EquipSlots.All.Length];

        private ItemView[] _bagGrid = Array.Empty<ItemView>();
        private string[] _bagShortNames = Array.Empty<string>();
        private string[] _bagQtyTexts = Array.Empty<string>();
        private string[] _bagEnhTexts = Array.Empty<string>();

        private readonly ItemInstance _tempEquip = new ItemInstance();
        private readonly List<KeyValuePair<string, long>> _mainStatBuf = new List<KeyValuePair<string, long>>(4);
        private readonly List<string> _detailMainStats = new List<string>(4);
        private readonly List<SubStatDisplay> _detailSubs = new List<SubStatDisplay>(6);

        private bool _open;
        private long _selectedUid;
        private int _cachedInvVersion = -1;
        private long _cachedDetailUid = -1L;
        private int _cachedDetailVersion = -1;
        private bool _cachedDetailShopOpen;
        private string _currencyText = "Linh thạch: 0 · khóa: 0";
        private string _bagHeaderText = "Hành trang (0/0)";
        private Vector2 _bagScroll;
        private Vector2 _detailScroll;

        private ItemView _detailItem;
        private string _detailTitle = "";
        private Color _detailTitleColor = Color.white;
        private string _detailSubHeader = "";
        private string _detailQualityText = "";
        private bool _detailIsHoanMy;
        private string _detailExtraLine = "";
        private long _detailSellTotal;
        private string _detailSellBtnText = "";

        private GUIStyle _titleStyle;
        private GUIStyle _sectionStyle;
        private GUIStyle _cellNameStyle;
        private GUIStyle _cellSlotStyle;
        private GUIStyle _cellQtyStyle;
        private GUIStyle _cellEnhStyle;
        private GUIStyle _detailTitleStyle;
        private GUIStyle _detailBodyStyle;
        private GUIStyle _detailSmallStyle;
        private GUIStyle _currencyHudStyle;

        public bool IsOpen => _open;

        public BagGui()
        {
            for (int i = 0; i < EquipSlots.All.Length; i++)
            {
                _equipSlotLabels[i] = EquipNames.GetSlotName(EquipSlots.All[i]);
                _equipShortNames[i] = "";
                _equipEnhTexts[i] = "";
            }
        }

        /// <summary>Mở khung hành trang (ví dụ khi mở cửa hàng NPC để bật chế độ bán).</summary>
        public void Open()
        {
            _open = true;
        }

        /// <summary>Đóng khung hành trang.</summary>
        public void Close()
        {
            _open = false;
        }

        /// <summary>Đọc phím B để bật/tắt hành trang khi đang trong thế giới.</summary>
        public void Tick(WorldView world)
        {
            if (world == null || world.Kiep.Active)
            {
                _open = false;
                return;
            }

            if (world.IsTypingGm)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.bKey.wasPressedThisFrame)
            {
                _open = !_open;
            }
        }

        /// <summary>Vẽ dòng linh thạch nhỏ cạnh khung tu vi trên HUD.</summary>
        public void DrawCurrencyHud(WorldView world)
        {
            if (world == null || world.Kiep.Active || world.Inventory == null)
            {
                return;
            }

            EnsureStyles();
            RefreshInventoryCache(world.Inventory);
            DrawColoredLabel(
                new Rect(CurrencyHudX, CurrencyHudY, CurrencyHudWidth, CurrencyHudHeight),
                _currencyText,
                _currencyHudStyle,
                ItemColors.HoanMyGold);
        }

        /// <summary>Vẽ nút "Hành trang [B]" cạnh thanh chiêu và cửa sổ hành trang khi đang mở.</summary>
        public void Draw(WorldView world, bool shopOpen)
        {
            if (world == null || world.Kiep.Active || world.Inventory == null)
            {
                return;
            }

            EnsureStyles();
            RefreshInventoryCache(world.Inventory);

            if (GUI.Button(new Rect(HudButtonX, HudButtonY, HudButtonWidth, HudButtonHeight), _open ? "Đóng túi [B]" : "Hành trang [B]"))
            {
                _open = !_open;
            }

            if (!_open)
            {
                return;
            }

            RefreshDetailCache(world.Inventory, shopOpen);

            float panelX = shopOpen ? PanelShopX : (RefWidth - PanelWidth) * 0.5f;
            var panel = new Rect(panelX, PanelY, PanelWidth, PanelHeight);
            DrawRect(panel, PanelBackColor);
            DrawBorder(panel, BorderWidth, ItemColors.HoanMyGold);

            string title = shopOpen ? "Hành trang · Chế độ Bán" : "Hành trang & Trang bị";
            DrawColoredLabel(new Rect(panel.x + PanelPad, panel.y + 8f, panel.width - 110f, 26f), title, _titleStyle, ItemColors.HoanMyGold);
            if (GUI.Button(new Rect(panel.xMax - 88f, panel.y + 6f, 76f, 28f), "Đóng"))
            {
                _open = false;
                return;
            }

            float contentY = panel.y + 40f;
            float contentH = panel.height - 76f;

            var equipRect = new Rect(panel.x + PanelPad, contentY, 154f, contentH);
            var bagRect = new Rect(equipRect.xMax + 8f, contentY, 372f, contentH);
            var detailRect = new Rect(bagRect.xMax + 8f, contentY, panel.xMax - PanelPad - (bagRect.xMax + 8f), contentH);

            DrawEquipColumn(equipRect);
            DrawBagColumn(bagRect);
            DrawDetailColumn(detailRect, shopOpen);

            DrawColoredLabel(
                new Rect(panel.x + PanelPad, panel.yMax - 30f, panel.width - PanelPad * 2f, 24f),
                _currencyText,
                _currencyHudStyle,
                ItemColors.HoanMyGold);
        }

        private void DrawEquipColumn(Rect rect)
        {
            DrawRect(rect, SubPanelBackColor);
            DrawColoredLabel(new Rect(rect.x + 6f, rect.y + 4f, rect.width - 12f, 20f), "Trang bị (10 ô)", _sectionStyle, TextSubColor);

            float startX = rect.x + 4f;
            float startY = rect.y + 26f;

            for (int i = 0; i < EquipSlots.All.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                var cell = new Rect(
                    startX + col * (EquipCellWidth + EquipCellGap),
                    startY + row * (EquipCellHeight + EquipCellGap),
                    EquipCellWidth,
                    EquipCellHeight);
                DrawEquipCell(cell, i);
            }
        }

        private void DrawEquipCell(Rect rect, int slotIndex)
        {
            ItemView item = _equipped[slotIndex];
            bool selected = item != null && item.Uid == _selectedUid;
            DrawRect(rect, selected ? CellSelectedBackColor : CellBackColor);

            if (item == null)
            {
                DrawBorder(rect, 1f, EmptyBorderColor);
                DrawColoredLabel(rect, _equipSlotLabels[slotIndex], _cellSlotStyle, TextSubColor);
                return;
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                _selectedUid = item.Uid;
            }

            int pham = InventoryState.ResolveItemPham(item);
            Color phamColor = ItemColors.GetPhamColor(pham);
            bool hoanMy = item.Quality == ItemQuality.HoanMy;

            DrawColoredLabel(new Rect(rect.x + 2f, rect.y + 2f, rect.width - 4f, 14f), _equipSlotLabels[slotIndex], _cellSlotStyle, TextSubColor);
            DrawColoredLabel(new Rect(rect.x + 2f, rect.y + 18f, rect.width - 4f, rect.height - 20f), _equipShortNames[slotIndex], _cellNameStyle, phamColor);

            if (_equipEnhTexts[slotIndex].Length > 0)
            {
                DrawColoredLabel(new Rect(rect.x + 3f, rect.y + 14f, 34f, 15f), _equipEnhTexts[slotIndex], _cellEnhStyle, ItemColors.HoanMyGold);
            }

            if (hoanMy)
            {
                DrawRect(new Rect(rect.xMax - 9f, rect.y + 3f, 6f, 6f), ItemColors.HoanMyGold);
            }

            DrawBorder(rect, BorderWidth, hoanMy ? ItemColors.HoanMyGold : phamColor);
        }

        private void DrawBagColumn(Rect rect)
        {
            DrawRect(rect, SubPanelBackColor);
            DrawColoredLabel(new Rect(rect.x + 8f, rect.y + 4f, rect.width - 16f, 20f), _bagHeaderText, _sectionStyle, TextSubColor);

            int capacity = _bagGrid.Length;
            int rows = Mathf.Max(1, (capacity + BagColumns - 1) / BagColumns);
            float viewW = BagColumns * BagCellSize + (BagColumns - 1) * BagCellGap;
            float viewH = rows * BagCellSize + (rows - 1) * BagCellGap + 4f;

            var scrollArea = new Rect(rect.x + 6f, rect.y + 26f, rect.width - 12f, rect.height - 32f);
            var contentRect = new Rect(0f, 0f, viewW, viewH);

            _bagScroll = GUI.BeginScrollView(scrollArea, _bagScroll, contentRect);
            for (int i = 0; i < capacity; i++)
            {
                int col = i % BagColumns;
                int row = i / BagColumns;
                var cell = new Rect(
                    col * (BagCellSize + BagCellGap),
                    row * (BagCellSize + BagCellGap),
                    BagCellSize,
                    BagCellSize);
                DrawBagCell(cell, i);
            }

            GUI.EndScrollView();
        }

        private void DrawBagCell(Rect rect, int index)
        {
            ItemView item = _bagGrid[index];
            bool selected = item != null && item.Uid == _selectedUid;
            DrawRect(rect, selected ? CellSelectedBackColor : CellBackColor);

            if (item == null)
            {
                DrawBorder(rect, 1f, EmptyBorderColor);
                return;
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                _selectedUid = item.Uid;
            }

            int pham = InventoryState.ResolveItemPham(item);
            Color phamColor = ItemColors.GetPhamColor(pham);
            bool hoanMy = item.Quality == ItemQuality.HoanMy;

            DrawColoredLabel(new Rect(rect.x + 2f, rect.y + 8f, rect.width - 4f, rect.height - 14f), _bagShortNames[index], _cellNameStyle, phamColor);

            if (_bagEnhTexts[index].Length > 0)
            {
                DrawColoredLabel(new Rect(rect.x + 3f, rect.y + 1f, 32f, 14f), _bagEnhTexts[index], _cellEnhStyle, ItemColors.HoanMyGold);
            }

            if (_bagQtyTexts[index].Length > 0)
            {
                DrawColoredLabel(new Rect(rect.x + 2f, rect.yMax - 16f, rect.width - 4f, 15f), _bagQtyTexts[index], _cellQtyStyle, TextLightColor);
            }

            if (hoanMy)
            {
                DrawRect(new Rect(rect.xMax - 9f, rect.y + 3f, 6f, 6f), ItemColors.HoanMyGold);
            }

            DrawBorder(rect, BorderWidth, hoanMy ? ItemColors.HoanMyGold : phamColor);
        }

        private void DrawDetailColumn(Rect rect, bool shopOpen)
        {
            DrawRect(rect, SubPanelBackColor);
            if (_detailItem == null)
            {
                DrawColoredLabel(
                    new Rect(rect.x + 10f, rect.y + 16f, rect.width - 20f, 40f),
                    "Chọn một vật phẩm để xem chi tiết.",
                    _detailBodyStyle,
                    TextSubColor);
                return;
            }

            float innerX = rect.x + 10f;
            float innerW = rect.width - 20f;
            float buttonsH = shopOpen && _detailItem.Loc == (byte)ItemLocation.Tui ? 78f : 42f;

            var scrollArea = new Rect(innerX, rect.y + 8f, innerW, rect.height - buttonsH - 14f);
            float contentH = EstimateDetailContentHeight();
            var contentRect = new Rect(0f, 0f, innerW - 16f, Mathf.Max(scrollArea.height - 4f, contentH));

            _detailScroll = GUI.BeginScrollView(scrollArea, _detailScroll, contentRect);
            float y = 0f;
            float w = contentRect.width;

            DrawColoredLabel(new Rect(0f, y, w, 24f), _detailTitle, _detailTitleStyle, _detailTitleColor);
            y += 24f;

            DrawColoredLabel(new Rect(0f, y, w, 20f), _detailSubHeader, _detailBodyStyle, TextSubColor);
            y += 20f;

            if (_detailQualityText.Length > 0)
            {
                DrawColoredLabel(
                    new Rect(0f, y, w, 20f),
                    _detailQualityText,
                    _detailBodyStyle,
                    _detailIsHoanMy ? ItemColors.HoanMyGold : TextLightColor);
                y += 22f;
            }

            for (int i = 0; i < _detailMainStats.Count; i++)
            {
                DrawColoredLabel(new Rect(0f, y, w, 20f), _detailMainStats[i], _detailBodyStyle, TextMainStatColor);
                y += 20f;
            }

            if (_detailSubs.Count > 0)
            {
                y += 4f;
                for (int i = 0; i < _detailSubs.Count; i++)
                {
                    SubStatDisplay sub = _detailSubs[i];
                    if (sub.IsSpecial)
                    {
                        DrawColoredLabel(new Rect(0f, y, w, 20f), sub.LineText, _detailBodyStyle, ItemColors.Pham4);
                        y += 18f;
                        if (!string.IsNullOrEmpty(sub.DescText))
                        {
                            DrawColoredLabel(new Rect(0f, y, w, 30f), sub.DescText, _detailSmallStyle, TextSubColor);
                            y += 30f;
                        }
                    }
                    else
                    {
                        DrawColoredLabel(new Rect(0f, y, w, 18f), sub.LineText, _detailBodyStyle, TextLightColor);
                        y += 18f;

                        var bar = new Rect(0f, y, w, 6f);
                        DrawRect(bar, BarBackColor);
                        Color fillCol = sub.FillRatio >= 0.9f ? BarHighFillColor : BarFillColor;
                        DrawRect(new Rect(bar.x, bar.y, bar.width * sub.FillRatio, bar.height), fillCol);
                        y += 10f;
                    }
                }
            }

            if (_detailExtraLine.Length > 0)
            {
                y += 6f;
                DrawColoredLabel(new Rect(0f, y, w, 40f), _detailExtraLine, _detailSmallStyle, TextSubColor);
            }

            GUI.EndScrollView();

            DrawDetailActions(rect, innerX, innerW, shopOpen);
        }

        private void DrawDetailActions(Rect rect, float innerX, float innerW, bool shopOpen)
        {
            bool isEquip = !string.IsNullOrEmpty(_detailItem.EqSlot);
            bool inBag = _detailItem.Loc == (byte)ItemLocation.Tui;
            float primaryY = shopOpen && inBag ? rect.yMax - 76f : rect.yMax - 40f;

            if (isEquip && inBag)
            {
                if (GUI.Button(new Rect(innerX, primaryY, innerW, 32f), "Mặc"))
                {
                    NetClient.Instance.Request(Op.ItemEquip, new ItemEquipReq { Uid = _detailItem.Uid }, null);
                }
            }
            else if (isEquip && !inBag)
            {
                if (GUI.Button(new Rect(innerX, primaryY, innerW, 32f), "Tháo"))
                {
                    NetClient.Instance.Request(Op.ItemUnequip, new ItemUnequipReq { Slot = _detailItem.EqSlot }, null);
                }
            }
            else if (!isEquip && inBag)
            {
                if (GUI.Button(new Rect(innerX, primaryY, innerW, 32f), "Dùng"))
                {
                    NetClient.Instance.Request(Op.ItemUse, new ItemUseReq { Uid = _detailItem.Uid, Qty = 1 }, null);
                }
            }

            if (shopOpen && inBag)
            {
                float sellY = rect.yMax - 38f;
                GUI.enabled = _detailSellTotal > 0L;
                if (GUI.Button(new Rect(innerX, sellY, innerW, 32f), _detailSellBtnText))
                {
                    NetClient.Instance.Request(Op.NpcSell, new NpcSellReq { Uids = new[] { _detailItem.Uid } }, null);
                }

                GUI.enabled = true;
            }
        }

        private void RefreshInventoryCache(InventoryState inv)
        {
            if (_cachedInvVersion == inv.Version)
            {
                return;
            }

            _cachedInvVersion = inv.Version;
            _currencyText = $"Linh thạch: {ItemColors.FormatNumber(inv.Lt)} · khóa: {ItemColors.FormatNumber(inv.LtKhoa)}";

            inv.FillEquipped(_equipped);
            for (int i = 0; i < _equipped.Length; i++)
            {
                ItemView eq = _equipped[i];
                _equipShortNames[i] = eq != null ? MakeShortLabel(eq) : "";
                _equipEnhTexts[i] = eq != null && eq.Enhance > 0 ? $"+{eq.Enhance}" : "";
            }

            int cap = Mathf.Max(0, inv.Capacity);
            if (_bagGrid.Length != cap)
            {
                _bagGrid = cap == 0 ? Array.Empty<ItemView>() : new ItemView[cap];
                _bagShortNames = cap == 0 ? Array.Empty<string>() : new string[cap];
                _bagQtyTexts = cap == 0 ? Array.Empty<string>() : new string[cap];
                _bagEnhTexts = cap == 0 ? Array.Empty<string>() : new string[cap];
            }

            inv.FillBagGrid(_bagGrid);
            int used = 0;
            for (int i = 0; i < _bagGrid.Length; i++)
            {
                ItemView it = _bagGrid[i];
                if (it != null)
                {
                    used++;
                    _bagShortNames[i] = MakeShortLabel(it);
                    _bagQtyTexts[i] = it.Qty > 1 ? $"{it.Qty}" : "";
                    _bagEnhTexts[i] = it.Enhance > 0 ? $"+{it.Enhance}" : "";
                }
                else
                {
                    _bagShortNames[i] = "";
                    _bagQtyTexts[i] = "";
                    _bagEnhTexts[i] = "";
                }
            }

            _bagHeaderText = $"Hành trang ({used}/{cap})";
        }

        private void RefreshDetailCache(InventoryState inv, bool shopOpen)
        {
            if (_cachedDetailUid == _selectedUid
                && _cachedDetailVersion == inv.Version
                && _cachedDetailShopOpen == shopOpen)
            {
                return;
            }

            _cachedDetailUid = _selectedUid;
            _cachedDetailVersion = inv.Version;
            _cachedDetailShopOpen = shopOpen;
            _detailMainStats.Clear();
            _detailSubs.Clear();

            if (_selectedUid == 0L || !inv.TryGet(_selectedUid, out _detailItem) || _detailItem == null)
            {
                _detailItem = null;
                _detailTitle = "";
                return;
            }

            int pham = InventoryState.ResolveItemPham(_detailItem);
            string baseName = ClientData.GetItemDisplayName(_detailItem);
            _detailTitle = _detailItem.Enhance > 0 ? $"{baseName} +{_detailItem.Enhance}" : baseName;
            _detailTitleColor = ItemColors.GetPhamColor(pham);

            bool isEquip = !string.IsNullOrEmpty(_detailItem.EqSlot);
            if (isEquip)
            {
                _detailSubHeader = $"Bậc {_detailItem.Bac} · {EquipNames.GetSlotName(_detailItem.EqSlot)} ({ItemColors.GetPhamName(pham)})";
                _detailIsHoanMy = _detailItem.Quality == ItemQuality.HoanMy;
                _detailQualityText = _detailIsHoanMy ? "Hoàn Mỹ" : $"Độ tinh {_detailItem.Quality}%";

                BuildEquipMainStats(_detailItem);
                BuildEquipSubStats(_detailItem);
                _detailExtraLine = _detailItem.Locked ? "Đã khóa giao dịch" : "";
            }
            else
            {
                string typeText = ClientData.TryGetItem(_detailItem.ItemId, out ClientItemRow row)
                    ? FormatItemType(row.Loai)
                    : "Vật phẩm";
                _detailSubHeader = $"{typeText} · {ItemColors.GetPhamName(pham)}";
                _detailQualityText = "";
                _detailIsHoanMy = false;
                _detailExtraLine = _detailItem.Locked
                    ? $"Số lượng: {_detailItem.Qty} · Đã khóa"
                    : $"Số lượng: {_detailItem.Qty}";
            }

            long unitPrice = ClientData.GetNpcSellUnitPrice(_detailItem);
            _detailSellTotal = unitPrice > 0L ? unitPrice * _detailItem.Qty : 0L;
            _detailSellBtnText = _detailSellTotal > 0L
                ? $"Bán ({ItemColors.FormatNumber(_detailSellTotal)} LT)"
                : "Không bán được";
        }

        private void BuildEquipMainStats(ItemView item)
        {
            _tempEquip.EqSlot = item.EqSlot;
            _tempEquip.Bac = item.Bac;
            _tempEquip.Pham = item.Pham;
            _tempEquip.Quality = item.Quality;
            _tempEquip.Enhance = item.Enhance;

            _mainStatBuf.Clear();
            EquipStats.MainStats(ClientData.EquipTables, _tempEquip, _mainStatBuf);
            for (int i = 0; i < _mainStatBuf.Count; i++)
            {
                KeyValuePair<string, long> stat = _mainStatBuf[i];
                _detailMainStats.Add($"{FormatMainStatName(stat.Key)}: +{ItemColors.FormatNumber(stat.Value)}");
            }
        }

        private void BuildEquipSubStats(ItemView item)
        {
            if (item.Subs == null || item.Subs.Length == 0)
            {
                return;
            }

            for (int i = 0; i < item.Subs.Length; i++)
            {
                SubStatView sub = item.Subs[i];
                if (string.IsNullOrEmpty(sub.Id))
                {
                    continue;
                }

                if (SpecialLines.IsSpecial(sub.Id))
                {
                    _detailSubs.Add(new SubStatDisplay
                    {
                        LineText = $"★ {ClientData.DongPhuName(sub.Id)}",
                        DescText = ClientData.GetSpecialLineDesc(sub.Id),
                        FillRatio = 1f,
                        IsSpecial = true
                    });
                    continue;
                }

                string name = ClientData.DongPhuName(sub.Id);
                if (string.Equals(sub.Id, "ELEM_RES", StringComparison.Ordinal) && sub.Elem > 0)
                {
                    name = $"Kháng {ItemColors.GetElementName(sub.Elem)}";
                }

                bool isPct = ClientData.DongPhuIsPercent(sub.Id);
                string valText = isPct ? $"+{sub.Value / 100f:0.0}%" : $"+{sub.Value}";

                float ratio = 0f;
                if (ClientData.TryGetSubStat(sub.Id, out SubStatRow subRow))
                {
                    int maxVal = EquipGenerator.MaxAtBac(subRow, item.Bac);
                    if (maxVal > 0)
                    {
                        ratio = Mathf.Clamp01((float)sub.Value / maxVal);
                    }
                }

                _detailSubs.Add(new SubStatDisplay
                {
                    LineText = $"{name}: {valText}",
                    DescText = "",
                    FillRatio = ratio,
                    IsSpecial = false
                });
            }
        }

        private float EstimateDetailContentHeight()
        {
            float h = 68f + _detailMainStats.Count * 20f;
            for (int i = 0; i < _detailSubs.Count; i++)
            {
                h += _detailSubs[i].IsSpecial ? 50f : 28f;
            }

            if (_detailExtraLine.Length > 0)
            {
                h += 46f;
            }

            return h;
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

            _sectionStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 13,
                fontStyle = FontStyle.Bold
            };

            _cellNameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 11,
                wordWrap = true
            };

            _cellSlotStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperCenter,
                fontSize = 10
            };

            _cellQtyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.LowerRight,
                fontSize = 11,
                fontStyle = FontStyle.Bold
            };

            _cellEnhStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = 11,
                fontStyle = FontStyle.Bold
            };

            _detailTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };

            _detailBodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 13,
                wordWrap = true
            };

            _detailSmallStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = 11,
                wordWrap = true
            };

            _currencyHudStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 14,
                fontStyle = FontStyle.Bold
            };
        }

        private static string MakeShortLabel(ItemView item)
        {
            if (!string.IsNullOrEmpty(item.EqSlot))
            {
                string slotName = EquipNames.GetSlotName(item.EqSlot);
                int space = slotName.IndexOf(' ');
                string firstWord = space > 0 ? slotName.Substring(0, space) : slotName;
                return $"{firstWord}\nB{item.Bac}";
            }

            string full = ClientData.GetItemDisplayName(item);
            if (string.IsNullOrWhiteSpace(full))
            {
                return "";
            }

            string[] words = full.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 1)
            {
                return words[0].Length > 7 ? words[0].Substring(0, 7) : words[0];
            }

            return $"{words[0]}\n{words[1]}";
        }

        private static string FormatMainStatName(string chiSo)
        {
            switch ((chiSo ?? "").ToLowerInvariant())
            {
                case "atk":
                    return "Công";
                case "hp":
                    return "HP";
                case "df":
                    return "Thủ";
                case "mp":
                    return "Linh lực";
                case "hit":
                    return "Chính xác";
                case "eva":
                    return "Né tránh";
                default:
                    return chiSo ?? "";
            }
        }

        private static string FormatItemType(string loai)
        {
            switch (loai)
            {
                case "DAN":
                    return "Đan dược";
                case "DA":
                    return "Đá cường hóa";
                case "NGUYEN_LIEU":
                    return "Nguyên liệu";
                case "CHUC_NANG":
                    return "Vật phẩm chức năng";
                case "RUONG":
                    return "Rương";
                case "TOA_KY":
                    return "Tọa kỵ";
                case "LINH_THU":
                    return "Linh thú";
                default:
                    return "Vật phẩm";
            }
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
