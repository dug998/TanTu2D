using System.Collections.Generic;

namespace Game.Server.Db
{
    /// <summary>Ảnh chụp vị trí, tu vi, tông phái và kỹ năng để lưu DB ngoài luồng game.</summary>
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
        bool ClearSkills = false);
}
