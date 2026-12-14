using System.Collections.Generic;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using GameUp.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Client.Combat
{
    /// <summary>
    /// Đọc phím đánh thường (J / Space), tự chọn quái gần nhất trong 5 ô (giữ trong 6 ô),
    /// vẽ vòng chọn dưới chân mục tiêu, phát hoạt ảnh vung tay ngay khung bấm (A1) và gửi gói ATTACK.
    /// </summary>
    public sealed class AttackInput : MonoBehaviour
    {
        private const string Tag = "Combat";
        private const float AttackCooldownSeconds = 0.8f;
        private const float AcquireRangeTiles = 5f;
        private const float KeepRangeTiles = 6f;

        private CombatSfx _sfx;
        private SpriteRenderer _targetRing;
        private EntityAvatar _currentTarget;
        private float _nextAttackAt;

        /// <summary>Mục tiêu quái đang được khóa hiện tại (null nếu không có).</summary>
        public EntityAvatar CurrentTarget => _currentTarget;

        /// <summary>Gắn bộ phát âm thanh và tạo vòng tròn chọn mục tiêu dưới chân quái.</summary>
        public void Init(CombatSfx sfx)
        {
            _sfx = sfx;
            if (_targetRing == null)
            {
                var ringGo = new GameObject("VongChonMucTieu");
                ringGo.transform.SetParent(transform, false);
                _targetRing = ringGo.AddComponent<SpriteRenderer>();
                _targetRing.sprite = PlaceholderSprites.TargetRing;
                _targetRing.gameObject.SetActive(false);
            }
        }

        /// <summary>Cập nhật mục tiêu, vị trí vòng chọn và kiểm tra bấm phím đánh ở mỗi khung hình.</summary>
        public void Tick(EntityAvatar self, Dictionary<long, EntityAvatar> entities)
        {
            if (self == null || self.IsDead)
            {
                ClearTarget();
                return;
            }

            UpdateTarget(self, entities);
            UpdateTargetRing();

            if (!IsAttackKeyPressed())
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now < _nextAttackAt)
            {
                return;
            }

            ExecuteBasicAttack(self, now);
        }

        /// <summary>Bỏ mục tiêu nếu thực thể vừa chết hoặc rời map.</summary>
        public void NotifyEntityRemoved(long entityId)
        {
            if (_currentTarget != null && _currentTarget.Id == entityId)
            {
                ClearTarget();
            }
        }

        /// <summary>Xóa mục tiêu hiện tại và ẩn vòng tròn chọn.</summary>
        public void ClearTarget()
        {
            _currentTarget = null;
            if (_targetRing != null && _targetRing.gameObject.activeSelf)
            {
                _targetRing.gameObject.SetActive(false);
            }
        }

        private void ExecuteBasicAttack(EntityAvatar self, float now)
        {
            _nextAttackAt = now + AttackCooldownSeconds;

            double pressMs = Time.realtimeSinceStartupAsDouble * 1000.0;
            EntityAvatar target = _currentTarget;
            if (target != null)
            {
                self.FaceToward(target.Position);
            }

            self.PlayAttack();
            double playMs = Time.realtimeSinceStartupAsDouble * 1000.0;

            if (_sfx != null)
            {
                _sfx.PlaySwing();
            }

            long targetId = target != null ? target.Id : 0;
            GULogger.Verbose(Tag, $"Đánh thường: bấm={pressMs:0.0} ms, phát={playMs:0.0} ms, trễ={playMs - pressMs:0.00} ms, mục tiêu={targetId}");

            if (target != null)
            {
                NetClient.Instance.Request(Op.Attack, new AttackReq { TargetId = target.Id }, OnAttackReply);
            }
        }

        private void UpdateTarget(EntityAvatar self, Dictionary<long, EntityAvatar> entities)
        {
            Vector2 selfPos = self.Position;

            if (_currentTarget != null && IsValidTarget(_currentTarget, entities))
            {
                float keepSqr = KeepRangeTiles * KeepRangeTiles;
                if ((_currentTarget.Position - selfPos).sqrMagnitude <= keepSqr)
                {
                    return;
                }
            }

            _currentTarget = FindNearestLivingMob(selfPos, AcquireRangeTiles, entities);
        }

        private void UpdateTargetRing()
        {
            if (_targetRing == null)
            {
                return;
            }

            if (_currentTarget == null || _currentTarget.IsDead || _currentTarget.IsDespawning)
            {
                if (_targetRing.gameObject.activeSelf)
                {
                    _targetRing.gameObject.SetActive(false);
                }

                return;
            }

            if (!_targetRing.gameObject.activeSelf)
            {
                _targetRing.gameObject.SetActive(true);
            }

            Vector2 pos = _currentTarget.Position;
            _targetRing.transform.position = new Vector3(pos.x, pos.y, 0f);
            _targetRing.sortingOrder = _currentTarget.SortingOrder - 2;
        }

        /// <summary>Tìm quái sống gần nhất trong tầm chỉ định tính theo ô.</summary>
        public static EntityAvatar FindNearestLivingMob(Vector2 origin, float rangeTiles, Dictionary<long, EntityAvatar> entities)
        {
            if (entities == null || rangeTiles <= 0f)
            {
                return null;
            }

            EntityAvatar nearest = null;
            float bestSqr = rangeTiles * rangeTiles;

            foreach (EntityAvatar avatar in entities.Values)
            {
                if (avatar == null || avatar.Kind != EntityKind.Mob || avatar.IsDead || avatar.IsDespawning)
                {
                    continue;
                }

                float sqrDist = (avatar.Position - origin).sqrMagnitude;
                if (sqrDist <= bestSqr)
                {
                    bestSqr = sqrDist;
                    nearest = avatar;
                }
            }

            return nearest;
        }

        private static bool IsValidTarget(EntityAvatar target, Dictionary<long, EntityAvatar> entities)
        {
            return target != null
                && !target.IsDead
                && !target.IsDespawning
                && target.Kind == EntityKind.Mob
                && entities.TryGetValue(target.Id, out EntityAvatar existing)
                && existing == target;
        }

        private static bool IsAttackKeyPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            return keyboard.jKey.isPressed || keyboard.spaceKey.isPressed;
        }

        private static void OnAttackReply(PacketHeader header, ByteBuffer body)
        {
            if (header.Op == Op.Error)
            {
                ErrorMsg error = PacketCodec.ReadBody<ErrorMsg>(body);
                GULogger.Verbose(Tag, $"ATTACK bị từ chối: {error.Code}");
            }
        }
    }
}
