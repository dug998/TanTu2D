using System.Collections.Generic;
using Game.Client.World;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.Combat
{
    /// <summary>
    /// Xử lý phản hồi hình ảnh và âm thanh chiến đấu từ gói DAMAGE / DEATH (A2, A3, A4, A5, A9):
    /// khựng hình, giật lùi, chớp trắng, hoạt ảnh Hurt/Die/hồi sinh, số bay, rung màn hình và âm thanh tạm.
    /// </summary>
    public sealed class CombatFeedback : MonoBehaviour
    {
        private const float NormalHitstopSeconds = 0.04f;
        private const float CritHitstopSeconds = 0.09f;
        private const float NormalKnockbackPixels = 3f;
        private const float CritKnockbackPixels = 6f;
        private const float KnockbackDurationSeconds = 0.08f;
        private const int FlashFrames = 2;
        private const float RemoteSfxVolumeScale = 0.5f;
        private const float SkillFeedbackWindowSeconds = 0.25f;
        private const float BaseShakePixels = 2f;

        private readonly ScreenShake _screenShake = new ScreenShake();
        private FloatingNumberPool _floatingNumbers;
        private CombatSfx _sfx;
        private bool _hasPendingSkillFeedback;
        private float _pendingSkillHitstop;
        private int _pendingSkillShakePx;
        private float _pendingSkillExpireAt;
        private float _shakeScale = 1f;

        public CombatSfx Sfx => _sfx;

        /// <summary>Khởi tạo bể số bay và âm thanh tạm trên cùng đối tượng chiến đấu.</summary>
        public void Init()
        {
            if (_sfx == null)
            {
                _sfx = gameObject.AddComponent<CombatSfx>();
            }

            if (_floatingNumbers == null)
            {
                var poolGo = new GameObject("SoBay");
                poolGo.transform.SetParent(transform, false);
                _floatingNumbers = poolGo.AddComponent<FloatingNumberPool>();
                _floatingNumbers.Init();
            }
        }

        /// <summary>Áp dụng gói DAMAGE lên các thực thể liên quan trên map.</summary>
        public void HandleDamage(DamageMsg msg, EntityAvatar self, Dictionary<long, EntityAvatar> entities)
        {
            entities.TryGetValue(msg.SrcId, out EntityAvatar src);
            entities.TryGetValue(msg.DstId, out EntityAvatar dst);

            bool isSelfSrc = self != null && msg.SrcId == self.Id;
            bool isSelfDst = self != null && msg.DstId == self.Id;

            if (msg.Kind == DamageKind.Hoi)
            {
                HandleHeal(msg, dst, isSelfDst);
                return;
            }

            // Người chơi khác hoặc quái ra đòn: quay mặt và phát clip Attack trên client.
            if (src != null && !src.IsLocal && !src.IsDead && dst != null)
            {
                src.FaceToward(dst.Position);
                src.PlayAttack();
            }

            if (msg.Kind == DamageKind.Ne)
            {
                if (dst != null)
                {
                    dst.SetHp(msg.HpAfter);
                    _floatingNumbers?.ShowDamage(dst.Position, 0, DamageKind.Ne, isSelfDst);
                }

                return;
            }

            bool isCrit = msg.Kind == DamageKind.Bao;
            float hitstop = isCrit ? CritHitstopSeconds : NormalHitstopSeconds;
            int skillShakePx = 0;

            if (isSelfSrc && _hasPendingSkillFeedback)
            {
                _hasPendingSkillFeedback = false;
                if (Time.unscaledTime <= _pendingSkillExpireAt)
                {
                    if (_pendingSkillHitstop > hitstop)
                    {
                        hitstop = _pendingSkillHitstop;
                    }

                    skillShakePx = _pendingSkillShakePx;
                }
            }

            if (dst != null)
            {
                dst.SetHp(msg.HpAfter);
                dst.PlayHurtIfAllowed();

                float knockPx = isCrit ? CritKnockbackPixels : NormalKnockbackPixels;
                Vector2 srcPos = src != null ? src.Position : dst.Position;
                dst.TriggerKnockback(srcPos, knockPx / PlaceholderSprites.PixelsPerUnit, KnockbackDurationSeconds);
                dst.TriggerFlash(FlashFrames);

                _floatingNumbers?.ShowDamage(dst.Position, msg.Value, msg.Kind, isSelfDst);
            }

            // Khựng hình cả người đánh lẫn người bị đánh (A2) bằng tạm dừng RigAnimator, không đụng Time.timeScale.
            src?.TriggerHitstop(hitstop);
            dst?.TriggerHitstop(hitstop);

            // Rung màn hình (A5): khi chính mình gây/nhận bạo kích hoặc chiêu của mình có rung_man_px > 0.
            if (skillShakePx > 0)
            {
                TriggerSkillShake(skillShakePx);
            }
            else if (isCrit && (isSelfSrc || isSelfDst))
            {
                _shakeScale = 1f;
                _screenShake.TriggerCrit();
            }

            if (_sfx != null)
            {
                float scale = isSelfSrc || isSelfDst ? 1f : RemoteSfxVolumeScale;
                if (isCrit)
                {
                    _sfx.PlayCrit(scale);
                }
                else
                {
                    _sfx.PlayHit(scale);
                }
            }
        }

        /// <summary>Áp dụng gói DEATH: chuyển thực thể sang trạng thái chết, phát clip Die và âm thanh chết.</summary>
        public void HandleDeath(DeathMsg msg, EntityAvatar self, Dictionary<long, EntityAvatar> entities)
        {
            if (entities.TryGetValue(msg.EntityId, out EntityAvatar victim))
            {
                victim.MarkDead();
            }

            if (_sfx != null)
            {
                bool involved = self != null && (msg.EntityId == self.Id || msg.KillerId == self.Id);
                _sfx.PlayDeath(involved ? 1f : RemoteSfxVolumeScale);
            }
        }

        /// <summary>Đăng ký khựng hình và rung màn từ vfx_spec.csv để áp lên gói DAMAGE đầu tiên của chính mình sau CAST_START.</summary>
        public void QueueSkillFeedback(int hitStopMs, int shakePx)
        {
            if (hitStopMs <= 0 && shakePx <= 0)
            {
                return;
            }

            _hasPendingSkillFeedback = true;
            _pendingSkillHitstop = hitStopMs > 0 ? hitStopMs / 1000f : 0f;
            _pendingSkillShakePx = shakePx;
            _pendingSkillExpireAt = Time.unscaledTime + SkillFeedbackWindowSeconds;
        }

        /// <summary>Rung màn mạnh như bạo kích (sét Thiên Kiếp đánh trúng).</summary>
        public void ShakeStrong()
        {
            _shakeScale = 1f;
            _screenShake.TriggerCrit();
        }

        /// <summary>Hiện chữ bay ngắn trên đầu một vị trí thế giới (nhận đồ, linh thạch, kết quả cường hóa).</summary>
        public void ShowFloatingText(Vector2 worldPos, string text, Color color, float scale = 0.65f, float duration = 1.0f)
        {
            _floatingNumbers?.ShowText(worldPos, text, color, scale, duration);
        }

        /// <summary>Lấy độ lệch rung camera (đã làm tròn 1/64 ô) cho WorldView.LateUpdate.</summary>
        public Vector2 EvaluateShakeOffset(float dt)
        {
            Vector2 offset = _screenShake.EvaluateOffset(dt);
            if (offset.sqrMagnitude <= 0f)
            {
                _shakeScale = 1f;
                return Vector2.zero;
            }

            if (Mathf.Approximately(_shakeScale, 1f))
            {
                return offset;
            }

            float unitPerPx = 1f / PlaceholderSprites.PixelsPerUnit;
            float sx = Mathf.Round(offset.x * _shakeScale / unitPerPx) * unitPerPx;
            float sy = Mathf.Round(offset.y * _shakeScale / unitPerPx) * unitPerPx;
            return new Vector2(sx, sy);
        }

        /// <summary>Dọn số bay và dừng rung khi đổi map hoặc rời thế giới.</summary>
        public void ResetForMapChange()
        {
            _hasPendingSkillFeedback = false;
            _shakeScale = 1f;
            _screenShake.ResetShake();
            _floatingNumbers?.ClearAll();
        }

        private void TriggerSkillShake(int shakePx)
        {
            _shakeScale = Mathf.Max(1f, shakePx / BaseShakePixels);
            _screenShake.TriggerCrit();
        }

        private void HandleHeal(DamageMsg msg, EntityAvatar dst, bool isSelfDst)
        {
            if (dst == null)
            {
                return;
            }

            if (dst.IsDead && msg.HpAfter > 0)
            {
                dst.Revive(msg.HpAfter);
            }
            else
            {
                dst.SetHp(msg.HpAfter);
            }

            // Tự hồi máu / hồi sinh (SrcId == DstId): chỉ cập nhật thanh máu, không hiện số.
            if (msg.SrcId != msg.DstId)
            {
                _floatingNumbers?.ShowDamage(dst.Position, msg.Value, DamageKind.Hoi, isSelfDst);
            }
        }
    }
}
