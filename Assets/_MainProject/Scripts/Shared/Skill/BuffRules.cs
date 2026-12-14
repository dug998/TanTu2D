using System;

namespace Game.Shared.Skill
{
    /// <summary>Quy tắc phân loại và xử lý buff lên boss (file 03 §2.4).</summary>
    public static class BuffRules
    {
        /// <summary>Kiểm tra buff có thuộc nhóm khống chế (KHONG_CHE) hay không.</summary>
        public static bool IsControl(BuffRow row)
        {
            return row != null && string.Equals(row.Nhom, "KHONG_CHE", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Quy đổi buff khi gắn lên boss theo cột len_boss:
        /// MIEN thì bỏ qua (skip = true); DOI_THANH_CHAM_50 thì trả về <paramref name="chamRow"/> (người gọi dùng ValueBp 5000, giữ nguyên thời gian);
        /// còn lại giữ nguyên <paramref name="row"/>.
        /// </summary>
        public static BuffRow ResolveForBoss(BuffRow row, BuffRow chamRow, out bool skip)
        {
            if (row == null)
            {
                skip = true;
                return null;
            }

            if (string.Equals(row.LenBoss, "MIEN", StringComparison.OrdinalIgnoreCase))
            {
                skip = true;
                return null;
            }

            if (string.Equals(row.LenBoss, "DOI_THANH_CHAM_50", StringComparison.OrdinalIgnoreCase))
            {
                skip = chamRow == null;
                return chamRow;
            }

            skip = false;
            return row;
        }
    }
}
