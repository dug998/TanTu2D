using System.Threading.Tasks;
using Game.Server.World;
using MySqlConnector;

namespace Game.Server.Db
{
    public sealed partial class PlayerStore
    {
        private static async Task LoadQuests(MySqlConnection connection, long id, PlayerQuests book)
        {
            const string sql = """
                SELECT quest_id,trang_thai,tien_do->>'$.buoc',tien_do->>'$.dem' FROM player_quest WHERE player_id=@id;
                SELECT feature_id FROM player_unlock WHERE player_id=@id;
                SELECT mount_id,dang_cuoi FROM player_mount WHERE player_id=@id;
                """;
            await using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                byte state = r.GetString(1) switch
                {
                    "TRA" => QuestProgress.Paid,
                    "XONG" => QuestProgress.Complete,
                    _ => QuestProgress.Active
                };
                book.Entries[r.GetString(0)] = new QuestProgress(
                    r.IsDBNull(2) ? 1 : int.Parse(r.GetString(2)), r.IsDBNull(3) ? 0 : int.Parse(r.GetString(3)), state);
            }

            await r.NextResultAsync();
            while (await r.ReadAsync())
            {
                book.Unlocks.Add(r.GetString(0));
            }

            await r.NextResultAsync();
            while (await r.ReadAsync())
            {
                string mount = r.GetString(0);
                book.Mounts.Add(mount);
                if (r.GetBoolean(1))
                {
                    book.Riding = mount;
                }
            }
        }

        private static async Task SaveQuests(MySqlConnection connection, MySqlTransaction tx, PlayerSave save)
        {
            const string sql = """
                INSERT INTO player_quest(player_id,quest_id,trang_thai,tien_do,cap_nhat)
                VALUES (@p,@q,@state,JSON_OBJECT('buoc',@step,'dem',@count),UTC_TIMESTAMP(3))
                ON DUPLICATE KEY UPDATE trang_thai=@state,tien_do=JSON_OBJECT('buoc',@step,'dem',@count),cap_nhat=UTC_TIMESTAMP(3)
                """;
            await using var cmd = new MySqlCommand(sql, connection, tx);
            cmd.Parameters.AddWithValue("@p", save.PlayerId);
            var quest = cmd.Parameters.Add("@q", MySqlDbType.VarChar);
            var state = cmd.Parameters.Add("@state", MySqlDbType.VarChar);
            var step = cmd.Parameters.Add("@step", MySqlDbType.Int32);
            var count = cmd.Parameters.Add("@count", MySqlDbType.Int32);
            foreach (var (id, value) in save.Quests.Entries)
            {
                quest.Value = id;
                state.Value = value.State switch { QuestProgress.Paid => "TRA", QuestProgress.Complete => "XONG", _ => "NHAN" };
                step.Value = value.Step;
                count.Value = value.Count;
                await cmd.ExecuteNonQueryAsync();
            }

            cmd.CommandText = "INSERT INTO player_unlock(player_id,feature_id) VALUES(@p,@q) ON DUPLICATE KEY UPDATE feature_id=@q";
            foreach (string id in save.Quests.Unlocks)
            {
                quest.Value = id;
                await cmd.ExecuteNonQueryAsync();
            }

            cmd.CommandText = """
                INSERT INTO player_mount(player_id,mount_id,dang_cuoi) VALUES(@p,@q,@ride)
                ON DUPLICATE KEY UPDATE dang_cuoi=@ride
                """;
            var ride = cmd.Parameters.Add("@ride", MySqlDbType.Int32);
            foreach (string id in save.Quests.Mounts)
            {
                quest.Value = id;
                ride.Value = id == save.Quests.Riding ? 1 : 0;
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
