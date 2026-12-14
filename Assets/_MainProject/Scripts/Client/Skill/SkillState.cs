using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Shared.Net.Messages;
using Game.Shared.Skill;
using UnityEngine;

namespace Game.Client.Skill
{
    /// <summary>
    /// Trạng thái tông phái, linh lực và 4 ô chiêu chủ động (A01–A04) phía client.
    /// Cập nhật từ ENTER_OK, SECT_CHOOSE_OK, MP_UPDATE, CAST_OK; server luôn giữ quyền quyết định.
    /// </summary>
    public sealed class SkillState
    {
        public const int BarSlotCount = 4;

        private const string PassiveType = "BI_DONG";
        private const float MillisecondsPerSecond = 1000f;

        private static readonly string[] ActiveSlotCodes = { "A01", "A02", "A03", "A04" };

        private readonly List<SkillSlot> _learned = new List<SkillSlot>(8);
        private readonly string[] _barSkillIds = { "", "", "", "" };
        private readonly bool[] _barLearned = new bool[BarSlotCount];
        private readonly float[] _readyAt = new float[BarSlotCount];
        private readonly float[] _cdTotalSeconds = new float[BarSlotCount];

        public string SectId { get; private set; } = "";
        public bool HasSect => !string.IsNullOrEmpty(SectId);
        public long Mp { get; private set; }
        public long MpMax { get; private set; }
        public IReadOnlyList<SkillSlot> LearnedSkills => _learned;
        public float[] ReadyAt => _readyAt;
        public int Version { get; private set; }
        public float MpFlashUntil { get; private set; }
        public string CastErrorText { get; private set; } = "";
        public float CastErrorUntil { get; private set; }

        /// <summary>Áp dụng thông tin phái, linh lực và kỹ năng khi vào thế giới (ENTER_OK).</summary>
        public void ApplyEnter(PlayerInfo player)
        {
            if (player == null)
            {
                Reset();
                return;
            }

            ApplySectAndSkills(player.Sect, player.Skills, player.Mp, player.MpMax);
        }

        /// <summary>Áp dụng gói SECT_CHOOSE_OK (bái nhập phái hoặc tự lĩnh ngộ chiêu mới khi lên tầng).</summary>
        public void ApplySectChoose(SectChooseOk ok)
        {
            if (ok == null)
            {
                return;
            }

            ApplySectAndSkills(ok.SectId, ok.Skills, ok.Mp, ok.MpMax);
        }

        /// <summary>Cập nhật linh lực hiện tại và tối đa từ gói MP_UPDATE.</summary>
        public void ApplyMpUpdate(MpUpdate update)
        {
            if (update == null)
            {
                return;
            }

            if (Mp == update.Mp && MpMax == update.MpMax)
            {
                return;
            }

            Mp = update.Mp;
            MpMax = update.MpMax;
            Version++;
        }

        /// <summary>Áp dụng gói CAST_OK: đặt thời điểm hết hồi chiêu theo Time.time và cập nhật MP.</summary>
        public void ApplyCastOk(CastOk ok)
        {
            if (ok == null)
            {
                return;
            }

            Mp = ok.Mp;
            MpMax = ok.MpMax;

            int slotIndex = FindBarSlotIndex(ok.SkillId);
            if (slotIndex >= 0)
            {
                float cdSec = ok.CdMs > 0 ? ok.CdMs / MillisecondsPerSecond : ClientData.SkillCdMs(ok.SkillId) / MillisecondsPerSecond;
                _readyAt[slotIndex] = Time.time + cdSec;
                _cdTotalSeconds[slotIndex] = cdSec;
            }

            Version++;
        }

        /// <summary>Xóa toàn bộ trạng thái chiêu khi thoát hoặc đổi nhân vật.</summary>
        public void Reset()
        {
            SectId = "";
            Mp = 0L;
            MpMax = 0L;
            _learned.Clear();
            for (int i = 0; i < BarSlotCount; i++)
            {
                _barSkillIds[i] = "";
                _barLearned[i] = false;
                _readyAt[i] = 0f;
                _cdTotalSeconds[i] = 0f;
            }

            MpFlashUntil = 0f;
            CastErrorText = "";
            CastErrorUntil = 0f;
            Version++;
        }

        /// <summary>Kích hoạt nháy đỏ thanh linh lực trong khoảng thời gian ngắn.</summary>
        public void TriggerMpFlash(float durationSeconds)
        {
            MpFlashUntil = Time.unscaledTime + Mathf.Max(0f, durationSeconds);
        }

        /// <summary>Ghi nhận câu lỗi tung chiêu ngắn để HUD hiển thị tạm.</summary>
        public void ShowCastError(string message, float durationSeconds)
        {
            CastErrorText = message ?? "";
            CastErrorUntil = Time.unscaledTime + Mathf.Max(0f, durationSeconds);
        }

        /// <summary>Lấy mã chiêu ở ô 0..3 (A01..A04); trả rỗng nếu chưa có phái hoặc thiếu dữ liệu.</summary>
        public string GetBarSkillId(int slotIndex)
        {
            return slotIndex >= 0 && slotIndex < BarSlotCount ? _barSkillIds[slotIndex] : "";
        }

