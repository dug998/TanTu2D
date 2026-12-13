using System;

namespace Game.Server.Db
{
    /// <summary>Dòng bảng account.</summary>
    public sealed class AccountRecord
    {
        public long AccountId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public DateTime? LockedUntil { get; set; }
    }
}
