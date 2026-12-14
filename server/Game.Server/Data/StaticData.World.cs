using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Server.Logging;
using MySqlConnector;

namespace Game.Server.Data
{
    public sealed partial class StaticData
    {
        public MapLayoutStore Layouts { get; } = new MapLayoutStore();
        public Dictionary<string, MobRankDef> Ranks { get; } = new Dictionary<string, MobRankDef>();

        public MapDef SectHome(string sectId)
        {
            foreach (MapDef map in _maps.Values)
            {
                foreach (NpcDef npc in Items.NpcsOf(map.Id))
                {
                    if (npc.VaiTro == "CHUONGMON" && npc.SectId == sectId)
                    {
                        return map;
                    }
                }
            }

            return null;
        }

        private async Task LoadWorldAsync(MySqlConnection connection)
        {
            const string gates = "SELECT map_a,x_a,y_a,huong_a,map_b,x_b,y_b,huong_b,level_mo,hai_chieu FROM map_gate ORDER BY gate_id";
            int skipped = 0;
            await using (var cmd = new MySqlCommand(gates, connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    if (!TryGetMap(r.GetString(0), out MapDef a) || !TryGetMap(r.GetString(4), out MapDef b))
                    {
                        skipped++;
                        continue;
                    }

                    int ax = ReadIntOrZero(r, 1), ay = ReadIntOrZero(r, 2);
                    int bx = ReadIntOrZero(r, 5), by = ReadIntOrZero(r, 6);
                    int level = ReadIntOrZero(r, 8);
                    // Lớp 1 dùng chung điều kiện cho DI_BO, PHI_KIEM, CAU_TREO và AN.
                    a.Gates.Add(new GateDef(ax, ay, b, bx, by, ReadStringOrEmpty(r, 7), level));
                    if (ReadIntOrZero(r, 9) == 1)
                    {
                        b.Gates.Add(new GateDef(bx, by, a, ax, ay, ReadStringOrEmpty(r, 3), level));
                    }
                }
            }

            if (skipped > 0)
            {
                ServerLog.Warn("MAP", $"Bỏ qua {skipped} cổng thiếu map");
            }

            await using (var cmd = new MySqlCommand("SELECT map_id,thu_linh,thu_linh_tang FROM map_brief WHERE thu_linh IS NOT NULL", connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    if (TryGetMap(r.GetString(0), out MapDef map))
                    {
                        map.LeaderName = r.GetString(1);
                        map.LeaderTier = ReadIntOrZero(r, 2);
                    }
                }
            }

            var skills = new HashSet<string>();
            await using (var cmd = new MySqlCommand("SELECT mskill_id FROM mob_skill", connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    skills.Add(r.GetString(0));
                }
            }

            const string ranks = "SELECT `rank`,hp_bp,cong_bp,thu_bp,tu_vi_bp,kich_thuoc_bp,so_con_moi_map,hoi_sinh_ms,ky_nang_them,bao_ca_map,vien_mau FROM mob_rank";
            await using (var cmd = new MySqlCommand(ranks, connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    string id = r.GetString(0);
                    string[] extra = ReadStringOrEmpty(r, 8).Split(';', StringSplitOptions.RemoveEmptyEntries);
                    string[] valid = Array.FindAll(extra, skills.Contains);
                    if (extra.Length != valid.Length)
                    {
                        ServerLog.Warn("MAP", $"{id}: bỏ qua chiêu thiếu trong mob_skill");
                    }

                    Ranks[id] = new MobRankDef
                    {
                        Id = id, HpBp = ReadIntOrZero(r, 1), AtkBp = ReadIntOrZero(r, 2),
                        DefBp = ReadIntOrZero(r, 3), TuViBp = ReadIntOrZero(r, 4),
                        SizeBp = checked((ushort)ReadIntOrZero(r, 5)), Count = ReadIntOrZero(r, 6),
                        RespawnMs = ReadIntOrZero(r, 7), ExtraSkills = valid,
                        Announce = ReadIntOrZero(r, 9) == 1, BorderColor = ReadStringOrEmpty(r, 10)
                    };
                }
            }
        }
    }
}
