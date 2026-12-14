using System;
using Game.Client.Data;
using Game.Client.Item;
using Game.Client.Skill;
using Game.Client.World;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Thanh kỹ năng tạm (IMGUI) góc dưới giữa khung 1280×720: 4 ô chiêu 56×56 px (A01–A04),
    /// thanh linh lực 200×10 px ngay trên thanh chiêu, và các dòng thông báo NOTICE giữa-trên màn.
    /// Cache chuỗi theo <see cref="SkillState.Version"/> để không cấp phát trong OnGUI.
    /// </summary>
    public sealed class SkillBarGui
    {
        private const float RefWidth = 1280f;
        private const float RefHeight = 720f;

        private const float SlotSize = 56f;
        private const float SlotGap = 8f;
        private const float BottomMargin = 14f;
        private const float BorderWidth = 2f;

        private const float MpBarWidth = 200f;
        private const float MpBarHeight = 10f;
        private const float MpBarGap = 6f;
        private const float MpLabelHeight = 18f;
        private const float ErrorLabelWidth = 360f;
        private const float ErrorLabelHeight = 22f;

        private const float NoticeWidth = 460f;
        private const float NoticeLineHeight = 26f;
        private const float NoticeTopY = 112f;
        private const float NoticePadY = 3f;

        private const float WorldBannerWidth = 820f;
        private const float WorldBannerHeight = 28f;
        private const float WorldBannerY = 36f;

        private const string HpPotionPrefix = "PIL_HP_";
        private const string MpPotionPrefix = "PIL_MP_";

        private static readonly string[] KeyLabels = { "1", "2", "3", "4" };

        private static readonly Color SlotBackColor = new Color(0.11f, 0.14f, 0.15f, 0.90f);
        private static readonly Color SlotLockedBackColor = new Color(0.08f, 0.09f, 0.10f, 0.78f);
        private static readonly Color SlotReadyBorderColor = new Color(0.84f, 0.73f, 0.40f, 1f);
        private static readonly Color SlotNoMpBorderColor = new Color(0.48f, 0.48f, 0.52f, 1f);
        private static readonly Color SlotLockedBorderColor = new Color(0.32f, 0.34f, 0.36f, 0.85f);
        private static readonly Color CooldownOverlayColor = new Color(0f, 0f, 0f, 0.68f);
        private static readonly Color MpBackColor = new Color(0.06f, 0.08f, 0.12f, 0.85f);
        private static readonly Color MpFillColor = new Color(0.22f, 0.56f, 0.94f, 1f);
        private static readonly Color MpFlashColor = new Color(0.92f, 0.24f, 0.24f, 1f);
        private static readonly Color MpBorderColor = new Color(0.42f, 0.66f, 0.92f, 0.9f);
        private static readonly Color TextLightColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        private static readonly Color TextDimColor = new Color(0.68f, 0.70f, 0.74f, 1f);
        private static readonly Color KeyColor = new Color(1f, 0.88f, 0.42f, 1f);
        private static readonly Color ErrorTextColor = new Color(1f, 0.46f, 0.34f, 1f);
        private static readonly Color NoticeBackColor = new Color(0.06f, 0.08f, 0.10f, 0.78f);
        private static readonly Color NoticeTextColor = new Color(1f, 0.92f, 0.55f, 1f);
        private static readonly Color WorldBannerBackColor = new Color(0.10f, 0.08f, 0.04f, 0.88f);
        private static readonly Color HpPotionBorderColor = new Color(0.90f, 0.36f, 0.34f, 1f);
        private static readonly Color MpPotionBorderColor = new Color(0.36f, 0.68f, 0.98f, 1f);

        private readonly string[] _slotSkillIds = { "", "", "", "" };
        private readonly string[] _slotShortNames = { "", "", "", "" };
        private readonly string[] _slotLockTexts = { "", "", "", "" };
        private readonly bool[] _slotLearned = new bool[SkillState.BarSlotCount];
        private readonly int[] _cachedCdTenths = { -1, -1, -1, -1 };
        private readonly string[] _cachedCdTexts = { "", "", "", "" };

        private int _cachedVersion = -1;
        private string _mpText = "";
        private int _cachedInvVersion = -1;
        private int _hpPotionCount;
        private int _mpPotionCount;
        private string _hpPotionCountText = "0";
        private string _mpPotionCountText = "0";
        private int _cachedHpCdTenths = -1;
        private string _cachedHpCdText = "";
        private int _cachedMpCdTenths = -1;
        private string _cachedMpCdText = "";

        private GUIStyle _slotNameStyle;
        private GUIStyle _slotLockStyle;
        private GUIStyle _keyStyle;
        private GUIStyle _cdStyle;
        private GUIStyle _mpLabelStyle;
        private GUIStyle _errorStyle;
        private GUIStyle _noticeStyle;
        private GUIStyle _worldBannerStyle;
        private GUIStyle _qtyStyle;

        /// <summary>Vẽ thông báo NOTICE giữa-trên màn và thanh chiêu + linh lực góc dưới giữa (khi đã có phái).</summary>
        public void Draw(WorldView world)
        {
            if (world == null)
            {
                return;
            }

            EnsureStyles();

            if (!world.Kiep.Active)
            {
                DrawNotices(world.Notices);
                DrawPotionSlots(world);
            }

            SkillState skills = world.Skills;
            if (world.Kiep.Active || skills == null || !skills.HasSect)
            {
                return;
            }

            RefreshCache(skills);
            DrawCastError(skills);
            DrawMpBar(skills);
            DrawSkillSlots(world, skills);
        }

        private void RefreshCache(SkillState skills)
        {
            if (_cachedVersion == skills.Version)
            {
                return;
            }

            _cachedVersion = skills.Version;
            _mpText = $"{skills.Mp:N0} / {skills.MpMax:N0}";

            for (int i = 0; i < SkillState.BarSlotCount; i++)
            {
                string skillId = skills.GetBarSkillId(i);
                _slotSkillIds[i] = skillId;
                _slotLearned[i] = skills.IsBarSlotLearned(i);

                if (!string.IsNullOrEmpty(skillId))
                {
                    _slotShortNames[i] = FormatTwoLineName(ClientData.SkillName(skillId));
                    int moLevel = ClientData.SkillMoLevel(skillId);
                    _slotLockTexts[i] = $"Mở ở\ntầng {moLevel}";
                }
                else
                {
                    _slotShortNames[i] = "";
                    _slotLockTexts[i] = "";
                }
            }
        }

        private void DrawNotices(NoticeQueue notices)
        {
            if (notices == null)
            {
                return;
            }

            string worldBanner = notices.GetActiveWorldBanner();
            if (worldBanner.Length > 0)
            {
                float bx = (RefWidth - WorldBannerWidth) * 0.5f;
                var bannerRect = new Rect(bx, WorldBannerY, WorldBannerWidth, WorldBannerHeight);
                DrawRect(bannerRect, WorldBannerBackColor);
                DrawBorder(bannerRect, 1f, ItemColors.HoanMyGold);
                DrawColoredLabel(bannerRect, worldBanner, _worldBannerStyle, ItemColors.HoanMyGold);
            }

            notices.PruneExpired();
            int count = notices.Count;
            if (count == 0)
            {
                return;
            }

            float x = (RefWidth - NoticeWidth) * 0.5f;
            float totalH = count * NoticeLineHeight + NoticePadY * 2f;
            DrawRect(new Rect(x, NoticeTopY - NoticePadY, NoticeWidth, totalH), NoticeBackColor);

            for (int i = 0; i < count; i++)
            {
                var lineRect = new Rect(x + 8f, NoticeTopY + i * NoticeLineHeight, NoticeWidth - 16f, NoticeLineHeight);
                DrawColoredLabel(lineRect, notices.GetText(i), _noticeStyle, NoticeTextColor);
            }
        }

        private void DrawPotionSlots(WorldView world)
        {
            InventoryState inv = world.Inventory;
            if (inv != null && _cachedInvVersion != inv.Version)
            {
                _cachedInvVersion = inv.Version;
                _hpPotionCount = inv.CountByPrefix(HpPotionPrefix);
                _mpPotionCount = inv.CountByPrefix(MpPotionPrefix);
                _hpPotionCountText = _hpPotionCount > 0 ? $"{_hpPotionCount}" : "0";
                _mpPotionCountText = _mpPotionCount > 0 ? $"{_mpPotionCount}" : "0";
            }

            float totalWidth = SkillState.BarSlotCount * SlotSize + (SkillState.BarSlotCount - 1) * SlotGap;
            float skillEndX = (RefWidth + totalWidth) * 0.5f;
            float y = RefHeight - BottomMargin - SlotSize;

            var hpRect = new Rect(skillEndX + 12f, y, SlotSize, SlotSize);
            DrawSinglePotionSlot(hpRect, world, true, "5", "Hồi\nHuyết", _hpPotionCount, _hpPotionCountText, HpPotionBorderColor);

            var mpRect = new Rect(hpRect.xMax + SlotGap, y, SlotSize, SlotSize);
            DrawSinglePotionSlot(mpRect, world, false, "6", "Hồi\nLinh", _mpPotionCount, _mpPotionCountText, MpPotionBorderColor);
        }

        private void DrawSinglePotionSlot(
            Rect rect,
            WorldView world,
            bool isHp,
            string keyLabel,
            string title,
            int count,
            string countText,
            Color activeBorder)
        {
            bool hasAny = count > 0;
            DrawRect(rect, hasAny ? SlotBackColor : SlotLockedBackColor);

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                world.TryUseQuickPotion(isHp);
            }

            DrawColoredLabel(
                new Rect(rect.x + 2f, rect.y + 8f, rect.width - 4f, rect.height - 16f),
                title,
                _slotNameStyle,
                hasAny ? TextLightColor : TextDimColor);

            float cdRemain = world.GetQuickPotionCooldown(isHp);
            if (cdRemain > 0f)
            {
                float ratio = world.GetQuickPotionCooldownRatio(isHp);
                float coverH = rect.height * ratio;
                DrawRect(new Rect(rect.x, rect.y + (rect.height - coverH), rect.width, coverH), CooldownOverlayColor);
                DrawColoredLabel(rect, FormatPotionCooldownCached(isHp, cdRemain), _cdStyle, TextLightColor);
            }

            DrawColoredLabel(new Rect(rect.x + 3f, rect.y + 1f, 16f, 16f), keyLabel, _keyStyle, hasAny ? KeyColor : TextDimColor);
            DrawColoredLabel(new Rect(rect.x + 2f, rect.yMax - 17f, rect.width - 5f, 16f), countText, _qtyStyle, hasAny ? TextLightColor : TextDimColor);
            DrawBorder(rect, BorderWidth, hasAny ? activeBorder : SlotLockedBorderColor);
        }

        private string FormatPotionCooldownCached(bool isHp, float remainSeconds)
        {
            int tenths = Mathf.CeilToInt(remainSeconds * 10f);
            if (isHp)
            {
                if (tenths != _cachedHpCdTenths)
                {
                    _cachedHpCdTenths = tenths;
                    _cachedHpCdText = remainSeconds >= 10f ? $"{Mathf.CeilToInt(remainSeconds)}" : $"{tenths / 10f:0.0}";
                }

                return _cachedHpCdText;
            }

            if (tenths != _cachedMpCdTenths)
            {
                _cachedMpCdTenths = tenths;
                _cachedMpCdText = remainSeconds >= 10f ? $"{Mathf.CeilToInt(remainSeconds)}" : $"{tenths / 10f:0.0}";
            }

            return _cachedMpCdText;
        }

        private void DrawCastError(SkillState skills)
        {
            if (Time.unscaledTime >= skills.CastErrorUntil || string.IsNullOrEmpty(skills.CastErrorText))
            {
                return;
            }

            float slotsY = RefHeight - BottomMargin - SlotSize;
            float mpBarY = slotsY - MpBarGap - MpBarHeight;
            float errY = mpBarY - MpLabelHeight - ErrorLabelHeight - 2f;
            var rect = new Rect((RefWidth - ErrorLabelWidth) * 0.5f, errY, ErrorLabelWidth, ErrorLabelHeight);
            DrawColoredLabel(rect, skills.CastErrorText, _errorStyle, ErrorTextColor);
        }

        private void DrawMpBar(SkillState skills)
        {
            float slotsY = RefHeight - BottomMargin - SlotSize;
            float barY = slotsY - MpBarGap - MpBarHeight;
            float barX = (RefWidth - MpBarWidth) * 0.5f;

            var labelRect = new Rect(barX, barY - MpLabelHeight - 1f, MpBarWidth, MpLabelHeight);
            bool flashing = Time.unscaledTime < skills.MpFlashUntil;
            DrawColoredLabel(labelRect, _mpText, _mpLabelStyle, flashing ? MpFlashColor : TextLightColor);

            var barRect = new Rect(barX, barY, MpBarWidth, MpBarHeight);
            DrawRect(barRect, MpBackColor);

            float ratio = skills.MpMax > 0L ? Mathf.Clamp01((float)skills.Mp / skills.MpMax) : 0f;
            Color fillCol = flashing ? MpFlashColor : MpFillColor;
            DrawRect(new Rect(barRect.x, barRect.y, barRect.width * ratio, barRect.height), fillCol);
            DrawBorder(barRect, 1f, flashing ? MpFlashColor : MpBorderColor);
        }

        private void DrawSkillSlots(WorldView world, SkillState skills)
        {
            float totalWidth = SkillState.BarSlotCount * SlotSize + (SkillState.BarSlotCount - 1) * SlotGap;
            float startX = (RefWidth - totalWidth) * 0.5f;
            float y = RefHeight - BottomMargin - SlotSize;

            for (int i = 0; i < SkillState.BarSlotCount; i++)
            {
                var rect = new Rect(startX + i * (SlotSize + SlotGap), y, SlotSize, SlotSize);
                DrawSingleSlot(rect, world, skills, i);
            }
        }

        private void DrawSingleSlot(Rect rect, WorldView world, SkillState skills, int index)
        {
            bool learned = _slotLearned[index];
            string skillId = _slotSkillIds[index];

            if (!learned)
            {
                DrawRect(rect, SlotLockedBackColor);
                DrawBorder(rect, BorderWidth, SlotLockedBorderColor);
                DrawColoredLabel(rect, _slotLockTexts[index], _slotLockStyle, TextDimColor);
                DrawColoredLabel(new Rect(rect.x + 3f, rect.y + 1f, 16f, 16f), KeyLabels[index], _keyStyle, TextDimColor);
                return;
            }

            bool enoughMp = skills.HasEnoughMp(skillId);
            DrawRect(rect, SlotBackColor);

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                world.TryCastSkillSlot(index);
            }

            Color nameColor = enoughMp ? TextLightColor : TextDimColor;
            var nameRect = new Rect(rect.x + 2f, rect.y + 10f, rect.width - 4f, rect.height - 12f);
            DrawColoredLabel(nameRect, _slotShortNames[index], _slotNameStyle, nameColor);

            float cdRemain = skills.GetCooldownRemaining(index);
            if (cdRemain > 0f)
            {
                float ratio = skills.GetCooldownRatio(index);
                float coverH = rect.height * ratio;
                DrawRect(new Rect(rect.x, rect.y + (rect.height - coverH), rect.width, coverH), CooldownOverlayColor);
                string cdText = FormatCooldownCached(index, cdRemain);
                DrawColoredLabel(rect, cdText, _cdStyle, TextLightColor);
            }

            DrawColoredLabel(new Rect(rect.x + 3f, rect.y + 1f, 16f, 16f), KeyLabels[index], _keyStyle, enoughMp ? KeyColor : TextDimColor);
            DrawBorder(rect, BorderWidth, enoughMp ? SlotReadyBorderColor : SlotNoMpBorderColor);
        }

        private string FormatCooldownCached(int index, float remainSeconds)
        {
            int tenths = Mathf.CeilToInt(remainSeconds * 10f);
            if (tenths != _cachedCdTenths[index])
            {
                _cachedCdTenths[index] = tenths;
                _cachedCdTexts[index] = remainSeconds >= 10f
                    ? $"{Mathf.CeilToInt(remainSeconds)}"
                    : $"{tenths / 10f:0.0}";
            }

            return _cachedCdTexts[index];
        }

        private void EnsureStyles()
        {
            if (_slotNameStyle != null)
            {
                return;
            }

            _slotNameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 11,
                wordWrap = true
            };

            _slotLockStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 11,
                wordWrap = true
            };

            _keyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = 11,
                fontStyle = FontStyle.Bold
            };

            _cdStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };

            _mpLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 13,
                fontStyle = FontStyle.Bold
            };

            _errorStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 15,
                fontStyle = FontStyle.Bold
            };

            _noticeStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };

            _worldBannerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };

            _qtyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.LowerRight,
                fontSize = 11,
                fontStyle = FontStyle.Bold
            };
        }

        private static string FormatTwoLineName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return "";
            }

            string trimmed = fullName.Trim();
            string[] words = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1)
            {
                return trimmed.Length > 8 ? trimmed.Substring(0, 8) : trimmed;
            }

            if (words.Length == 2)
            {
                return $"{words[0]}\n{words[1]}";
            }

            int split = (words.Length + 1) / 2;
            string line1 = string.Join(" ", words, 0, split);
            string line2 = string.Join(" ", words, split, words.Length - split);
            return $"{line1}\n{line2}";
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
