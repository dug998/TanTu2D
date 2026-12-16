using Game.Server.Db;
using Game.Server.World;
using Game.Shared.Item;
using MySqlConnector;
using System.Reflection;
using System.Text.Json.Nodes;
using Xunit;
using Xunit.Abstractions;

namespace Game.IntegrationTests;

public class PlayerStoreTests(ITestOutputHelper log)
{
    [Fact]
    public void RejectBeforeConnect()
    {
        var t = new Endpoint { Nonce = new string('a', 32), Port = 51401, Pid = 123, User = "fake", Secret = "fake" };
        int calls = 0;
        void Reject(Action<MySqlConnectionStringBuilder> change, int pid = 123)
        {
            var options = t.Options();
            change(options);
            Assert.Throws<InvalidOperationException>(() => { t.Guard(options, pid, _ => ++calls); });
        }
        foreach (string host in new[] { "localhost", "::1", "192.0.2.1", "127.0.0.1,localhost" })
            Reject(o => o.Server = host);
        Reject(o => o.Port = 3306);
        Reject(o => o.Port++);
        Reject(o => o.Database = "other");
        Reject(o => o.Database = "tantu_test_" + new string('b',32));
        Reject(o => o.ConnectionProtocol = MySqlConnectionProtocol.Pipe);
        Reject(o => o.ConnectionProtocol = MySqlConnectionProtocol.SharedMemory);
        Reject(o => o.SslMode = MySqlSslMode.Preferred);
        Reject(o => o.AllowLoadLocalInfile = true);
        Reject(o => o.Pooling = true);
        Reject(o => o.ConnectionString = "Server=localhost");
        Reject(_ => {}, 456);
        Assert.Equal(0, calls);
        Assert.Equal(1, t.Guard(t.Options(), t.Pid, _ => ++calls));
    }

    [Fact]
    public async Task TwoIndependentCycles()
    {
        await using var host = new FixtureHost();
        for (int cycle = 1; cycle <= 2; cycle++)
        {
            log.WriteLine($"Begin {cycle}");
            var t = await host.Next();
            try { await RoundTrip(host, t); }
            catch (MySqlException e) { throw new InvalidOperationException($"MySQL error {e.Number}"); }
            await host.Complete(cycle == 2);
            log.WriteLine($"Clean {cycle}");
        }
    }

