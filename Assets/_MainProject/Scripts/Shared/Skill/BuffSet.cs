using System;
using System.Collections.Generic;

namespace Game.Shared.Skill
{
    /// <summary>Tập buff/debuff đang gắn trên một thực thể (chỉ dùng trên luồng game).</summary>
    public sealed class BuffSet
    {
        private const string ImmuneControlBuffId = "BUFF_MIEN_KC";

        private readonly List<BuffInstance> _active = new List<BuffInstance>();

        /// <summary>Danh sách buff đang còn hiệu lực.</summary>
        public IReadOnlyList<BuffInstance> Active => _active;

        /// <summary>Có buff nào chặn di chuyển hay không.</summary>
        public bool BlocksMove
        {
            get
            {
                for (int i = 0; i < _active.Count; i++)
                {
                    if (_active[i].Row != null && _active[i].Row.ChanDiChuyen)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Có buff nào chặn đánh thường hay không.</summary>
        public bool BlocksAttack
        {
            get
            {
                for (int i = 0; i < _active.Count; i++)
                {
                    if (_active[i].Row != null && _active[i].Row.ChanDanhThuong)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Có buff nào chặn thi triển thần thông hay không.</summary>
        public bool BlocksSkill
        {
            get
            {
                for (int i = 0; i < _active.Count; i++)
                {
                    if (_active[i].Row != null && _active[i].Row.ChanThanThong)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Đang miễn nhiễm khống chế (có buff BUFF_MIEN_KC).</summary>
        public bool ImmuneToControl => Has(ImmuneControlBuffId);

        /// <summary>Gắn hoặc cập nhật một buff theo luật gắn lại (LAM_MOI, LAY_LON, CONG_TANG).</summary>
        public BuffChange Apply(
            BuffRow row,
            long sourceId,
            int valueBp,
            int durationMs,
            long nowMs,
            long sourceAtk,
            int sourceLevel)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            long newExpireMs = nowMs + durationMs;
            BuffInstance existing = Get(row.Id);
            if (existing == null)
            {
                var added = new BuffInstance
                {
                    Row = row,
                    SourceId = sourceId,
                    ValueBp = valueBp,
                    Stacks = 1,
                    ExpireMs = newExpireMs,
                    NextTickMs = row.TickMs > 0 ? nowMs + row.TickMs : 0L,
                    SourceAtk = sourceAtk,
                    SourceLevel = sourceLevel
                };
                _active.Add(added);
                return BuffChange.Added;
            }

            if (string.Equals(row.LuatGanLai, "LAY_LON", StringComparison.OrdinalIgnoreCase))
            {
                if (valueBp > existing.ValueBp)
                {
                    existing.ValueBp = valueBp;
                    existing.SourceId = sourceId;
                    existing.SourceAtk = sourceAtk;
                    existing.SourceLevel = sourceLevel;
                }

                if (newExpireMs > existing.ExpireMs)
                {
                    existing.ExpireMs = newExpireMs;
                }
            }
            else if (string.Equals(row.LuatGanLai, "CONG_TANG", StringComparison.OrdinalIgnoreCase))
            {
                int maxStacks = row.TangToiDa > 0 ? row.TangToiDa : 1;
                existing.Stacks = Math.Min(existing.Stacks + 1, maxStacks);
                existing.ValueBp = valueBp;
                existing.SourceId = sourceId;
                existing.SourceAtk = sourceAtk;
                existing.SourceLevel = sourceLevel;
                existing.ExpireMs = newExpireMs;
            }
            else
            {
                existing.Row = row;
                existing.ValueBp = valueBp;
                existing.SourceId = sourceId;
                existing.SourceAtk = sourceAtk;
                existing.SourceLevel = sourceLevel;
                existing.ExpireMs = newExpireMs;
            }

            if (existing.NextTickMs <= 0L && row.TickMs > 0)
            {
                existing.NextTickMs = nowMs + row.TickMs;
            }

            return BuffChange.Refreshed;
        }

        /// <summary>Kiểm tra thực thể có đang mang buff với mã chỉ định hay không.</summary>
        public bool Has(string buffId)
        {
            return FindIndex(buffId) >= 0;
        }

        /// <summary>Lấy thể hiện buff đang gắn theo mã; trả null nếu không có.</summary>
        public BuffInstance Get(string buffId)
        {
            int idx = FindIndex(buffId);
            return idx >= 0 ? _active[idx] : null;
        }

        /// <summary>Gỡ buff theo mã; trả true nếu đã tìm thấy và gỡ.</summary>
        public bool Remove(string buffId)
        {
            int idx = FindIndex(buffId);
            if (idx < 0)
            {
                return false;
            }

            _active.RemoveAt(idx);
            return true;
        }

        /// <summary>Xoá toàn bộ buff đang gắn.</summary>
        public void Clear()
        {
            _active.Clear();
        }

        /// <summary>
        /// Tổng biến thiên phần vạn (bp) của một chỉ số từ mọi buff đang gắn.
        /// Buff tốt mang dấu dương, buff xấu mang dấu âm; kẹp trong [-GioiHanTongBp, GioiHanTongBp] theo giới hạn lớn nhất của các buff khớp.
        /// </summary>
        public int StatModBp(string chiSo)
        {
            if (string.IsNullOrEmpty(chiSo))
            {
                return 0;
            }

            long total = 0L;
            int maxCap = 0;
            for (int i = 0; i < _active.Count; i++)
            {
                BuffInstance inst = _active[i];
                if (inst.Row == null || !string.Equals(inst.Row.ChiSo, chiSo, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                long amount = (long)inst.ValueBp * inst.Stacks;
                total += inst.Row.Tot ? amount : -amount;
                if (inst.Row.GioiHanTongBp > maxCap)
                {
                    maxCap = inst.Row.GioiHanTongBp;
                }
            }

            if (maxCap > 0)
            {
                if (total > maxCap)
                {
                    total = maxCap;
                }
                else if (total < -maxCap)
                {
                    total = -maxCap;
                }
            }

            return (int)total;
        }

        /// <summary>
        /// Cập nhật nhịp tick và hết hạn cho toàn bộ buff tại mốc <paramref name="nowMs"/> (không cấp phát bộ nhớ).
        /// Người gọi tự gọi Clear cho <paramref name="dueTicks"/> và <paramref name="expired"/> trước khi truyền vào.
        /// </summary>
        public void Tick(long nowMs, List<BuffInstance> dueTicks, List<BuffInstance> expired)
        {
            int i = 0;
            while (i < _active.Count)
            {
                BuffInstance inst = _active[i];
                if (inst.Row != null && inst.Row.TickMs > 0)
                {
                    while (nowMs >= inst.NextTickMs && inst.NextTickMs <= inst.ExpireMs)
                    {
                        if (dueTicks != null)
                        {
                            dueTicks.Add(inst);
                        }

                        inst.NextTickMs += inst.Row.TickMs;
                    }
                }

                if (nowMs >= inst.ExpireMs)
                {
                    _active.RemoveAt(i);
                    if (expired != null)
                    {
                        expired.Add(inst);
                    }
                }
                else
                {
                    i++;
                }
            }
        }

        private int FindIndex(string buffId)
        {
            if (string.IsNullOrEmpty(buffId))
            {
                return -1;
            }

            for (int i = 0; i < _active.Count; i++)
            {
                BuffRow row = _active[i].Row;
                if (row != null && string.Equals(row.Id, buffId, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
