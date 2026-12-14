using System;
using Game.Client.Data;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Giao diện Thiên Kiếp TẠM (IMGUI) trên khung 1280×720: nút mở dự báo, popup UI_DOKIEP,
    /// HUD trong kiếp (mây tối, tiến độ đợt, thanh máu, 4 thẻ, log, hiệu ứng tia sét và kết quả).
    /// Thay ở M5 theo ui_lop1.md; chữ viết thẳng tiếng Việt vì màn này sẽ bỏ.
    /// </summary>
    public sealed class KiepGui
    {
        private const float RefWidth = 1280f;
        private const float RefHeight = 720f;

        private const float StartButtonX = 12f;
        private const float StartButtonY = 150f;
        private const float StartButtonWidth = 200f;
        private const float StartButtonHeight = 32f;
        private const float StartErrorOffsetX = 220f;
        private const float StartErrorOffsetY = 4f;
        private const float StartErrorWidth = 420f;
        private const float LabelHeight = 24f;

        private const float PreviewWidth = 420f;
        private const float PreviewHeight = 280f;
        private const float PreviewTitleSpace = 6f;
        private const float PreviewButtonHeight = 38f;
        private const int LowChanceThresholdBp = 3000;
        private const float BasisPointsDivisor = 100f;

        private const float TopPanelY = 14f;
        private const float TopPanelWidth = 520f;
        private const float TopPanelHeight = 124f;
        private const float TopPanelPadding = 12f;
        private const float TopTitleOffsetY = 8f;
        private const int DefaultTotalWaves = 6;
        private const float DotSize = 14f;
        private const float DotGap = 12f;
        private const float DotRowOffsetY = 38f;
        private const float HpBarOffsetY = 62f;
        private const float HpBarHeight = 22f;
        private const float EffectsOffsetY = 90f;
        private const float HpHighThreshold = 0.5f;
        private const float HpMidThreshold = 0.2f;

        private const float BottomPanelWidth = 900f;
        private const float BottomPanelHeight = 252f;
        private const float BottomPanelMargin = 20f;
        private const float BottomPanelPadding = 14f;
        private const float BottomHeaderOffsetY = 10f;
        private const float BottomDangerOffsetY = 38f;
        private const float BottomCardsOffsetY = 72f;
        private const float CountdownWidth = 170f;
        private const float DamageRangeWidth = 310f;
        private const float CardGap = 10f;
        private const float CardHeight = 166f;
        private const float CardInnerPad = 8f;
        private const float CardTitleOffsetY = 6f;
        private const float CardTitleHeight = 26f;
        private const float CardKindOffsetY = 32f;
        private const float CardKindHeight = 20f;
        private const float CardDescOffsetY = 54f;
        private const float CardDescHeight = 78f;
        private const float CardRecommendOffsetY = 136f;
        private const float CardRecommendHeight = 22f;

        private const int MaxVisibleLogLines = 3;
        private const float LogLineHeight = 22f;
        private const float LogBottomGap = 8f;
        private const float LogBackPadY = 2f;

        private const float BoltIntervalSeconds = 0.6f;
        private const float BoltDurationSeconds = 0.15f;
        private const float BoltWidth = 10f;
        private const float BoltSpreadX = 48f;
        private const float FlashStartAlpha = 0.3f;
        private const float HitTextDurationSeconds = 0.55f;
        private const float HitTextWidth = 180f;
        private const float HitTextHeight = 36f;
        private const float HitTextRiseSpeed = 40f;
        private const float HitTextBaseOffsetY = 20f;

        private const float FinishBannerSeconds = 3f;
        private const float FinishBannerHeight = 64f;
        private const float FinishFailBannerY = 210f;

        private const int FontSizeNormal = 18;
        private const int FontSizeHeader = 20;
        private const int FontSizeCardTitle = 17;
        private const int FontSizeCardKind = 14;
        private const int FontSizeCardDesc = 14;
        private const int FontSizeRecommend = 14;
        private const int FontSizeLog = 15;
        private const int FontSizeBoltText = 26;
        private const int FontSizeBanner = 38;

        private static readonly Color CloudOverlayColor = new Color(0f, 0f, 0f, 0.45f);
        private static readonly Color PanelBackColor = new Color(0.08f, 0.09f, 0.12f, 0.88f);
        private static readonly Color LogBackColor = new Color(0f, 0f, 0f, 0.5f);
        private static readonly Color BarBackColor = new Color(0f, 0f, 0f, 0.7f);
        private static readonly Color HpHighColor = new Color(0.25f, 0.8f, 0.35f, 1f);
        private static readonly Color HpMidColor = new Color(0.95f, 0.8f, 0.2f, 1f);
        private static readonly Color HpLowColor = new Color(0.9f, 0.25f, 0.25f, 1f);
        private static readonly Color DotDoneColor = new Color(1f, 0.85f, 0.25f, 1f);
        private static readonly Color DotCurrentColor = new Color(1f, 1f, 1f, 1f);
        private static readonly Color DotPendingColor = new Color(0.45f, 0.45f, 0.5f, 1f);
        private static readonly Color DangerSafeColor = new Color(0.35f, 0.9f, 0.45f, 1f);
        private static readonly Color DangerWarnColor = new Color(1f, 0.65f, 0.2f, 1f);
        private static readonly Color DangerHighColor = new Color(1f, 0.3f, 0.3f, 1f);
        private static readonly Color EffectTextColor = new Color(0.75f, 0.9f, 1f, 1f);
        private static readonly Color LogTextColor = new Color(0.94f, 0.94f, 0.86f, 1f);
        private static readonly Color CardRareColor = new Color(1f, 0.85f, 0.3f, 1f);
        private static readonly Color CardSafeKindColor = new Color(0.45f, 0.9f, 0.55f, 1f);
        private static readonly Color CardStrategyKindColor = new Color(0.45f, 0.8f, 1f, 1f);
        private static readonly Color CardRiskKindColor = new Color(1f, 0.5f, 0.35f, 1f);
        private static readonly Color CardRecommendBackColor = new Color(0.88f, 0.72f, 0.18f, 0.92f);
        private static readonly Color CardRecommendTextColor = new Color(0.08f, 0.08f, 0.08f, 1f);
        private static readonly Color BoltStrikeColor = new Color(1f, 0.96f, 0.65f, 1f);
        private static readonly Color BoltBlockedColor = new Color(0.35f, 0.78f, 1f, 1f);
        private static readonly Color ScreenFlashColor = new Color(1f, 1f, 1f, 1f);
        private static readonly Color DamageHitColor = new Color(1f, 0.25f, 0.25f, 1f);
        private static readonly Color FinishSuccessColor = new Color(1f, 0.88f, 0.3f, 1f);
        private static readonly Color FinishFailColor = new Color(1f, 0.3f, 0.3f, 1f);
        private static readonly Color TextNormalColor = new Color(0.95f, 0.95f, 0.95f, 1f);

        private KiepPreviewOk _preview;
        private bool _pending;
        private string _error = "";

        private string _previewDanText = "";
        private string _previewKhangText = "";
        private string _previewDotText = "";
        private string _previewKhaNangText = "";

        private int _cachedVersion = -1;
        private string _waveTitle = "";
        private string _pickHeader = "";
        private string _hpText = "";
        private string _effectsText = "";
        private string _dmgRangeText = "";
        private string[] _cardTitles = Array.Empty<string>();
        private string[] _cardKinds = Array.Empty<string>();
        private string[] _cardDescs = Array.Empty<string>();
        private bool[] _cardRares = Array.Empty<bool>();
        private string[] _hitTexts = Array.Empty<string>();
        private int _cachedSecondsLeft = -1;
        private string _countdownText = "";

        private GUIStyle _centerStyle;
        private GUIStyle _boldCenterStyle;
        private GUIStyle _rightStyle;
        private GUIStyle _cardTitleStyle;
        private GUIStyle _cardKindStyle;
        private GUIStyle _cardDescStyle;
        private GUIStyle _cardRecommendStyle;
        private GUIStyle _logStyle;
        private GUIStyle _boltTextStyle;
        private GUIStyle _bannerStyle;
        private GUIStyle _wrapLabelStyle;

        /// <summary>Vẽ nút độ kiếp, popup dự báo hoặc HUD Thiên Kiếp trên khung 1280×720.</summary>
        public void Draw(WorldView world)
        {
            if (world == null)
            {
                return;
            }

            EnsureStyles();

            KiepState kiep = world.Kiep;
            if (kiep.Active)
            {
                _preview = null;
                DrawActiveHud(kiep);
                return;
            }

            CultivationUpdate cultivation = world.Cultivation;
            if (cultivation == null)
            {
                _preview = null;
                _pending = false;
                return;
            }

            bool readyForKiep = cultivation.Block == CultivationBlock.DoKiep
                && cultivation.TuViCan > 0
                && cultivation.TuVi >= cultivation.TuViCan;
            if (!readyForKiep)
            {
                _preview = null;
                return;
            }

            DrawStartButton();

            if (_preview != null)
            {
                DrawPreview();
            }
        }

        private void EnsureStyles()
        {
            if (_centerStyle != null)
            {
                return;
            }

            _centerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = FontSizeNormal
            };

            _boldCenterStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = FontSizeHeader
            };

            _rightStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleRight,
                fontSize = FontSizeNormal
            };

            _cardTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = FontSizeCardTitle
            };

            _cardKindStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = FontSizeCardKind
            };

            _cardDescStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = FontSizeCardDesc,
                wordWrap = true
            };

            _cardRecommendStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = FontSizeRecommend
            };

            _logStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = FontSizeLog
            };

            _boltTextStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = FontSizeBoltText
            };

            _bannerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = FontSizeBanner
            };

            _wrapLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = FontSizeNormal,
                wordWrap = true
            };
        }

        private void DrawStartButton()
        {
            GUI.enabled = !_pending;
            if (GUI.Button(new Rect(StartButtonX, StartButtonY, StartButtonWidth, StartButtonHeight), _pending ? "…" : "Độ Thiên Kiếp"))
            {
                RequestPreview();
            }

            GUI.enabled = true;

            if (_preview == null && _error.Length > 0)
            {
                DrawColoredLabel(
                    new Rect(StartErrorOffsetX, StartButtonY + StartErrorOffsetY, StartErrorWidth, LabelHeight),
                    _error,
                    GUI.skin.label,
                    DangerHighColor);
            }
        }

        private void DrawPreview()
        {
            var box = new Rect(
                (RefWidth - PreviewWidth) * 0.5f,
                (RefHeight - PreviewHeight) * 0.5f,
                PreviewWidth,
                PreviewHeight);
            DrawRect(box, PanelBackColor);
            GUILayout.BeginArea(box, GUI.skin.box);

            GUILayout.Label("Độ Thiên Kiếp", _boldCenterStyle);
            GUILayout.Space(PreviewTitleSpace);
            GUILayout.Label(_previewDanText);
            GUILayout.Label(_previewKhangText);
            GUILayout.Label(_previewDotText);
            GUILayout.Label(_previewKhaNangText);

            bool lowChance = _preview.KhaNangBp < LowChanceThresholdBp;
            if (lowChance)
            {
                Color old = GUI.color;
                GUI.color = DangerHighColor;
                GUILayout.Label("Khả năng vượt kiếp thấp");
                GUI.color = old;
            }

            if (_error.Length > 0)
            {
                Color old = GUI.color;
                GUI.color = DangerHighColor;
                GUILayout.Label(_error, _wrapLabelStyle);
                GUI.color = old;
            }

            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUI.enabled = !_pending;

            string cancelText = lowChance ? "Chuẩn bị thêm" : "Hoãn";
            string startText = lowChance ? "Vẫn bắt đầu" : "Bắt đầu độ kiếp";
            if (GUILayout.Button(cancelText, GUILayout.Height(PreviewButtonHeight)))
            {
                _preview = null;
                _error = "";
            }

            if (GUILayout.Button(_pending ? "…" : startText, GUILayout.Height(PreviewButtonHeight)))
            {
                RequestStart();
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawActiveHud(KiepState kiep)
        {
            if (kiep.Finished && Time.unscaledTime - kiep.FinishedAt >= FinishBannerSeconds)
            {
                kiep.Active = false;
                return;
            }

            KiepWave wave = kiep.Wave;
            if (wave == null)
            {
                return;
            }

            RefreshCache(kiep, wave);

            // Phủ tối toàn màn hình tạo cảm giác mây kiếp.
            DrawRect(new Rect(0f, 0f, RefWidth, RefHeight), CloudOverlayColor);

            DrawTopPanel(kiep, wave);
            DrawLogLines(kiep);

            if (!kiep.Finished)
            {
                DrawBottomPanel(kiep, wave);
            }

            DrawLightningEffects(kiep);

            if (kiep.Finished && Time.unscaledTime >= kiep.FinishedAt)
            {
                DrawFinishBanner(kiep);
            }
        }

        private void RefreshCache(KiepState kiep, KiepWave wave)
        {
            if (_cachedVersion == kiep.Version)
            {
                return;
            }

            _cachedVersion = kiep.Version;
            int totalWaves = wave.TotalWaves > 0 ? wave.TotalWaves : DefaultTotalWaves;
            _waveTitle = $"Thiên kiếp · Đợt {wave.Wave}/{totalWaves}";
            _pickHeader = $"Đợt {wave.Wave}/{totalWaves} sắp giáng · chọn 1";
            _hpText = $"{kiep.CurrentHp:N0} / {wave.HpMax:N0}";
            _effectsText = wave.Effects != null && wave.Effects.Length > 0 ? string.Join(" · ", wave.Effects) : "";
            _dmgRangeText = $"Sét tới ≈ {wave.DmgMin:N0}–{wave.DmgMax:N0}";

            KiepCardOffer[] cards = wave.Cards ?? Array.Empty<KiepCardOffer>();
            int cardCount = cards.Length;
            _cardTitles = cardCount == 0 ? Array.Empty<string>() : new string[cardCount];
            _cardKinds = cardCount == 0 ? Array.Empty<string>() : new string[cardCount];
            _cardDescs = cardCount == 0 ? Array.Empty<string>() : new string[cardCount];
            _cardRares = cardCount == 0 ? Array.Empty<bool>() : new bool[cardCount];
            for (int i = 0; i < cardCount; i++)
            {
                string id = cards[i].CardId;
                bool rare = ClientData.KiepCardRare(id);
                string name = ClientData.KiepCardName(id);
                _cardRares[i] = rare;
                _cardTitles[i] = rare ? $"{name} ★" : name;
                _cardKinds[i] = ClientData.KiepCardKind(id);
                _cardDescs[i] = ClientData.KiepCardText(id);
            }

            KiepResult lastResult = kiep.LastResult;
            if (lastResult != null && lastResult.Hits != null && lastResult.Hits.Length > 0)
            {
                int hitCount = lastResult.Hits.Length;
                _hitTexts = new string[hitCount];
                for (int i = 0; i < hitCount; i++)
                {
                    long dmg = lastResult.Hits[i];
                    _hitTexts[i] = dmg == 0 ? "Chặn!" : $"-{dmg:N0}";
                }
            }
            else
            {
                _hitTexts = Array.Empty<string>();
            }
        }

        private void DrawTopPanel(KiepState kiep, KiepWave wave)
        {
            var panel = new Rect((RefWidth - TopPanelWidth) * 0.5f, TopPanelY, TopPanelWidth, TopPanelHeight);
            DrawRect(panel, PanelBackColor);
            GUI.Box(panel, GUIContent.none);

            DrawColoredLabel(
                new Rect(panel.x, panel.y + TopTitleOffsetY, panel.width, LabelHeight),
                _waveTitle,
                _boldCenterStyle,
                TextNormalColor);

            int totalWaves = wave.TotalWaves > 0 ? wave.TotalWaves : DefaultTotalWaves;
            DrawProgressDots(panel, wave.Wave, totalWaves, kiep.Finished && kiep.Success);

            var barRect = new Rect(
                panel.x + TopPanelPadding,
                panel.y + HpBarOffsetY,
                panel.width - TopPanelPadding * 2f,
                HpBarHeight);
            float hpRatio = wave.HpMax > 0 ? Mathf.Clamp01((float)kiep.CurrentHp / wave.HpMax) : 0f;
            DrawHealthBar(barRect, hpRatio, _hpText);

            if (_effectsText.Length > 0)
            {
                DrawColoredLabel(
                    new Rect(panel.x + TopPanelPadding, panel.y + EffectsOffsetY, panel.width - TopPanelPadding * 2f, LabelHeight),
                    _effectsText,
                    _centerStyle,
                    EffectTextColor);
            }
        }

        private static void DrawProgressDots(Rect panel, int currentWave, int totalWaves, bool allCleared)
        {
            float rowWidth = totalWaves * DotSize + Mathf.Max(0, totalWaves - 1) * DotGap;
            float startX = panel.x + (panel.width - rowWidth) * 0.5f;
            float y = panel.y + DotRowOffsetY;

            for (int i = 1; i <= totalWaves; i++)
            {
                Color dotColor;
                if (allCleared || i < currentWave)
                {
                    dotColor = DotDoneColor;
                }
                else if (i == currentWave)
                {
                    dotColor = DotCurrentColor;
                }
                else
                {
                    dotColor = DotPendingColor;
                }

                float x = startX + (i - 1) * (DotSize + DotGap);
                DrawRect(new Rect(x, y, DotSize, DotSize), dotColor);
            }
        }

        private void DrawHealthBar(Rect rect, float ratio, string text)
        {
            DrawRect(rect, BarBackColor);
            DrawRect(new Rect(rect.x, rect.y, rect.width * ratio, rect.height), GetHealthColor(ratio));
            DrawColoredLabel(rect, text, _centerStyle, TextNormalColor);
        }

        private void DrawLogLines(KiepState kiep)
        {
            int count = kiep.Log.Count;
            if (count == 0)
            {
                return;
            }

            int showCount = Mathf.Min(MaxVisibleLogLines, count);
            float bottomY = RefHeight - BottomPanelMargin - BottomPanelHeight;
            float totalHeight = showCount * LogLineHeight;
            float startY = bottomY - LogBottomGap - totalHeight;
            float x = (RefWidth - BottomPanelWidth) * 0.5f;

            DrawRect(new Rect(x, startY - LogBackPadY, BottomPanelWidth, totalHeight + LogBackPadY * 2f), LogBackColor);

            int firstIndex = count - showCount;
            for (int i = 0; i < showCount; i++)
            {
                var lineRect = new Rect(x + BottomPanelPadding, startY + i * LogLineHeight, BottomPanelWidth - BottomPanelPadding * 2f, LogLineHeight);
                DrawColoredLabel(lineRect, kiep.Log[firstIndex + i], _logStyle, LogTextColor);
            }
        }

        private void DrawBottomPanel(KiepState kiep, KiepWave wave)
        {
            float panelX = (RefWidth - BottomPanelWidth) * 0.5f;
            float panelY = RefHeight - BottomPanelMargin - BottomPanelHeight;
            var panel = new Rect(panelX, panelY, BottomPanelWidth, BottomPanelHeight);
            DrawRect(panel, PanelBackColor);
            GUI.Box(panel, GUIContent.none);

            float innerX = panel.x + BottomPanelPadding;
            float innerWidth = panel.width - BottomPanelPadding * 2f;

            // Dòng 1: tiêu đề đợt + đếm ngược giây còn lại (không tự gửi khi hết giờ).
            DrawColoredLabel(
                new Rect(innerX, panel.y + BottomHeaderOffsetY, innerWidth - CountdownWidth, LabelHeight),
                _pickHeader,
                GUI.skin.label,
                TextNormalColor);

            int secondsLeft = Mathf.Max(0, Mathf.CeilToInt(kiep.DeadlineAt - Time.unscaledTime));
            if (secondsLeft != _cachedSecondsLeft)
            {
                _cachedSecondsLeft = secondsLeft;
                _countdownText = $"Còn {secondsLeft}s";
            }

            string rightText = kiep.Picked ? "Đang giáng sét…" : _countdownText;
            DrawColoredLabel(
                new Rect(innerX + innerWidth - CountdownWidth, panel.y + BottomHeaderOffsetY, CountdownWidth, LabelHeight),
                rightText,
                _rightStyle,
                TextNormalColor);

            // Dòng 2: khoảng sát thương dự kiến + nhãn nguy hiểm màu.
            DrawColoredLabel(
                new Rect(innerX, panel.y + BottomDangerOffsetY, DamageRangeWidth, LabelHeight),
                _dmgRangeText,
                GUI.skin.label,
                TextNormalColor);

            DrawColoredLabel(
                new Rect(innerX + DamageRangeWidth, panel.y + BottomDangerOffsetY, innerWidth - DamageRangeWidth, LabelHeight),
                GetDangerLabel(wave.Danger),
                GUI.skin.label,
                GetDangerColor(wave.Danger));

            // Dòng 3: 4 thẻ ngang nhau.
            KiepCardOffer[] cards = wave.Cards;
            if (cards == null || cards.Length == 0)
            {
                return;
            }

            int cardCount = cards.Length;
            float cardWidth = (innerWidth - (cardCount - 1) * CardGap) / cardCount;
            float cardY = panel.y + BottomCardsOffsetY;

            GUI.enabled = !kiep.Picked;
            for (int i = 0; i < cardCount; i++)
            {
                var cardRect = new Rect(innerX + i * (cardWidth + CardGap), cardY, cardWidth, CardHeight);
                DrawCard(cardRect, kiep, wave, i, cards[i].Recommended);
            }

            GUI.enabled = true;
        }

        private void DrawCard(Rect rect, KiepState kiep, KiepWave wave, int index, bool recommended)
        {
            if (GUI.Button(rect, GUIContent.none))
            {
                SendPick(kiep, wave.Wave, index);
            }

            float textX = rect.x + CardInnerPad;
            float textWidth = rect.width - CardInnerPad * 2f;

            string title = index < _cardTitles.Length ? _cardTitles[index] : "";
            string kind = index < _cardKinds.Length ? _cardKinds[index] : "";
            string desc = index < _cardDescs.Length ? _cardDescs[index] : "";
            bool rare = index < _cardRares.Length && _cardRares[index];

            DrawColoredLabel(
                new Rect(textX, rect.y + CardTitleOffsetY, textWidth, CardTitleHeight),
                title,
                _cardTitleStyle,
                rare ? CardRareColor : TextNormalColor);

            DrawColoredLabel(
                new Rect(textX, rect.y + CardKindOffsetY, textWidth, CardKindHeight),
                kind,
                _cardKindStyle,
                GetCardKindColor(kind));

            DrawColoredLabel(
                new Rect(textX, rect.y + CardDescOffsetY, textWidth, CardDescHeight),
                desc,
                _cardDescStyle,
                TextNormalColor);

            if (recommended)
            {
                var badgeRect = new Rect(textX, rect.y + CardRecommendOffsetY, textWidth, CardRecommendHeight);
                DrawRect(badgeRect, CardRecommendBackColor);
                DrawColoredLabel(badgeRect, "Gợi ý", _cardRecommendStyle, CardRecommendTextColor);
            }
        }

        private void DrawLightningEffects(KiepState kiep)
        {
            KiepResult result = kiep.LastResult;
            if (result == null || result.Hits == null || result.Hits.Length == 0)
            {
                return;
            }

            int boltCount = result.Hits.Length;
            float elapsed = Time.unscaledTime - kiep.ResultAt;
            float totalDuration = boltCount * BoltIntervalSeconds;
            if (elapsed < 0f || elapsed >= totalDuration)
            {
                return;
            }

            float centerY = RefHeight * 0.5f;
            float maxFlashAlpha = 0f;

            for (int i = 0; i < boltCount; i++)
            {
                float dt = elapsed - i * BoltIntervalSeconds;
                if (dt < 0f)
                {
                    break;
                }

                bool blocked = result.Hits[i] == 0;
                float x = RefWidth * 0.5f + (i - (boltCount - 1) * 0.5f) * BoltSpreadX;

                if (dt < BoltDurationSeconds)
                {
                    Color boltColor = blocked ? BoltBlockedColor : BoltStrikeColor;
                    DrawRect(new Rect(x - BoltWidth * 0.5f, 0f, BoltWidth, centerY), boltColor);

                    float flashAlpha = FlashStartAlpha * (1f - dt / BoltDurationSeconds);
                    if (flashAlpha > maxFlashAlpha)
                    {
                        maxFlashAlpha = flashAlpha;
                    }
                }

                if (dt < HitTextDurationSeconds)
                {
                    string hitText = i < _hitTexts.Length ? _hitTexts[i] : "";
                    float textY = centerY - HitTextBaseOffsetY - dt * HitTextRiseSpeed;
                    var textRect = new Rect(x - HitTextWidth * 0.5f, textY, HitTextWidth, HitTextHeight);
                    DrawColoredLabel(textRect, hitText, _boltTextStyle, blocked ? BoltBlockedColor : DamageHitColor);
                }
            }

            if (maxFlashAlpha > 0f)
            {
                Color flash = ScreenFlashColor;
                flash.a = maxFlashAlpha;
                DrawRect(new Rect(0f, 0f, RefWidth, RefHeight), flash);
            }
        }

        private void DrawFinishBanner(KiepState kiep)
        {
            string message = kiep.Success ? "Vượt kiếp thành công!" : "Độ kiếp thất bại";
            Color color = kiep.Success ? FinishSuccessColor : FinishFailColor;
            float y = kiep.Success ? (RefHeight - FinishBannerHeight) * 0.5f : FinishFailBannerY;
            DrawColoredLabel(new Rect(0f, y, RefWidth, FinishBannerHeight), message, _bannerStyle, color);
        }

        private void RequestPreview()
        {
            _pending = true;
            _error = "";
            NetClient.Instance.Request(Op.KiepPreview, new KiepSupportReq(), HandlePreviewReply);
        }

        private void RequestStart()
        {
            _pending = true;
            _error = "";
            NetClient.Instance.Request(Op.KiepStart, new KiepSupportReq(), HandleStartReply);
        }

        private static void SendPick(KiepState kiep, byte wave, int cardIndex)
        {
            kiep.Picked = true;
            NetClient.Instance.Request(
                Op.KiepPick,
                new KiepPick { Wave = wave, CardIndex = (byte)cardIndex },
                IgnorePickReply);
        }

        private void HandlePreviewReply(PacketHeader header, ByteBuffer body)
        {
            _pending = false;
            if (header.Op == Op.Error)
            {
                _error = ClientData.Error(PacketCodec.ReadBody<ErrorMsg>(body).Code);
                return;
            }

            _preview = PacketCodec.ReadBody<KiepPreviewOk>(body);
            _previewDanText = _preview.DuDan ? "Đan độ kiếp: có" : "Đan độ kiếp: thiếu";
            _previewKhangText = $"Kháng lôi: {FormatPercent(_preview.KhangLoiBp)}";
            _previewDotText = $"Số đợt: {_preview.SoDot}";
            _previewKhaNangText = $"Khả năng vượt kiếp: {FormatPercent(_preview.KhaNangBp)}";
        }

        private void HandleStartReply(PacketHeader header, ByteBuffer body)
        {
            _pending = false;
            if (header.Op == Op.Error)
            {
                _error = ClientData.Error(PacketCodec.ReadBody<ErrorMsg>(body).Code);
                return;
            }

            _preview = null;
            _error = "";
        }

        private static void IgnorePickReply(PacketHeader header, ByteBuffer body)
        {
            // Bỏ qua phản hồi KIEP_PICK_OK; kết quả thực tế đến qua gói đẩy KIEP_RESULT / KIEP_WAVE.
        }

        private static void DrawRect(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawColoredLabel(Rect rect, string text, GUIStyle style, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.Label(rect, text, style);
            GUI.color = old;
        }

        private static string FormatPercent(int bp) => $"{bp / BasisPointsDivisor:0.##}%";

        private static Color GetHealthColor(float ratio)
        {
            if (ratio > HpHighThreshold)
            {
                return HpHighColor;
            }

            if (ratio >= HpMidThreshold)
            {
                return HpMidColor;
            }

            return HpLowColor;
        }

        private static string GetDangerLabel(KiepDanger danger)
        {
            switch (danger)
            {
                case KiepDanger.AnToan:
                    return "Tương đối an toàn";
                case KiepDanger.NguyHiem:
                    return "Nguy hiểm: bạo phát có thể kết liễu";
                case KiepDanger.RatNguyHiem:
                    return "Rất nguy hiểm: có thể tử vong";
                default:
                    return "";
            }
        }

        private static Color GetDangerColor(KiepDanger danger)
        {
            switch (danger)
            {
                case KiepDanger.AnToan:
                    return DangerSafeColor;
                case KiepDanger.NguyHiem:
                    return DangerWarnColor;
                case KiepDanger.RatNguyHiem:
                    return DangerHighColor;
                default:
                    return TextNormalColor;
            }
        }

        private static Color GetCardKindColor(string kind)
        {
            switch (kind)
            {
                case "An toàn":
                    return CardSafeKindColor;
                case "Chiến lược":
                    return CardStrategyKindColor;
                case "Mạo hiểm":
                    return CardRiskKindColor;
                default:
                    return TextNormalColor;
            }
        }
    }
}
