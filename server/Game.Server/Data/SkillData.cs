using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Skill;
using MySqlConnector;

namespace Game.Server.Data
{
    /// <summary>Dữ liệu kỹ năng, hiệu ứng, buff và danh sách kỹ năng lớp 1 đọc từ MySQL.</summary>
    public sealed class SkillData
    {
        private readonly Dictionary<string, SkillRow> _skills = new Dictionary<string, SkillRow>();
        private readonly Dictionary<string, List<SkillRow>> _skillsBySect = new Dictionary<string, List<SkillRow>>();
        private readonly Dictionary<string, SkillEffectRow> _effects = new Dictionary<string, SkillEffectRow>();
        private readonly Dictionary<string, BuffRow> _buffs = new Dictionary<string, BuffRow>();
        private readonly HashSet<string> _layer1Skills = new HashSet<string>();
        private readonly HashSet<string> _layer1Sects = new HashSet<string>();

        public int SkillCount => _skills.Count;
        public int EffectCount => _effects.Count;
        public int BuffCount => _buffs.Count;

        public void AddSkill(SkillRow skill)
        {
            if (skill == null || string.IsNullOrEmpty(skill.Id))
            {
                return;
            }

            bool existed = _skills.ContainsKey(skill.Id);
            _skills[skill.Id] = skill;
            string sectId = skill.SectId ?? "";
            if (!_skillsBySect.TryGetValue(sectId, out List<SkillRow> list))
            {
                list = new List<SkillRow>();
                _skillsBySect[sectId] = list;
            }

            if (existed)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id == skill.Id)
                    {
                        list[i] = skill;
                        break;
                    }
                }
            }
            else
            {
                list.Add(skill);
            }

            if (_layer1Skills.Contains(skill.Id) && sectId.Length > 0)
            {
                _layer1Sects.Add(sectId);
            }
        }

        public void AddEffect(SkillEffectRow effect)
        {
            if (effect != null && !string.IsNullOrEmpty(effect.Id))
            {
                _effects[effect.Id] = effect;
            }
        }

        public void AddBuff(BuffRow buff)
        {
            if (buff != null && !string.IsNullOrEmpty(buff.Id))
            {
                _buffs[buff.Id] = buff;
            }
        }

        public void AddLayer1Skill(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
            {
                return;
            }

            _layer1Skills.Add(skillId);
            if (_skills.TryGetValue(skillId, out SkillRow skill) && !string.IsNullOrEmpty(skill.SectId))
            {
                _layer1Sects.Add(skill.SectId);
            }
        }

        public bool TryGetSkill(string id, out SkillRow skill) => _skills.TryGetValue(id ?? "", out skill);

        public bool TryGetEffect(string id, out SkillEffectRow effect) => _effects.TryGetValue(id ?? "", out effect);

        public bool TryGetBuff(string id, out BuffRow buff) => _buffs.TryGetValue(id ?? "", out buff);

        /// <summary>Danh sách kỹ năng của một tông phái theo thứ tự CSV; trả mảng rỗng nếu không có.</summary>
        public IReadOnlyList<SkillRow> SkillsOfSect(string sectId)
        {
            if (_skillsBySect.TryGetValue(sectId ?? "", out List<SkillRow> list))
            {
                return list;
            }

            return Array.Empty<SkillRow>();
        }

        public bool IsLayer1(string skillId) => !string.IsNullOrEmpty(skillId) && _layer1Skills.Contains(skillId);

        public bool IsLayer1Sect(string sectId) => !string.IsNullOrEmpty(sectId) && _layer1Sects.Contains(sectId);

        public async Task LoadAsync(MySqlConnection connection)
        {
            const string skillSql =
                "SELECT skill_id, sect_id, o, loai, mo_level, chan_truyen, hinh_dang, chon, " +
                "tam_x100, rong_x100, ban_kinh_x100, goc_do, so_vung, xuyen, huong_luot, " +
                "linh_luc_bp, cd_ms, van_chieu_ms, frame_trung, effects, effects_bi_dong, " +
                "vfx, sfx_cast, sfx_hit, icon, _ten " +
                "FROM skill ORDER BY skill_id";
            await using (var cmd = new MySqlCommand(skillSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddSkill(new SkillRow
                    {
                        Id = ReadString(reader, 0),
                        SectId = ReadString(reader, 1),
                        Slot = ReadString(reader, 2),
                        Active = string.Equals(ReadString(reader, 3), "CHU_DONG", StringComparison.OrdinalIgnoreCase),
                        MoLevel = ReadInt(reader, 4),
                        ChanTruyen = ReadString(reader, 5),
                        Shape = SkillShapes.Parse(ReadString(reader, 6)),
                        Chon = ReadString(reader, 7),
                        TamX100 = ReadInt(reader, 8),
                        RongX100 = ReadInt(reader, 9),
                        BanKinhX100 = ReadInt(reader, 10),
                        GocDo = ReadInt(reader, 11),
                        SoVung = ReadInt(reader, 12),
                        Xuyen = ReadInt(reader, 13) != 0,
                        HuongLuot = ReadString(reader, 14),
                        LinhLucBp = ReadInt(reader, 15),
                        CdMs = ReadInt(reader, 16),
                        VanChieuMs = ReadInt(reader, 17),
                        FrameTrung = ReadInt(reader, 18),
                        Effects = SplitList(ReadString(reader, 19)),
                        EffectsBiDong = SplitList(ReadString(reader, 20)),
                        Vfx = ReadString(reader, 21),
                        SfxCast = ReadString(reader, 22),
                        SfxHit = ReadString(reader, 23),
                        Icon = ReadString(reader, 24),
                        Ten = ReadString(reader, 25)
                    });
                }
            }

            const string effectSql =
                "SELECT effect_id, loai, muc_tieu, gia_tri_lv1, gia_tri_lv10, thoi_gian_lv1_ms, thoi_gian_lv10_ms, " +
                "ti_le_bp, so_lan, chu_ky_ms, ban_kinh_x100, khoang_cach_x100, chi_so, buff_id, kieu_st, " +
                "bo_qua_thu_bp, zone_hinh, con, dieu_kien, dieu_kien_tham_so, _mo_ta " +
                "FROM effect";
            await using (var cmd = new MySqlCommand(effectSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddEffect(new SkillEffectRow
                    {
                        Id = ReadString(reader, 0),
                        Loai = ReadString(reader, 1),
                        MucTieu = ReadString(reader, 2),
                        GiaTriLv1 = ReadInt(reader, 3),
                        GiaTriLv10 = ReadInt(reader, 4),
                        ThoiGianLv1Ms = ReadInt(reader, 5),
                        ThoiGianLv10Ms = ReadInt(reader, 6),
                        TiLeBp = ReadInt(reader, 7),
                        SoLan = ReadInt(reader, 8),
                        ChuKyMs = ReadInt(reader, 9),
                        BanKinhX100 = ReadInt(reader, 10),
                        KhoangCachX100 = ReadInt(reader, 11),
                        ChiSo = ReadString(reader, 12),
                        BuffId = ReadString(reader, 13),
                        KieuSt = ReadString(reader, 14),
                        BoQuaThuBp = ReadInt(reader, 15),
                        ZoneHinh = ReadString(reader, 16),
                        Con = ReadString(reader, 17),
                        DieuKien = ReadString(reader, 18),
                        DieuKienThamSo = ReadString(reader, 19),
                        MoTa = ReadString(reader, 20)
                    });
                }
            }

            const string buffSql =
                "SELECT buff_id, nhom, tot_xau, tang_toi_da, luat_gan_lai, giai_tru_duoc, " +
                "chan_di_chuyen, chan_danh_thuong, chan_than_thong, ngat_van_chieu, len_boss, " +
                "chi_so, gioi_han_tong_bp, tick_ms, tick_loai, kieu_st, icon, vfx, _ten " +
                "FROM buff";
            await using (var cmd = new MySqlCommand(buffSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddBuff(new BuffRow
                    {
                        Id = ReadString(reader, 0),
                        Nhom = ReadString(reader, 1),
                        Tot = string.Equals(ReadString(reader, 2), "TOT", StringComparison.OrdinalIgnoreCase),
                        TangToiDa = ReadInt(reader, 3),
                        LuatGanLai = ReadString(reader, 4),
                        GiaiTruDuoc = ReadInt(reader, 5) != 0,
                        ChanDiChuyen = ReadInt(reader, 6) != 0,
                        ChanDanhThuong = ReadInt(reader, 7) != 0,
                        ChanThanThong = ReadInt(reader, 8) != 0,
                        NgatVanChieu = ReadInt(reader, 9) != 0,
                        LenBoss = ReadString(reader, 10),
                        ChiSo = ReadString(reader, 11),
                        GioiHanTongBp = ReadInt(reader, 12),
                        TickMs = ReadInt(reader, 13),
                        TickLoai = ReadString(reader, 14),
                        KieuSt = ReadString(reader, 15),
                        Icon = ReadString(reader, 16),
                        Vfx = ReadString(reader, 17),
                        Ten = ReadString(reader, 18)
                    });
                }
            }

            const string layer1Sql = "SELECT doi_tuong_id FROM lop_noi_dung WHERE loai = 'SKILL' AND lop = 1";
            await using (var cmd = new MySqlCommand(layer1Sql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddLayer1Skill(ReadString(reader, 0));
                }
            }
        }

        private static string ReadString(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? "" : Convert.ToString(reader.GetValue(ordinal)) ?? "";

        private static int ReadInt(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));

        private static string[] SplitList(string text)
            => string.IsNullOrEmpty(text)
                ? Array.Empty<string>()
                : text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
