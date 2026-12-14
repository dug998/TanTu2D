using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Shared.Kiep;
using MySqlConnector;

namespace Game.Server.Data
{
    /// <summary>Dữ liệu Thiên Kiếp (file 02 §3): dòng thien_kiep theo cảnh giới đích, bể thẻ, effect của thẻ.</summary>
    public sealed class KiepData
    {
        private readonly Dictionary<string, KiepRow> _rows = new Dictionary<string, KiepRow>();
        private readonly List<KiepCardRow> _cards = new List<KiepCardRow>();
        private readonly Dictionary<string, KiepEffectRow> _effects = new Dictionary<string, KiepEffectRow>();

        public IReadOnlyList<KiepCardRow> Cards => _cards;
        public IReadOnlyDictionary<string, KiepEffectRow> Effects => _effects;

        public void AddRow(KiepRow row) => _rows[row.DenRealm] = row;

        public void AddCard(KiepCardRow card) => _cards.Add(card);

        public void AddEffect(KiepEffectRow effect) => _effects[effect.Id] = effect;

        public bool TryGetRow(string denRealm, out KiepRow row) => _rows.TryGetValue(denRealm, out row);

        public async Task LoadAsync(MySqlConnection connection)
        {
            const string rowSql = "SELECT den_realm, dan_do_kiep, k_R_bp, g_R_bp, so_dot, giay_chon_the, tam_ma FROM thien_kiep";
            await using (var cmd = new MySqlCommand(rowSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddRow(new KiepRow
                    {
                        DenRealm = ReadString(reader, 0),
                        DanId = ReadString(reader, 1),
                        KBp = ReadInt(reader, 2),
                        GBp = ReadInt(reader, 3),
                        SoDot = ReadInt(reader, 4),
                        GiayChonThe = ReadInt(reader, 5),
                        TamMa = ReadInt(reader, 6) != 0
                    });
                }
            }

            const string cardSql = "SELECT the_id, loai, hiem, trong_so, gioi_han_loai, gioi_han_so, can_ho_phap, cam_o_dot, effects, icon, _ten " +
                                   "FROM thien_kiep_the ORDER BY the_id";
            await using (var cmd = new MySqlCommand(cardSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddCard(new KiepCardRow
                    {
                        Id = ReadString(reader, 0),
                        Kind = KiepCardKinds.Parse(ReadString(reader, 1)),
                        Hiem = ReadInt(reader, 2) != 0,
                        TrongSo = ReadInt(reader, 3),
                        Limit = KiepCardKinds.ParseLimit(ReadString(reader, 4)),
                        LimitCount = ReadInt(reader, 5),
                        CanHoPhap = ReadInt(reader, 6) != 0,
                        CamODot = ParseInt(ReadString(reader, 7)),
                        Effects = ReadString(reader, 8).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                        Icon = ReadString(reader, 9),
                        Ten = ReadString(reader, 10)
                    });
                }
            }

            const string effectSql = "SELECT effect_id, loai, muc_tieu, gia_tri_lv1, ti_le_bp, so_lan, chi_so, dieu_kien, dieu_kien_tham_so, " +
                                     "so_dot, tre_dot, _mo_ta FROM effect WHERE effect_id LIKE 'EF\\_TK\\_%'";
            await using (var cmd = new MySqlCommand(effectSql, connection))
            await using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AddEffect(new KiepEffectRow
                    {
                        Id = ReadString(reader, 0),
                        Loai = ReadString(reader, 1),
                        MucTieu = ReadString(reader, 2),
                        GiaTri = ReadInt(reader, 3),
                        TiLeBp = ReadInt(reader, 4),
                        SoLan = ReadInt(reader, 5),
                        ChiSo = ReadString(reader, 6),
                        DieuKien = ReadString(reader, 7),
                        DieuKienThamSo = ParseInt(ReadString(reader, 8)),
                        SoDot = ReadInt(reader, 9),
                        TreDot = ReadInt(reader, 10),
                        MoTa = ReadString(reader, 11)
                    });
                }
            }
        }

        private static string ReadString(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? "" : Convert.ToString(reader.GetValue(ordinal));

        private static int ReadInt(MySqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));

        private static int ParseInt(string text) => int.TryParse(text, out int value) ? value : 0;
    }
}
