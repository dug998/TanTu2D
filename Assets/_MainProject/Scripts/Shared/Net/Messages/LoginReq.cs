using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>LOGIN C→S. Lớp 1: account_token = "tên đăng nhập" + <see cref="Separator"/> + "mật khẩu" (TU_QUYET 13/12).</summary>
    public sealed class LoginReq : IMessage
    {
        public const char Separator = ':';

        public string AccountToken;

        public static LoginReq FromCredentials(string user, string password) =>
            new LoginReq { AccountToken = user + Separator + password };

        public void Write(IByteWriter writer)
        {
            writer.WriteString(AccountToken);
        }

        public void Read(IByteReader reader)
        {
            AccountToken = reader.ReadString();
        }
    }
}
