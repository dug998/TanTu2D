using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Giao diện Bàn tuyển đệ tử tạm (IMGUI) trên khung 1280×720: hiện ở MAP_002 khi chưa có phái,
    /// cho xem 3 phái lớp 1 (Kim / Hỏa / Thủy), diễn chiêu mẫu A01→A04 phía client và gửi SECT_CHOOSE.
    /// </summary>
    public sealed class SectGui
    {
        // Ba phái lớp 1 mở ở M2 (nguồn: docs/gdd/data/lop_noi_dung.csv).
        private static readonly string[] Layer1Sects = { "SECT_KIM", "SECT_HOA", "SECT_THUY" };
        private static readonly string[] DemoSlotCodes = { "A01", "A02", "A03", "A04" };

        private const string RecruitMapId = "MAP_002";
        private const float RefWidth = 1280f;
        private const float RefHeight = 720f;
        private const float PreviewIntervalSeconds = 1f;
        private const float JoinBannerSeconds = 2f;

        private const float OpenButtonX = RefWidth - 210f;
        private const float OpenButtonY = 48f;
        private const float OpenButtonWidth = 198f;
        private const float OpenButtonHeight = 34f;

        private const float HintWidth = 390f;
        private const float HintHeight = 28f;

        private const float PanelWidth = 960f;
        private const float PanelHeight = 472f;
        private const float PanelPadding = 14f;
        private const float ColumnGap = 12f;
        private const float BorderWidth = 2f;

        private const float ConfirmWidth = 420f;
        private const float ConfirmHeight = 164f;

        private const float PreviewBarWidth = 820f;
        private const float PreviewBarHeight = 42f;
        private const float PreviewBarY = 146f;

        private static readonly Color KimColor = new Color(0.910f, 0.894f, 0.816f, 1f);   // #E8E4D0
        private static readonly Color HoaColor = new Color(1.000f, 0.416f, 0.165f, 1f);   // #FF6A2A
        private static readonly Color ThuyColor = new Color(0.384f, 0.776f, 1.000f, 1f);  // #62C6FF

        private static readonly Color PanelBackColor = new Color(0.08f, 0.10f, 0.12f, 0.94f);
        private static readonly Color ColumnBackColor = new Color(0.11f, 0.14f, 0.16f, 0.92f);
        private static readonly Color ModalOverlayColor = new Color(0f, 0f, 0f, 0.55f);
        private static readonly Color TextNormalColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        private static readonly Color TextSubColor = new Color(0.80f, 0.84f, 0.88f, 1f);
        private static readonly Color HintColor = new Color(1f, 0.90f, 0.58f, 1f);
        private static readonly Color ErrorColor = new Color(1f, 0.42f, 0.34f, 1f);

        private sealed class SectColumnCache
        {
            public string SectId;
            public string Name;
            public string MetaLine;
            public string WeaponLine;
            public Color ElementColor;
            public string[] SkillIds;
            public string[] SkillNames;
            public string[] SkillDescs;
        }

        private SectColumnCache[] _columns;
        private WorldView _activeWorld;
        private bool _open;
        private bool _pending;
        private string _confirmSectId = "";
        private string _confirmText = "";
        private string _error = "";

        private int _previewSectIndex = -1;
        private int _previewStep;
        private float _previewNextAt;
        private string _previewBarText = "";

        private string _bannerText = "";
        private Color _bannerColor = Color.white;
        private float _bannerUntil;

        private GUIStyle _titleStyle;
        private GUIStyle _sectTitleStyle;
        private GUIStyle _metaStyle;
        private GUIStyle _skillNameStyle;
        private GUIStyle _skillDescStyle;
        private GUIStyle _hintStyle;
        private GUIStyle _centerStyle;
        private GUIStyle _bannerStyle;

        /// <summary>Cập nhật nhịp diễn chiêu mẫu A01→A04 (mỗi chiêu cách 1 giây, chỉ phía client).</summary>
        public void Tick(WorldView world)
        {
            if (_previewSectIndex < 0)
            {
                return;
            }

            if (world == null || world.Skills.HasSect || world.Kiep.Active || world.IsSelfDead || !IsRecruitMap(world))
            {
                StopPreview(false);
                return;
            }

            if (Time.unscaledTime < _previewNextAt)
            {
                return;
            }

            EnsureCache();
            SectColumnCache col = _columns[_previewSectIndex];
            if (_previewStep >= col.SkillIds.Length)
            {
                StopPreview(true);
                return;
            }

            string skillId = col.SkillIds[_previewStep];
            if (!string.IsNullOrEmpty(skillId))
            {
                world.PlayPreviewSkill(skillId);
                _previewBarText = $"Chiêu mẫu {col.Name}: {col.SkillNames[_previewStep]} ({_previewStep + 1}/{col.SkillIds.Length})";
            }

            _previewStep++;
            _previewNextAt = Time.unscaledTime + PreviewIntervalSeconds;
        }

        /// <summary>Vẽ nút Bàn tuyển đệ tử, dòng nhắc ở map khác, khung 3 phái, hộp xác nhận và banner bái nhập.</summary>
        public void Draw(WorldView world)
        {
            if (world == null)
            {
                return;
            }

            _activeWorld = world;
            EnsureStyles();

            if (Time.unscaledTime < _bannerUntil && _bannerText.Length > 0)
            {
                DrawJoinBanner();
            }

            if (world.Kiep.Active || world.Skills.HasSect)
            {
                CloseAll();
                return;
            }

            if (!IsRecruitMap(world))
            {
                CloseAll();
                var hintRect = new Rect(RefWidth - HintWidth - 12f, OpenButtonY, HintWidth, HintHeight);
                DrawColoredLabel(hintRect, "Đến Hằng Nhạc Trấn để bái nhập tông môn", _hintStyle, HintColor);
                return;
            }

            if (_previewSectIndex >= 0)
            {
                DrawPreviewBar();
                return;
            }

            if (GUI.Button(new Rect(OpenButtonX, OpenButtonY, OpenButtonWidth, OpenButtonHeight), "Bàn tuyển đệ tử"))
            {
                _open = !_open;
                _confirmSectId = "";
                _error = "";
            }

            if (!_open)
            {
                return;
            }

            EnsureCache();
            DrawSelectionPanel();

            if (_confirmSectId.Length > 0)
            {
                DrawConfirmModal();
            }
        }

        private void DrawPreviewBar()
        {
            float x = (RefWidth - PreviewBarWidth) * 0.5f;
            var box = new Rect(x, PreviewBarY, PreviewBarWidth, PreviewBarHeight);
            DrawRect(box, PanelBackColor);
            DrawBorder(box, 1f, _columns[_previewSectIndex].ElementColor);

            DrawColoredLabel(new Rect(box.x + 12f, box.y + 6f, box.width - 134f, 30f), _previewBarText, _centerStyle, TextNormalColor);
            if (GUI.Button(new Rect(box.xMax - 116f, box.y + 6f, 108f, 30f), "Quay lại"))
            {
                StopPreview(true);
            }
        }

        private void DrawSelectionPanel()
        {
            float panelX = (RefWidth - PanelWidth) * 0.5f;
            float panelY = (RefHeight - PanelHeight) * 0.5f - 10f;
            var panel = new Rect(panelX, panelY, PanelWidth, PanelHeight);

            DrawRect(panel, PanelBackColor);
            DrawBorder(panel, BorderWidth, HintColor);

            DrawColoredLabel(new Rect(panel.x + 16f, panel.y + 10f, panel.width - 120f, 30f), "Bàn tuyển đệ tử · Chọn tông phái", _titleStyle, HintColor);
            if (GUI.Button(new Rect(panel.xMax - 92f, panel.y + 8f, 80f, 30f), "Đóng"))
            {
                _open = false;
                _confirmSectId = "";
                _error = "";
                return;
            }

            float innerX = panel.x + PanelPadding;
            float innerY = panel.y + 48f;
            float innerW = panel.width - PanelPadding * 2f;
            float colW = (innerW - ColumnGap * (_columns.Length - 1)) / _columns.Length;
            float colH = panel.height - 84f;

            GUI.enabled = !_pending && _confirmSectId.Length == 0;
            for (int i = 0; i < _columns.Length; i++)
            {
                var colRect = new Rect(innerX + i * (colW + ColumnGap), innerY, colW, colH);
                DrawSectColumn(colRect, i, _columns[i]);
            }

            GUI.enabled = true;

            if (_error.Length > 0)
            {
                DrawColoredLabel(new Rect(innerX, panel.yMax - 30f, innerW, 24f), _error, _centerStyle, ErrorColor);
            }
        }

        private void DrawSectColumn(Rect rect, int index, SectColumnCache col)
        {
            DrawRect(rect, ColumnBackColor);
            DrawBorder(rect, BorderWidth, col.ElementColor);

            float x = rect.x + 10f;
            float w = rect.width - 20f;
            float y = rect.y + 10f;

            DrawColoredLabel(new Rect(x, y, w, 28f), col.Name, _sectTitleStyle, col.ElementColor);
            y += 30f;

            DrawColoredLabel(new Rect(x, y, w, 22f), col.MetaLine, _metaStyle, TextSubColor);
            y += 22f;

            DrawColoredLabel(new Rect(x, y, w, 22f), col.WeaponLine, _metaStyle, TextSubColor);
            y += 28f;

            for (int i = 0; i < col.SkillNames.Length; i++)
            {
                DrawColoredLabel(new Rect(x, y, w, 20f), col.SkillNames[i], _skillNameStyle, TextNormalColor);
                y += 19f;
                DrawColoredLabel(new Rect(x, y, w, 20f), col.SkillDescs[i], _skillDescStyle, TextSubColor);
                y += 26f;
            }

            float btnY = rect.yMax - 44f;
            float btnW = (w - 8f) * 0.5f;
            if (GUI.Button(new Rect(x, btnY, btnW, 34f), "Xem chiêu mẫu"))
            {
                StartPreview(index);
            }

            if (GUI.Button(new Rect(x + btnW + 8f, btnY, btnW, 34f), "Bái nhập"))
            {
                _confirmSectId = col.SectId;
                _confirmText = $"Bái nhập {col.Name}? Không đổi được.";
                _error = "";
            }
        }

        private void DrawConfirmModal()
        {
            DrawRect(new Rect(0f, 0f, RefWidth, RefHeight), ModalOverlayColor);
            var box = new Rect((RefWidth - ConfirmWidth) * 0.5f, (RefHeight - ConfirmHeight) * 0.5f, ConfirmWidth, ConfirmHeight);
            DrawRect(box, PanelBackColor);
            DrawBorder(box, BorderWidth, GetSectColor(_confirmSectId));

            DrawColoredLabel(new Rect(box.x + 16f, box.y + 24f, box.width - 32f, 56f), _confirmText, _centerStyle, TextNormalColor);

            float btnW = 140f;
            float btnY = box.yMax - 54f;
            float leftX = box.x + (box.width - btnW * 2f - 16f) * 0.5f;

            GUI.enabled = !_pending;
            if (GUI.Button(new Rect(leftX, btnY, btnW, 38f), _pending ? "…" : "Đồng ý"))
            {
                SendSectChoose(_confirmSectId);
            }

            if (GUI.Button(new Rect(leftX + btnW + 16f, btnY, btnW, 38f), "Thôi"))
            {
                _confirmSectId = "";
            }

            GUI.enabled = true;
        }

        private void DrawJoinBanner()
        {
            var rect = new Rect(0f, RefHeight * 0.34f, RefWidth, 64f);
            DrawColoredLabel(rect, _bannerText, _bannerStyle, _bannerColor);
        }

        private void StartPreview(int sectIndex)
        {
            _previewSectIndex = sectIndex;
            _previewStep = 0;
            _previewNextAt = 0f;
            _previewBarText = $"Chiêu mẫu {_columns[sectIndex].Name}…";
            _confirmSectId = "";
            _error = "";
        }

        private void StopPreview(bool reopenPanel)
        {
            _previewSectIndex = -1;
            _previewStep = 0;
            _previewNextAt = 0f;
            _previewBarText = "";
            _open = reopenPanel;
        }

        private void CloseAll()
        {
            _open = false;
            _confirmSectId = "";
            _error = "";
            if (_previewSectIndex >= 0)
            {
                StopPreview(false);
            }
        }

        private void SendSectChoose(string sectId)
        {
            _pending = true;
            _error = "";
            NetClient.Instance.Request(Op.SectChoose, new SectChooseReq { SectId = sectId }, OnSectChooseReply);
        }

        private void OnSectChooseReply(PacketHeader header, ByteBuffer body)
        {
            _pending = false;
            if (header.Op == Op.Error)
            {
                ErrorMsg err = PacketCodec.ReadBody<ErrorMsg>(body);
                _error = ClientData.Error(err.Code);
                _confirmSectId = "";
                return;
            }

            if (string.Equals(header.Op, Op.Ok(Op.SectChoose), StringComparison.Ordinal))
            {
                SectChooseOk ok = PacketCodec.ReadBody<SectChooseOk>(body);
                string sectName = ClientData.SectName(ok.SectId);
                Color color = GetSectColor(ok.SectId);

                _open = false;
                _confirmSectId = "";
                _error = "";
                _bannerText = $"Đã bái nhập {sectName}";
                _bannerColor = color;
                _bannerUntil = Time.unscaledTime + JoinBannerSeconds;

                _activeWorld?.ApplySectChosen(ok, color);
            }
        }

        private void EnsureCache()
        {
            if (_columns != null)
            {
                return;
            }

            _columns = new SectColumnCache[Layer1Sects.Length];
            for (int i = 0; i < Layer1Sects.Length; i++)
            {
                string sectId = Layer1Sects[i];
                string element = ClientData.SectElement(sectId);
                string style = FormatFightStyle(ClientData.SectKieuDanh(sectId));

                var skillIds = new string[DemoSlotCodes.Length];
                var skillNames = new string[DemoSlotCodes.Length];
                var skillDescs = new string[DemoSlotCodes.Length];
                FillDemoSkills(sectId, skillIds, skillNames, skillDescs);

                _columns[i] = new SectColumnCache
                {
                    SectId = sectId,
                    Name = ClientData.SectName(sectId),
                    MetaLine = $"Hệ: {FormatElementName(element)} · {style}",
                    WeaponLine = $"Vũ khí: {ClientData.SectWeapon(sectId)}",
                    ElementColor = GetSectColor(sectId),
                    SkillIds = skillIds,
                    SkillNames = skillNames,
                    SkillDescs = skillDescs
                };
            }
        }

        private static void FillDemoSkills(string sectId, string[] skillIds, string[] skillNames, string[] skillDescs)
        {
            IReadOnlyList<string> all = ClientData.SkillsOfSect(sectId);
            for (int slotIdx = 0; slotIdx < DemoSlotCodes.Length; slotIdx++)
            {
                string targetSlot = DemoSlotCodes[slotIdx];
                string matchedId = "";
                for (int j = 0; j < all.Count; j++)
                {
                    if (string.Equals(ClientData.SkillSlotOf(all[j]), targetSlot, StringComparison.Ordinal))
                    {
                        matchedId = all[j];
                        break;
                    }
                }

                skillIds[slotIdx] = matchedId;
                if (!string.IsNullOrEmpty(matchedId))
                {
                    skillNames[slotIdx] = $"{slotIdx + 1}. {ClientData.SkillName(matchedId)}";
                    skillDescs[slotIdx] = TrimOneLine(ClientData.SkillDescription(matchedId), 42);
                }
                else
                {
                    skillNames[slotIdx] = $"{slotIdx + 1}. —";
                    skillDescs[slotIdx] = "";
                }
            }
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
                fontSize = 20,
                fontStyle = FontStyle.Bold
            };

            _sectTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };

            _metaStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14
            };

            _skillNameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 14,
                fontStyle = FontStyle.Bold
            };

            _skillDescStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 12,
                wordWrap = false,
                clipping = TextClipping.Clip
            };

            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleRight,
                fontSize = 15
            };

            _centerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                wordWrap = true
            };

            _bannerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 36,
                fontStyle = FontStyle.Bold
            };
        }

        internal bool IsOpen => _open;

        internal void Open()
        {
            _open = true;
            _confirmSectId = "";
            _error = "";
        }

        private static bool IsRecruitMap(WorldView world)
        {
            if (world.MapId == RecruitMapId) return true;
            if (world.MapId != "MAP_001" || !world.Interaction.Journal.IsActive("QST_TT_09")) return false;
            var npcs = world.MapView.Npcs;
            for (int i = 0; i < npcs.Count; i++)
                if (npcs[i].Row.Id == "NPC_006" && Vector2.Distance(world.SelfPosition, npcs[i].Position) <= 3f)
                    return true;
            return false;
        }

        private static Color GetSectColor(string sectId)
        {
            switch (ClientData.SectElement(sectId))
            {
                case "KIM":
                    return KimColor;
                case "HOA":
                    return HoaColor;
                case "THUY":
                    return ThuyColor;
                default:
                    return KimColor;
            }
        }

        private static string FormatElementName(string element)
        {
            switch (element)
            {
                case "KIM":
                    return "Kim";
                case "HOA":
                    return "Hỏa";
                case "THUY":
                    return "Thủy";
                case "THO":
                    return "Thổ";
                case "MOC":
                    return "Mộc";
                default:
                    return element;
            }
        }

        private static string FormatFightStyle(string kieuDanh)
        {
            switch (kieuDanh)
            {
                case "CAN":
                    return "Cận chiến";
                case "XA":
                    return "Đánh xa";
                default:
                    return kieuDanh;
            }
        }

        private static string TrimOneLine(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }

            return text.Length <= maxChars ? text : $"{text.Substring(0, maxChars - 1)}…";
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
