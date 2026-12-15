using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

namespace Game.Server.Data
{
    public sealed class QuestData
    {
        public Dictionary<string, QuestDef> All { get; } = new();
        public Dictionary<string, string[]> Dialogue { get; } = new();
        public Dictionary<string, string> Spirit { get; } = new();
        public Dictionary<int, long> Hourly { get; } = new();
        public Dictionary<string, string> Mounts { get; } = new();

        internal async Task LoadAsync(MySqlConnection connection)
        {
            await Read(connection, """
                SELECT q.quest_id,chuoi,thu_tu,level_yc,quest_truoc,npc_nhan,npc_tra,tu_dong_nhan_tiep,_ten,
                       COALESCE(l.lop,0)
                FROM quest q LEFT JOIN lop_noi_dung l ON l.doi_tuong_id=q.quest_id AND l.loai='QUEST'
                ORDER BY q.quest_id
                """, r => All.Add(r.GetString(0), new QuestDef(r.GetString(0), Text(r, 1), Number(r, 2), Number(r, 3),
                    Text(r, 4), Text(r, 5), Text(r, 6), Number(r, 7) == 1, Text(r, 8), Number(r, 9) == 1)));

            await Read(connection, """
                SELECT quest_id,stt,loai,doi_tuong,so_luong,map_id,x,y,ti_le_roi_bp,_mo_ta
                FROM quest_objective ORDER BY quest_id,stt
                """, r => All[r.GetString(0)].Steps.Add(new QuestObjectiveDef(Number(r, 1), Text(r, 2), Text(r, 3),
                    Number(r, 4), Text(r, 5), r.IsDBNull(6) ? null : Number(r, 6), r.IsDBNull(7) ? null : Number(r, 7),
                    Number(r, 8), Text(r, 9))));
            await Read(connection, "SELECT quest_id,loai,ma,so_luong,tham_so FROM quest_reward ORDER BY _row",
                r => All[r.GetString(0)].Rewards.Add(new QuestRewardDef(Text(r, 1), Text(r, 2),
                    r.IsDBNull(3) ? 0 : r.GetInt64(3), Text(r, 4))));
            await Read(connection, "SELECT npc_id,cau_1,cau_2,cau_3 FROM npc_dialogue",
                r => Dialogue[r.GetString(0)] = Array.FindAll(new[] { Text(r, 1), Text(r, 2), Text(r, 3) }, s => s.Length > 0));
            await Read(connection, "SELECT moc,_loi FROM tan_hon_loi WHERE tan_hon_id='TH_NGOCBOI'",
                r => Spirit[Text(r, 0)] = Text(r, 1));
            await Read(connection, "SELECT level,tu_vi_moi_gio_qd FROM level_exp",
                r => Hourly[Number(r, 0)] = r.GetInt64(1));
            await Read(connection, "SELECT mount_id,loai FROM toa_ky_v11",
                r => Mounts[Text(r, 0)] = Text(r, 1));
        }

        private static string Text(MySqlDataReader row, int index) => row.IsDBNull(index) ? "" : row.GetString(index);
        private static int Number(MySqlDataReader row, int index) => row.IsDBNull(index) ? 0 : Convert.ToInt32(row[index]);

        private static async Task Read(MySqlConnection connection, string sql, Action<MySqlDataReader> consume)
        {
            await using var command = new MySqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                consume(reader);
            }
        }
    }
}
