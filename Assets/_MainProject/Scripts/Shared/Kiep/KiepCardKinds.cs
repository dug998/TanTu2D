using System;

namespace Game.Shared.Kiep
{
    /// <summary>Chuyển đổi chuỗi CSV sang enum loại thẻ và giới hạn chọn thẻ Thiên Kiếp.</summary>
    public static class KiepCardKinds
    {
        public static KiepCardKind Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Loại thẻ Thiên Kiếp không được để trống.", nameof(value));
            }

            switch (value.Trim().ToUpperInvariant())
            {
                case "AN_TOAN":
                    return KiepCardKind.AnToan;
                case "CHIEN_LUOC":
                    return KiepCardKind.ChienLuoc;
                case "MAO_HIEM":
                    return KiepCardKind.MaoHiem;
                default:
                    throw new ArgumentException($"Loại thẻ Thiên Kiếp không hợp lệ: '{value}'.", nameof(value));
            }
        }

        public static KiepLimit ParseLimit(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return KiepLimit.None;
            }

            switch (value.Trim().ToUpperInvariant())
            {
                case "NONE":
                    return KiepLimit.None;
                case "MOI_KIEP":
                    return KiepLimit.MoiKiep;
                case "MOI_LUOT":
                    return KiepLimit.MoiLuot;
                case "MOI_CANH_GIOI":
                    return KiepLimit.MoiCanhGioi;
                default:
                    throw new ArgumentException($"Giới hạn thẻ Thiên Kiếp không hợp lệ: '{value}'.", nameof(value));
            }
        }
    }
}
