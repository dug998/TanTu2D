using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Game.Server.Logging;
using Game.Shared.Skill;
using MySqlConnector;

namespace Game.Server.Data
{
    public sealed partial class StaticData
    {
        public Dictionary<string, MobSkillDef> MobSkills { get; } = new();
        public Dictionary<string, BossDef> Bosses { get; } = new();
        public int BossFirstSpawnSec { get; set; }

        private static string[] SplitIds(string text) => text.Split(';', StringSplitOptions.RemoveEmptyEntries);

        private async Task LoadBossesAsync(MySqlConnection connection)
        {
            const string skills = """
                SELECT mskill_id,hinh_dang,tam_x100,rong_x100,ban_kinh_x100,goc_do,so_diem,canh_bao_ms,cd_ms,effects,vfx
                FROM mob_skill
                """;
            await using (var cmd = new MySqlCommand(skills, connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    string id = r.GetString(0);
                    SkillShape shape;
                    try
                    {
                        shape = SkillShapes.Parse(r.GetString(1));
                    }
                    catch (FormatException)
                    {
                        ServerLog.Warn("BOSS", $"{id} bỏ qua hình dạng {r.GetString(1)}");
                        continue;
                    }
                    float length = ReadIntOrZero(r, 2) / 100f;
                    float radius = ReadIntOrZero(r, 4) / 100f;
                    MobSkills[id] = new MobSkillDef(id, shape, length, ReadIntOrZero(r, 3) / 100f,
                        shape == SkillShape.Non && radius == 0 ? length : radius,
                        ReadIntOrZero(r, 5), Math.Max(1, ReadIntOrZero(r, 6)), ReadIntOrZero(r, 7),
                        ReadIntOrZero(r, 8), SplitIds(ReadStringOrEmpty(r, 9)), ReadStringOrEmpty(r, 10));
                }
            }

            const string bosses = """
                SELECT b.boss_id,b.level,b.he,b.hp_bp,b.cong_bp,b.thu_bp,b.cuong_no_sau_ms,b.cuong_no_bp_moi_phut,
                       b.reset_khong_ai_ms,b.ai_profile,b._ten,c.ma,c.tham_so,d.map_id,d.x,d.y,d.act_id
                FROM boss b JOIN boss_co_che c USING(boss_id) JOIN boss_dat d USING(boss_id)
                WHERE c.ma IN ('DANH_DAN','QUA_DEU','DANH_DU') AND d.stt=1
                """;
            await using (var cmd = new MySqlCommand(bosses, connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    string id = r.GetString(0);
                    int level = r.GetInt32(1);
                    MobDef basis = _mobs.Values.Where(m => m.Level <= level && m.Rank == "THUONG")
                        .OrderByDescending(m => m.Level).ThenBy(m => m.Id, StringComparer.Ordinal).FirstOrDefault();
                    if (basis == null || !TryGetAiProfile(r.GetString(9), out _))
                    {
                        ServerLog.Warn("BOSS", $"{id} thiếu quái gốc hoặc AI");
                        continue;
                    }
                    var spot = new BossSpotDef(r.GetString(13), r.GetInt32(14), r.GetInt32(15), r.GetString(16));
                    var args = new Dictionary<string, int>();
                    foreach (string pair in SplitIds(r.GetString(12)))
                    {
                        string[] parts = pair.Split('=');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int value))
                        {
                            args[parts[0]] = value;
                        }
                    }
                    var template = new MobDef(id, spot.MapId, level, r.GetString(2), r.GetString(9),
                        basis.Hp * r.GetInt64(3) / 10000, (int)(basis.Cong * r.GetInt64(4) / 10000),
                        (int)(basis.Thu * r.GetInt64(5) / 10000), 0, 10000, r.GetString(10), rank: "BOSS");
                    Bosses[id] = new BossDef(template, spot, new BossMechanicDef(r.GetString(11), args),
                        ReadIntOrZero(r, 6), ReadIntOrZero(r, 7), r.GetInt32(8));
                }
            }

            const string phases = "SELECT boss_id,pha,hp_tu_bp,ky_nang,effects_vao_pha FROM boss_phase ORDER BY boss_id,hp_tu_bp DESC";
            await using (var cmd = new MySqlCommand(phases, connection))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    if (!Bosses.TryGetValue(r.GetString(0), out var boss))
                    {
                        continue;
                    }
                    var phase = new BossPhaseDef(r.GetByte(1), r.GetInt32(2), SplitIds(ReadStringOrEmpty(r, 3)),
                        SplitIds(ReadStringOrEmpty(r, 4)));
                    boss.Phases.Add(phase);
                    foreach (string id in phase.Skills)
                    {
                        if (MobSkills.TryGetValue(id, out var skill) && skill.WarnMs < 1000)
                        {
                            ServerLog.Warn("BOSS", $"{id} cảnh báo dưới 1 giây");
                        }
                    }
                }
            }
            ServerLog.Info("BOSS", $"Nạp {Bosses.Count} boss và {MobSkills.Count} chiêu quái");
        }
    }
}
