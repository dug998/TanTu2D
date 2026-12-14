using System;
using System.Collections.Generic;
using Game.Client.Combat;
using Game.Client.Data;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using GameUp.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Client.Skill
{
    /// <summary>
    /// Đọc phím 1–4 (hoặc bấm ô trên HUD) để tung 4 chiêu chủ động A01–A04.
    /// Kiểm cục bộ hồi chiêu / linh lực để phản hồi ngay, gửi gói CAST lên server quyết định.
    /// </summary>
    public sealed class SkillInput : MonoBehaviour
    {
        private const string Tag = "Skill";
        private const float MpFlashSeconds = 0.3f;
        private const float ErrorShowSeconds = 1.5f;
        private const float FallbackPointRangeTiles = 2f;
        private const float FallbackSearchRangeTiles = 5f;
        private const string TargetSelf = "SELF";
        private const string TargetPoint = "POINT";

        private SkillState _state;
        private AttackInput _attackInput;
        private EntityAvatar _self;
        private Dictionary<long, EntityAvatar> _entities;
        private bool _blocked;
        private int _castSeq;

        /// <summary>Gắn trạng thái chiêu và bộ chọn mục tiêu hiện có.</summary>
        public void Init(SkillState state, AttackInput attackInput)
        {
            _state = state;
            _attackInput = attackInput;
        }

        /// <summary>Cập nhật tham chiếu hiện tại và đọc phím 1–4 mỗi khung hình.</summary>
        public void Tick(EntityAvatar self, Dictionary<long, EntityAvatar> entities, bool blocked)
        {
            _self = self;
            _entities = entities;
            _blocked = blocked;

            if (!CanCastNow())
            {
                return;
            }

            int pressedSlot = ReadPressedSlot();
            if (pressedSlot >= 0)
            {
                TryCastSlot(pressedSlot);
            }
        }

        /// <summary>Thử tung chiêu ở ô 0..3 (A01..A04); dùng chung cho phím tắt và bấm chuột trên thanh chiêu.</summary>
        public void TryCastSlot(int slotIndex)
        {
            if (!CanCastNow() || slotIndex < 0 || slotIndex >= SkillState.BarSlotCount)
            {
                return;
            }

            if (!_state.IsBarSlotLearned(slotIndex))
            {
                return;
            }

            string skillId = _state.GetBarSkillId(slotIndex);
            if (string.IsNullOrEmpty(skillId))
            {
                return;
            }

            if (_state.IsOnCooldown(slotIndex))
            {
                return;
            }

            if (!_state.HasEnoughMp(skillId))
            {
                _state.TriggerMpFlash(MpFlashSeconds);
                return;
            }

            SendCastRequest(skillId);
        }

        private bool CanCastNow()
        {
            return !_blocked
                && _self != null
                && !_self.IsDead
                && !_self.IsDespawning
                && _state != null
                && _state.HasSect;
        }

        private void SendCastRequest(string skillId)
        {
            string chon = ClientData.SkillChon(skillId);
            float range = ClientData.SkillTamTiles(skillId);
            Vector2 selfPos = _self.Position;

            long targetId = 0L;
            float aimX = selfPos.x;
            float aimY = selfPos.y;

            if (!string.Equals(chon, TargetSelf, StringComparison.OrdinalIgnoreCase))
            {
                EntityAvatar target = ResolveTarget(selfPos, range);
                if (target != null)
                {
                    targetId = target.Id;
                    aimX = target.Position.x;
                    aimY = target.Position.y;
                }
                else if (string.Equals(chon, TargetPoint, StringComparison.OrdinalIgnoreCase))
                {
                    Vector2 facing = _self.FacingDirection;
                    if (facing.sqrMagnitude < 0.0001f)
                    {
                        facing = Vector2.right;
                    }

                    float dist = range > 0f ? range : FallbackPointRangeTiles;
                    Vector2 point = selfPos + facing.normalized * dist;
                    aimX = point.x;
                    aimY = point.y;
                }
            }

            var req = new CastReq
            {
                SkillId = skillId,
                TargetId = targetId,
                X = aimX,
                Y = aimY,
                Seq = ++_castSeq
            };

            NetClient.Instance.Request(Op.Cast, req, OnCastReply);
        }

        private EntityAvatar ResolveTarget(Vector2 selfPos, float rangeTiles)
        {
            EntityAvatar locked = _attackInput != null ? _attackInput.CurrentTarget : null;
            if (locked != null && !locked.IsDead && !locked.IsDespawning && locked.Kind == EntityKind.Mob)
            {
                return locked;
            }

            float searchRange = rangeTiles > 0f ? rangeTiles : FallbackSearchRangeTiles;
            return AttackInput.FindNearestLivingMob(selfPos, searchRange, _entities);
        }

        private void OnCastReply(PacketHeader header, ByteBuffer body)
        {
            if (header.Op == Op.Error)
            {
                ErrorMsg error = PacketCodec.ReadBody<ErrorMsg>(body);
                string message = ClientData.Error(error.Code);
                if (string.Equals(error.Code, ErrorCode.ThieuLinhLuc, StringComparison.Ordinal))
                {
                    _state?.TriggerMpFlash(MpFlashSeconds);
                }

                _state?.ShowCastError(message, ErrorShowSeconds);
                GULogger.Verbose(Tag, $"CAST bị từ chối: {error.Code} ({message})");
                return;
            }

            if (string.Equals(header.Op, Op.Ok(Op.Cast), StringComparison.Ordinal))
            {
                CastOk ok = PacketCodec.ReadBody<CastOk>(body);
                _state?.ApplyCastOk(ok);
            }
        }

        private static int ReadPressedSlot()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return -1;
            }

            if (keyboard.digit1Key.wasPressedThisFrame) return 0;
            if (keyboard.digit2Key.wasPressedThisFrame) return 1;
            if (keyboard.digit3Key.wasPressedThisFrame) return 2;
            if (keyboard.digit4Key.wasPressedThisFrame) return 3;
            return -1;
        }
    }
}
