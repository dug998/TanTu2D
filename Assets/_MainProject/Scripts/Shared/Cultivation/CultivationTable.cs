using System.Collections.Generic;

namespace Game.Shared.Cultivation
{
    /// <summary>
    /// Bảng tra cảnh giới từ level_exp.csv, realm.csv (cột kiep), pha_chuong.csv. Cấp 0 (Phàm nhân) không có dòng
    /// ở level_exp: nạp vào dòng cấp 0 với tầng 0, tu vi cần 0.
    /// </summary>
    public sealed class CultivationTable
    {
        /// <summary>Tầng mở bình cảnh Trung kỳ / Hậu kỳ (file 02 §2: tầng 3→4, 6→7).</summary>
        public const int TangTrungKy = 4;
        public const int TangHauKy = 7;

        private readonly Dictionary<int, LevelRow> _levels = new Dictionary<int, LevelRow>();
        private readonly HashSet<string> _kiepRealms = new HashSet<string>();
        private readonly Dictionary<string, PhaChuongRow> _phaChuong = new Dictionary<string, PhaChuongRow>();

        public int MaxLevel { get; private set; }

        public void AddLevel(LevelRow row)
        {
            _levels[row.Level] = row;
            if (row.Level > MaxLevel)
            {
                MaxLevel = row.Level;
            }
        }

        /// <summary>Cảnh giới phải độ Thiên Kiếp mới vào được (realm.kiep có giá trị).</summary>
        public void AddKiepRealm(string realmId) => _kiepRealms.Add(realmId);

        public void AddPhaChuong(PhaChuongRow row) => _phaChuong[row.RealmId] = row;

        public bool TryGetLevel(int level, out LevelRow row) => _levels.TryGetValue(level, out row);

        /// <summary>Tu vi cần để đầy thanh ở cấp này (= tu_vi_can của cấp kế). -1 khi đã ở cấp cao nhất.</summary>
        public long NeedToNext(int level) => _levels.TryGetValue(level + 1, out LevelRow next) ? next.TuViCan : -1;

        /// <summary>Kho tích trữ tối đa = 100% thanh của tầng kế tiếp (tầng sẽ vào sau điểm chặn).</summary>
        public long StoreCap(int level)
        {
            long next = NeedToNext(level + 1);
            return next >= 0 ? next : 0;
        }

        /// <summary>Điểm chặn khi đầy thanh ở cấp này.</summary>
        public CultivationBlock BlockAt(int level)
        {
            if (!_levels.TryGetValue(level + 1, out LevelRow next))
            {
                return CultivationBlock.None;
            }

            if ((next.Tang == TangTrungKy || next.Tang == TangHauKy) && _phaChuong.ContainsKey(next.RealmId))
            {
                return CultivationBlock.PhaChuong;
            }

            bool newRealm = !_levels.TryGetValue(level, out LevelRow current) || current.RealmId != next.RealmId;
            return newRealm && _kiepRealms.Contains(next.RealmId) ? CultivationBlock.DoKiep : CultivationBlock.None;
        }

        /// <summary>Dòng phá chướng và tỉ lệ gốc cho bình cảnh đang chặn ở cấp này.</summary>
        public bool TryGetPhaChuong(int level, out PhaChuongRow row, out int baseBp)
        {
            row = null;
            baseBp = 0;
            if (BlockAt(level) != CultivationBlock.PhaChuong)
            {
                return false;
            }

            LevelRow next = _levels[level + 1];
            row = _phaChuong[next.RealmId];
            baseBp = next.Tang == TangTrungKy ? row.TiLe34Bp : row.TiLe67Bp;
            return true;
        }
    }
}
