using System;
using System.Collections.Generic;

namespace Game.Shared.Item
{
    /// <summary>Bảng tra cứu tĩnh cho hệ trang bị và cường hóa, được server hoặc test nạp sẵn từ CSV.</summary>
    public class EquipTables
    {
        private const int DefaultFeeCoefX10 = 10;

        private readonly Dictionary<int, Dictionary<string, List<EquipBaseRow>>> _mainByTierAndSlot =
            new Dictionary<int, Dictionary<string, List<EquipBaseRow>>>();

        private readonly Dictionary<string, List<SubStatRow>> _subStatsBySlot =
            new Dictionary<string, List<SubStatRow>>(StringComparer.Ordinal);

        private readonly List<QualityWeightRow> _qualityWeights = new List<QualityWeightRow>();
        private readonly Dictionary<int, EnhanceRow> _enhances = new Dictionary<int, EnhanceRow>();
        private readonly Dictionary<int, int> _enhanceTierCoef = new Dictionary<int, int>();
        private readonly string _soDongTheoPham;
        private readonly int _maxBac;

        public EquipTables(
            IList<EquipBaseRow> equipBase,
            IList<SubStatRow> subStats,
            IList<QualityWeightRow> qualityWeights,
            IList<EnhanceRow> enhances,
            IList<EnhanceTierRow> enhanceTiers,
            string soDongTheoPham)
        {
            _soDongTheoPham = soDongTheoPham ?? string.Empty;

            if (equipBase != null)
            {
                bool hasAny = false;
                int maxBac = 0;
                for (int i = 0; i < equipBase.Count; i++)
                {
                    EquipBaseRow row = equipBase[i];
                    if (row == null || string.IsNullOrEmpty(row.O))
                    {
                        continue;
                    }

                    if (!hasAny || row.Bac > maxBac)
                    {
                        maxBac = row.Bac;
                        hasAny = true;
                    }

                    if (!_mainByTierAndSlot.TryGetValue(row.Bac, out Dictionary<string, List<EquipBaseRow>> bySlot))
                    {
                        bySlot = new Dictionary<string, List<EquipBaseRow>>(StringComparer.Ordinal);
                        _mainByTierAndSlot[row.Bac] = bySlot;
                    }

                    if (!bySlot.TryGetValue(row.O, out List<EquipBaseRow> rows))
                    {
                        rows = new List<EquipBaseRow>();
                        bySlot[row.O] = rows;
                    }

                    rows.Add(row);
                }

                _maxBac = maxBac;
            }

            if (subStats != null)
            {
                for (int i = 0; i < subStats.Count; i++)
                {
                    SubStatRow row = subStats[i];
                    if (row == null || row.ORa == null)
                    {
                        continue;
                    }

                    for (int j = 0; j < row.ORa.Length; j++)
                    {
                        string slot = row.ORa[j];
                        if (string.IsNullOrEmpty(slot))
                        {
                            continue;
                        }

                        if (!_subStatsBySlot.TryGetValue(slot, out List<SubStatRow> list))
                        {
                            list = new List<SubStatRow>();
                            _subStatsBySlot[slot] = list;
                        }

                        if (!ContainsReference(list, row))
                        {
                            list.Add(row);
                        }
                    }
                }
            }

            if (qualityWeights != null)
            {
                for (int i = 0; i < qualityWeights.Count; i++)
                {
                    if (qualityWeights[i] != null)
                    {
                        _qualityWeights.Add(qualityWeights[i]);
                    }
                }
            }

            if (enhances != null)
            {
                for (int i = 0; i < enhances.Count; i++)
                {
                    EnhanceRow row = enhances[i];
                    if (row != null)
                    {
                        _enhances[row.Muc] = row;
                    }
                }
            }

            if (enhanceTiers != null)
            {
                for (int i = 0; i < enhanceTiers.Count; i++)
                {
                    EnhanceTierRow row = enhanceTiers[i];
                    if (row != null)
                    {
                        _enhanceTierCoef[row.Bac] = row.HeSoPhiX10;
                    }
                }
            }
        }

        /// <summary>Bậc trang bị lớn nhất có trong bảng equip_base.</summary>
        public int MaxBac => _maxBac;

        /// <summary>Bảng trọng số độ tinh đã nạp.</summary>
        public IReadOnlyList<QualityWeightRow> QualityWeights => _qualityWeights;

        /// <summary>Chuỗi cấu hình số dòng phụ theo phẩm (khóa so_dong_theo_pham).</summary>
        public string SoDongTheoPham => _soDongTheoPham;

        /// <summary>Tra thông tin mức cường hóa <paramref name="muc"/>.</summary>
        public bool TryGetEnhance(int muc, out EnhanceRow row)
        {
            return _enhances.TryGetValue(muc, out row);
        }

        /// <summary>Trả hệ số phí cường hóa (×10) theo bậc; mặc định 10 nếu bảng không có bậc này.</summary>
        public int FeeCoefX10(int bac)
        {
            return _enhanceTierCoef.TryGetValue(bac, out int coef) ? coef : DefaultFeeCoefX10;
        }

        /// <summary>Danh sách các dòng phụ có thể xuất hiện ở ô <paramref name="o"/> theo thứ tự CSV.</summary>
        public IReadOnlyList<SubStatRow> SubStatsFor(string o)
        {
            if (string.IsNullOrEmpty(o))
            {
                return Array.Empty<SubStatRow>();
            }

            return _subStatsBySlot.TryGetValue(o, out List<SubStatRow> list)
                ? (IReadOnlyList<SubStatRow>)list
                : Array.Empty<SubStatRow>();
        }

        /// <summary>
        /// Ghi các dòng chỉ số chính gốc khớp <paramref name="bac"/> và ô <paramref name="o"/> vào <paramref name="output"/>,
        /// giữ đúng thứ tự CSV (người gọi tự Clear danh sách nếu tái sử dụng).
        /// </summary>
        public void MainBase(int bac, string o, List<KeyValuePair<string, long>> output)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            if (string.IsNullOrEmpty(o))
            {
                return;
            }

            if (!_mainByTierAndSlot.TryGetValue(bac, out Dictionary<string, List<EquipBaseRow>> bySlot)
                || !bySlot.TryGetValue(o, out List<EquipBaseRow> rows))
            {
                return;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                EquipBaseRow row = rows[i];
                output.Add(new KeyValuePair<string, long>(row.ChiSo, row.GiaTriPhamTrang));
            }
        }

        private static bool ContainsReference(List<SubStatRow> list, SubStatRow target)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (ReferenceEquals(list[i], target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