        /// <summary>Kiểm tra ô 0..3 đã lĩnh ngộ hay chưa.</summary>
        public bool IsBarSlotLearned(int slotIndex)
        {
            return slotIndex >= 0 && slotIndex < BarSlotCount && _barLearned[slotIndex];
        }

        /// <summary>Số giây hồi chiêu còn lại của ô 0..3.</summary>
        public float GetCooldownRemaining(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= BarSlotCount)
            {
                return 0f;
            }

            return Mathf.Max(0f, _readyAt[slotIndex] - Time.time);
        }

        /// <summary>Tỉ lệ hồi chiêu còn lại (0..1) để vẽ lớp phủ tối trên ô chiêu.</summary>
        public float GetCooldownRatio(int slotIndex)
        {
            float remain = GetCooldownRemaining(slotIndex);
            if (remain <= 0f)
            {
                return 0f;
            }

            float total = _cdTotalSeconds[slotIndex];
            if (total <= 0f)
            {
                total = ClientData.SkillCdMs(_barSkillIds[slotIndex]) / MillisecondsPerSecond;
            }

            return total > 0f ? Mathf.Clamp01(remain / total) : 0f;
        }

        /// <summary>Kiểm tra ô chiêu có đang hồi chiêu hay không.</summary>
        public bool IsOnCooldown(int slotIndex)
        {
            return GetCooldownRemaining(slotIndex) > 0f;
        }

        /// <summary>Kiểm tra linh lực hiện tại có đủ tung chiêu hay không.</summary>
        public bool HasEnoughMp(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
            {
                return false;
            }

            long cost = SkillMath.MpCost(MpMax, ClientData.SkillMpBp(skillId));
            return Mp >= cost;
        }

        /// <summary>Tìm chỉ số ô A01..A04 (0..3) theo mã chiêu; không thuộc 4 ô trả -1.</summary>
        public int FindBarSlotIndex(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
            {
                return -1;
            }

            for (int i = 0; i < BarSlotCount; i++)
            {
                if (string.Equals(_barSkillIds[i], skillId, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private void ApplySectAndSkills(string rawSectId, SkillSlot[] skills, long mp, long mpMax)
        {
            SectId = NormalizeSectId(rawSectId);
            Mp = mp;
            MpMax = mpMax;

            _learned.Clear();
            for (int i = 0; i < BarSlotCount; i++)
            {
                _barSkillIds[i] = "";
                _barLearned[i] = false;
                _readyAt[i] = 0f;
                _cdTotalSeconds[i] = 0f;
            }

            if (HasSect)
            {
                PopulateSectBarSlots(SectId);
            }

            float now = Time.time;
            if (skills != null)
            {
                for (int i = 0; i < skills.Length; i++)
                {
                    SkillSlot slot = skills[i];
                    if (string.IsNullOrEmpty(slot.SkillId))
                    {
                        continue;
                    }

                    _learned.Add(slot);

                    if (string.Equals(ClientData.SkillLoai(slot.SkillId), PassiveType, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    int barIndex = FindBarSlotIndex(slot.SkillId);
                    if (barIndex < 0)
                    {
                        barIndex = FindSlotIndexByCode(ClientData.SkillSlotOf(slot.SkillId));
                        if (barIndex >= 0)
                        {
                            _barSkillIds[barIndex] = slot.SkillId;
                        }
                    }

                    if (barIndex >= 0)
                    {
                        _barLearned[barIndex] = true;
                        float totalCd = ClientData.SkillCdMs(slot.SkillId) / MillisecondsPerSecond;
                        _cdTotalSeconds[barIndex] = totalCd;
                        if (slot.CdRemainMs > 0)
                        {
                            float remain = slot.CdRemainMs / MillisecondsPerSecond;
                            _readyAt[barIndex] = now + remain;
                            if (remain > _cdTotalSeconds[barIndex])
                            {
                                _cdTotalSeconds[barIndex] = remain;
                            }
                        }
                    }
                }
            }

            Version++;
        }

        private void PopulateSectBarSlots(string sectId)
        {
            IReadOnlyList<string> sectSkills = ClientData.SkillsOfSect(sectId);
            for (int i = 0; i < sectSkills.Count; i++)
            {
                string skillId = sectSkills[i];
                if (string.Equals(ClientData.SkillLoai(skillId), PassiveType, StringComparison.Ordinal))
                {
                    continue;
                }

                int barIndex = FindSlotIndexByCode(ClientData.SkillSlotOf(skillId));
                if (barIndex >= 0 && string.IsNullOrEmpty(_barSkillIds[barIndex]))
                {
                    _barSkillIds[barIndex] = skillId;
                    _cdTotalSeconds[barIndex] = ClientData.SkillCdMs(skillId) / MillisecondsPerSecond;
                }
            }
        }

        private static string NormalizeSectId(string sectId)
        {
            if (string.IsNullOrWhiteSpace(sectId) || string.Equals(sectId, "NONE", StringComparison.OrdinalIgnoreCase))
            {
                return "";
            }

            return sectId.Trim();
        }

        private static int FindSlotIndexByCode(string slotCode)
        {
            for (int i = 0; i < ActiveSlotCodes.Length; i++)
            {
                if (string.Equals(ActiveSlotCodes[i], slotCode, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
