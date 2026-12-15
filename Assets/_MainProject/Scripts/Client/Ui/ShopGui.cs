using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.Item;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Giao diện Cửa hàng NPC tạm (IMGUI): tự tìm NPC chức năng SHOP trong 3 ô (quét 4 lần/giây),
    /// hiện nút "Cửa hàng · &lt;tên NPC&gt;" góc phải, đi xa tự đóng; gửi SHOP_OPEN / SHOP_BUY và bật chế độ Bán trên BagGui.
    /// </summary>
    public sealed class ShopGui
    {
        private const float RefWidth = 1280f;
        private const float ScanIntervalSeconds = 0.25f;
        private const float InteractRangeTiles = 3f;
        private const string FuncShop = "SHOP";

        private const float OpenButtonX = RefWidth - 312f;
        private const float OpenButtonY = 90f;
        private const float OpenButtonWidth = 300f;
        private const float OpenButtonHeight = 34f;

        private const float PanelX = 12f;
        private const float PanelY = 104f;
        private const float PanelWidth = 448f;
        private const float PanelHeight = 476f;
        private const float RowHeight = 52f;
        private const float BorderWidth = 2f;

        private static readonly Color PanelBackColor = new Color(0.08f, 0.10f, 0.12f, 0.94f);
        private static readonly Color RowBackColor = new Color(0.11f, 0.14f, 0.17f, 0.92f);
        private static readonly Color TextSubColor = new Color(0.76f, 0.80f, 0.84f, 1f);
        private static readonly Color SoldOutColor = new Color(0.88f, 0.42f, 0.36f, 1f);

        private sealed class CachedRow
        {
            public ShopEntry Entry;
            public string Name;
            public Color NameColor;
            public string PriceText;
            public string RemainText;
        }

        private readonly List<CachedRow> _rows = new List<CachedRow>(16);

        private WorldView _subscribedWorld;
        private ClientNpcRow _nearNpc;
        private string _nearNpcButtonText = "";
        private string _activeShopId = "";
        private string _activeTitle = "";
        private float _nextScanAt;
        private bool _open;
        private Vector2 _scroll;

        private GUIStyle _titleStyle;
        private GUIStyle _itemNameStyle;
        private GUIStyle _subStyle;
        private GUIStyle _priceStyle;

        public bool IsOpen => _open;

        /// <summary>Đóng cửa hàng ngay lập tức.</summary>
        public void Close()
        {
            _open = false;
            _activeShopId = "";
            _rows.Clear();
        }

        /// <summary>Quét NPC SHOP gần nhất (4 lần/giây); tự đóng nếu đi xa quá 3 ô hoặc đổi bản đồ.</summary>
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
            ClientNpcRow found = FindNearestShopNpc(world.MapId, world.SelfPosition);
            if (found != _nearNpc)
            {
                _nearNpc = found;
                _nearNpcButtonText = found != null ? $"Cửa hàng · {found.Ten}" : "";
            }

            if (_open && (_nearNpc == null || !string.Equals(_nearNpc.GetPrimaryShopId(), _activeShopId, StringComparison.Ordinal)))
            {
                Close();
            }
        }

        /// <summary>Vẽ nút mở cửa hàng ở góc phải khi đứng gần NPC và bảng danh sách hàng khi đang mở.</summary>
        public void Draw(WorldView world, BagGui bag, EnhanceGui enhance)
        {
            if (world == null || world.Kiep.Active || world.IsSelfDead)
            {
                return;
            }

            EnsureSubscribed(world);
            EnsureStyles();

            if (_nearNpc != null)
            {
                if (GUI.Button(new Rect(OpenButtonX, OpenButtonY, OpenButtonWidth, OpenButtonHeight), _nearNpcButtonText))
                {
                    string shopId = _nearNpc.GetPrimaryShopId();
                    if (_open && string.Equals(_activeShopId, shopId, StringComparison.Ordinal))
                    {
                        Close();
                    }
                    else if (!string.IsNullOrEmpty(shopId))
                    {
                        enhance?.Close();
                        OpenNpc(_nearNpc, bag);
                    }
                }
            }

            if (!_open)
            {
                return;
            }

            var panel = new Rect(PanelX, PanelY, PanelWidth, PanelHeight);
            DrawRect(panel, PanelBackColor);
            DrawBorder(panel, BorderWidth, ItemColors.HoanMyGold);

            DrawColoredLabel(new Rect(panel.x + 12f, panel.y + 8f, panel.width - 104f, 26f), _activeTitle, _titleStyle, ItemColors.HoanMyGold);
            if (GUI.Button(new Rect(panel.xMax - 84f, panel.y + 6f, 74f, 28f), "Đóng"))
            {
                Close();
                return;
            }

            var scrollArea = new Rect(panel.x + 10f, panel.y + 42f, panel.width - 20f, panel.height - 54f);
            float contentH = Mathf.Max(scrollArea.height - 4f, _rows.Count * (RowHeight + 6f));
            var contentRect = new Rect(0f, 0f, scrollArea.width - 18f, contentH);

            _scroll = GUI.BeginScrollView(scrollArea, _scroll, contentRect);
            for (int i = 0; i < _rows.Count; i++)
            {
                var rowRect = new Rect(0f, i * (RowHeight + 6f), contentRect.width, RowHeight);
                DrawShopRow(rowRect, _rows[i]);
            }

            GUI.EndScrollView();
        }

        private void DrawShopRow(Rect rect, CachedRow row)
        {
            DrawRect(rect, RowBackColor);
            DrawBorder(rect, 1f, row.NameColor);

            float textW = rect.width - 186f;
            DrawColoredLabel(new Rect(rect.x + 8f, rect.y + 4f, textW, 22f), row.Name, _itemNameStyle, row.NameColor);
            DrawColoredLabel(new Rect(rect.x + 8f, rect.y + 26f, 125f, 20f), row.PriceText, _priceStyle, ItemColors.HoanMyGold);

            if (row.RemainText.Length > 0)
            {
                Color remainCol = row.Entry.Remain == 0 ? SoldOutColor : TextSubColor;
                DrawColoredLabel(new Rect(rect.x + 136f, rect.y + 26f, textW - 128f, 20f), row.RemainText, _subStyle, remainCol);
            }

            bool canBuy1 = row.Entry.Remain < 0 || row.Entry.Remain >= 1;
            bool canBuy10 = row.Entry.Remain < 0 || row.Entry.Remain >= 10;

            GUI.enabled = canBuy1;
            if (GUI.Button(new Rect(rect.xMax - 176f, rect.y + 10f, 82f, 32f), "Mua ×1"))
            {
                SendBuy(row.Entry, 1);
            }

            GUI.enabled = canBuy10;
            if (GUI.Button(new Rect(rect.xMax - 88f, rect.y + 10f, 82f, 32f), "Mua ×10"))
            {
                SendBuy(row.Entry, 10);
            }

            GUI.enabled = true;
        }

        private void SendBuy(ShopEntry entry, short qty)
        {
            NetClient.Instance.Request(
                Op.ShopBuy,
                new ShopBuyReq
                {
                    ShopId = _activeShopId,
                    ItemId = entry.ItemId,
                    Qty = qty,
                    ExpectedPrice = entry.Price
                },
                null);
        }

        private void EnsureSubscribed(WorldView world)
        {
            if (ReferenceEquals(_subscribedWorld, world))
            {
                return;
            }

            if (_subscribedWorld != null)
            {
                _subscribedWorld.ShopOpened -= HandleShopOpened;
                _subscribedWorld.ShopBought -= HandleShopBought;
            }

            _subscribedWorld = world;
            if (_subscribedWorld != null)
            {
                _subscribedWorld.ShopOpened += HandleShopOpened;
                _subscribedWorld.ShopBought += HandleShopBought;
            }
        }

        internal void OpenNpc(ClientNpcRow npc, BagGui bag)
        {
            _activeShopId = npc.GetPrimaryShopId();
            _activeTitle = $"Cửa hàng · {npc.Ten}";
            bag?.Open();
            NetClient.Instance.Request(Op.ShopOpen, new ShopOpenReq { ShopId = _activeShopId }, null);
        }

        private void HandleShopOpened(ShopList list)
        {
            if (list == null)
            {
                return;
            }

            _activeShopId = list.ShopId ?? "";
            if (string.IsNullOrEmpty(_activeTitle))
            {
                _activeTitle = "Cửa hàng";
            }

            _rows.Clear();
            if (list.Entries != null)
            {
                for (int i = 0; i < list.Entries.Length; i++)
                {
                    ShopEntry entry = list.Entries[i];
                    int pham = ClientData.TryGetItem(entry.ItemId, out ClientItemRow itemRow) ? itemRow.Pham : 0;
                    _rows.Add(new CachedRow
                    {
                        Entry = entry,
                        Name = ClientData.GetItemDisplayName(entry.ItemId),
                        NameColor = ItemColors.GetPhamColor(pham),
                        PriceText = $"{ItemColors.FormatNumber(entry.Price)} LT",
                        RemainText = FormatRemain(entry.Remain)
                    });
                }
            }

            _open = true;
        }

        private void HandleShopBought(ShopBuyOk ok)
        {
            if (ok == null)
            {
                return;
            }

            for (int i = 0; i < _rows.Count; i++)
            {
                CachedRow row = _rows[i];
                if (string.Equals(row.Entry.ItemId, ok.ItemId, StringComparison.Ordinal))
                {
                    ShopEntry updated = row.Entry;
                    updated.Remain = ok.Remain;
                    row.Entry = updated;
                    row.RemainText = FormatRemain(ok.Remain);
                    break;
                }
            }
        }

        private static string FormatRemain(short remain)
        {
            return remain >= 0 ? $"còn {remain} hôm nay" : "";
        }

        private static ClientNpcRow FindNearestShopNpc(string mapId, Vector2 playerPos)
        {
            IReadOnlyList<ClientNpcRow> npcs = ClientData.NpcsOf(mapId);
            float bestSqr = InteractRangeTiles * InteractRangeTiles;
            ClientNpcRow nearest = null;

            for (int i = 0; i < npcs.Count; i++)
            {
                ClientNpcRow npc = npcs[i];
                if (!npc.HasFunction(FuncShop) || string.IsNullOrEmpty(npc.GetPrimaryShopId()))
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

            _itemNameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 15,
                fontStyle = FontStyle.Bold
            };

            _priceStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 13,
                fontStyle = FontStyle.Bold
            };

            _subStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 12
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
