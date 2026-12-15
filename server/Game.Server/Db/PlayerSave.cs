using System.Collections.Generic;
using Game.Server.World;
using Game.Shared.Item;

namespace Game.Server.Db
{
    /// <summary>Ảnh chụp vị trí, HP/MP, tu vi, tông phái, kỹ năng, túi đồ và tiền tệ để lưu DB ngoài luồng game.</summary>
    public readonly record struct PlayerSave(
        long PlayerId,
        string MapId,
        int X,
        int Y,
        int Level,
        string RealmId,
        long TuVi,
        long TichTru,
        int PhaChuongTichLuyBp,
        int KiepThatBai,
        string SectId = null,
        IReadOnlyDictionary<string, int> Skills = null,
        bool ClearSkills = false,
        long Hp = 0,
        long Mp = 0,
        bool SaveItems = false,
        int BagCapacity = PlayerRecord.DefaultBagCapacity,
        long Lt = 0,
        long LtKhoa = 0,
        IReadOnlyList<ItemInstance> Items = null,
        IReadOnlyDictionary<string, (long ky, int daMua)> ShopBought = null,
        PlayerQuests Quests = null);
}