    private async Task RoundTrip(FixtureHost host, Endpoint t)
    {
        async Task<T> Call<T>(Func<PlayerStore, Task<T>> operation)
        {
            await host.Verify(t);
            var store = t.Guard(t.Options(), t.Pid, s => new PlayerStore(s));
            await host.Verify(t);
            return await operation(store);
        }
        await host.Verify(t);
        await using var db = t.Guard(t.Options(), t.Pid, s => new MySqlConnection(s));
        await host.Verify(t);
        await db.OpenAsync();
        async Task<string> Scalar(string sql)
        {
            await host.Verify(t);
            await using var cmd = new MySqlCommand(sql, db);
            return Convert.ToString(await cmd.ExecuteScalarAsync());
        }
        async Task Check(string sql, string expected)
        {
            Assert.Equal(expected, await Scalar(sql));
            log.WriteLine("PASS " + sql);
        }
        await Check("SELECT DATABASE()= '"+t.Database+"' AND CURRENT_USER()='"+t.User+"@127.0.0.1' AND @@server_uuid='"+
            t.Uuid+"' AND @@port="+t.Port+" AND @@foreign_key_checks AND @@require_secure_transport AND NOT @@local_infile", "1");
        await using (var tls = new MySqlCommand("SHOW SESSION STATUS LIKE 'Ssl_cipher'", db))
        await using (var rows = await tls.ExecuteReaderAsync())
        {
            Assert.True(await rows.ReadAsync());
            Assert.False(string.IsNullOrEmpty(rows.GetString(1)));
            log.WriteLine("PASS TLS " + rows.GetString(1));
        }
        Assert.Equal(t.Data, Path.TrimEndingDirectorySeparator(await Scalar("SELECT @@datadir")), ignoreCase:true);
        await Check("SELECT COUNT(*) FROM item WHERE item_id='EQ_TEST'", "0");

        string login = "a" + t.Nonce[..16], name = "N" + t.Nonce[..10];
        var account = await Call(s => s.CreateAccountAsync(login,"synthetic-test-only"));
        Assert.True(account.AccountId > 0);
        var found = await Call(s => s.FindAccountAsync(login));
        Assert.Equal((account.AccountId, login, "synthetic-test-only"), (found.AccountId, found.UserName, found.PasswordHash));
        var player = new PlayerRecord { AccountId=account.AccountId, Name=name, Gender="F", HairColor=4,
            Level=3, MapId="TEST_MAP_A", X=11, Y=12, Hp=90, Mp=80 };
        var created = await Call(s => s.CreatePlayerAsync(player,"TEST_REALM",3));
        long id = created.Player.PlayerId;
        Assert.True(id > 0);
        async Task<PlayerRecord> Load(bool saved)
        {
            var list = await Call(s => s.ListPlayersAsync(account.AccountId));
            var loaded = await Call(s => s.LoadPlayerAsync(id));
            foreach (var p in new[] { Assert.Single(list), loaded })
            {
                Assert.Equal((id,account.AccountId,name,"F",4),(p.PlayerId,p.AccountId,p.Name,p.Gender,p.HairColor));
                Assert.Equal(saved ? ("TEST_SECT",7,"TEST_MAP_B",43,51,110L,75L) : (null,3,"TEST_MAP_A",11,12,90L,80L),
                    (p.SectId,p.Level,p.MapId,p.X,p.Y,p.Hp,p.Mp));
                var c = p.Cultivation;
                Assert.Equal(saved ? (999L,321L,77,2,42) : (0L,0L,0,0,30),
                    (p.TuVi,c.TichTru,c.PhaChuongTichLuyBp,c.KiepThatBai,p.BagCapacity));
            }
            await Check($"SELECT realm_id FROM player WHERE player_id={id}", "TEST_REALM");
            log.WriteLine($"PASS player list and load, saved={saved}");
            return loaded;
        }
        var initial = await Load(false);
        Assert.Equal(0, initial.LastLoginUnixMs);
        Assert.Empty(initial.Items);
        Assert.Empty(initial.Skills);
        var book = new PlayerQuests { Riding="TEST_MOUNT" };
        book.Entries.Add("TEST_QUEST",new QuestProgress(3,9,QuestProgress.Complete));
        book.Unlocks.Add("TEST_FEATURE");
        book.Mounts.Add(book.Riding);
        // Internal dirty bit has no public setter. Keep production assembly visibility unchanged.
        typeof(PlayerQuests).GetProperty("Dirty", BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(book,true);
        var items = new[] {
            new ItemInstance { Uid=101, ItemId="TEST_ITEM", Qty=9, Slot=2, EqSlot="", Loc=ItemLocation.Tui },
            new ItemInstance { Uid=202, ItemId="EQ_TEST", Qty=1, Slot=1, EqSlot="VK", Loc=ItemLocation.Mac,
                Bac=2, Pham=3, Enhance=4, EnhanceAccumBp=50, Quality=97, Locked=true, Subs={new SubStat("TEST",45,2)} }
        };
        var save = new PlayerSave(id,"TEST_MAP_B",43,51,7,"TEST_REALM",999,321,77,2,"TEST_SECT",
            new Dictionary<string,int>{{"TEST_SKILL",5}}, Hp:110, Mp:75, SaveItems:true, BagCapacity:42,
            Lt:12345,LtKhoa:678,Items:items,ShopBought:new Dictionary<string,(long,int)>{{"TEST_SHOP|TEST_ITEM",(17,3)}},Quests:book);
        long start = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await Call(async s => { await s.SavePlayersAsync(new[] {save}); return true; });
        long end = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var result = await Load(true);
        Assert.InRange(result.LastLoginUnixMs,start,end);
        Assert.Equal(new KeyValuePair<string,int>("TEST_SKILL",5),Assert.Single(result.Skills));
        Assert.Equal((12345L,678L),(result.Lt,result.LtKhoa));
        Assert.Equal(new KeyValuePair<string,(long,int)>("TEST_SHOP|TEST_ITEM",(17,3)),Assert.Single(result.ShopBought));
        Assert.Equal(2,result.Items.Count);
        foreach (var a in items)
        {
            var b = Assert.Single(result.Items,x => x.Uid==a.Uid);
            Assert.Equal((a.ItemId,a.Qty,a.Loc,a.Slot,a.EqSlot,a.Bac,a.Pham),(b.ItemId,b.Qty,b.Loc,b.Slot,b.EqSlot,b.Bac,b.Pham));
            Assert.Equal((a.Enhance,a.EnhanceAccumBp,a.Quality,a.Locked),(b.Enhance,b.EnhanceAccumBp,b.Quality,b.Locked));
            Assert.Equal(a.Subs.ToArray(),b.Subs.ToArray());
        }
        Assert.Equal(Assert.Single(book.Entries),Assert.Single(result.Quests.Entries));
        Assert.Equal("TEST_FEATURE",Assert.Single(result.Quests.Unlocks));
        Assert.Equal("TEST_MOUNT",Assert.Single(result.Quests.Mounts));
        Assert.Equal("TEST_MOUNT",result.Quests.Riding);
        log.WriteLine("PASS skills, currencies, shop, items, quest, unlock, mount and UTC");
        await Check($"SELECT COUNT(*) FROM player WHERE player_id={id} AND account_id={account.AccountId} AND online_cuoi IS NOT NULL","1");
        foreach (string table in new[]{"account","player","player_skill","player_item","player_currency","player_shop_limit","player_quest","player_unlock","player_mount"})
            await Check($"SELECT COUNT(*) FROM {table}",table is "player_item" or "player_currency" ? "2" : "1");
        await Check("SELECT COUNT(*) FROM player_item WHERE item_uid=101 AND do_tinh IS NULL AND dong_phu IS NULL AND eq_o IS NULL AND vi_tri='TUI'","1");
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""[{"id":"TEST","v":45,"e":2}]"""),
            JsonNode.Parse(await Scalar("SELECT dong_phu FROM player_item WHERE item_uid=202"))));
        await Check("SELECT COUNT(*) FROM player_quest WHERE trang_thai='XONG' AND tien_do=JSON_OBJECT('buoc',3,'dem',9)","1");
        foreach (var (sql, fk) in new[] {
            ($"UPDATE player SET map_id='NO_MAP' WHERE player_id={id}", "player_ibfk_4"),
            ("INSERT INTO player_item(item_uid,player_id,item_id,o) VALUES (303,-1,'TEST_ITEM',3)", "player_item_ibfk_1") })
        {
            await host.Verify(t);
            await using var tx = await db.BeginTransactionAsync();
            await using var cmd = new MySqlCommand(sql,db,tx);
            try
            {
                var error = await Assert.ThrowsAsync<MySqlException>(() => cmd.ExecuteNonQueryAsync());
                Assert.Equal(1452,error.Number);
                Assert.True(error.Message.Contains(fk,StringComparison.Ordinal));
            }
            finally { await tx.RollbackAsync(); }
            log.WriteLine("PASS FK 1452 and rollback " + fk);
        }
        await Check("SELECT COUNT(*) FROM player_item WHERE item_uid=303","0");
        await Check($"SELECT map_id FROM player WHERE player_id={id}","TEST_MAP_B");
    }
}
