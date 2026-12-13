using System.Collections.Concurrent;

namespace Game.Server.Net
{
    /// <summary>Mỗi tài khoản chỉ một phiên đăng nhập. Phiên mới vào thì phiên cũ bị đá (error_code DA_DANG_NHAP: "Đá phiên cũ").</summary>
    public sealed class SessionRegistry
    {
        private readonly ConcurrentDictionary<long, ClientSession> _byAccount = new ConcurrentDictionary<long, ClientSession>();

        public int Count => _byAccount.Count;

        /// <summary>Ghi phiên cho tài khoản, trả phiên cũ (nếu có) để bên gọi đá ra.</summary>
        public ClientSession Register(long accountId, ClientSession session)
        {
            ClientSession previous = null;
            _byAccount.AddOrUpdate(accountId, session, (_, old) =>
            {
                previous = old;
                return session;
            });
            return previous == session ? null : previous;
        }

        public void Unregister(long accountId, ClientSession session)
        {
            _byAccount.TryRemove(new System.Collections.Generic.KeyValuePair<long, ClientSession>(accountId, session));
        }
    }
}
