using System;
using System.Security.Cryptography;

namespace Game.Server.Auth
{
    /// <summary>
    /// Băm mật khẩu PBKDF2-SHA256 (có sẵn trong .NET, không cần thư viện ngoài). Chuỗi lưu: pbkdf2$vòng$muối$băm (base64).
    /// player_schema.sql gợi ý argon2id/bcrypt; đổi sau được vì chuỗi có tiền tố thuật toán (TU_QUYET 13/12).
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "pbkdf2";
        private const int Iterations = 100_000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltBytes);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashBytes);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string stored)
        {
            string[] parts = stored?.Split('$');
            if (parts == null || parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out int iterations))
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
