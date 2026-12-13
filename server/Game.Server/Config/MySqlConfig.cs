namespace Game.Server.Config
{
    /// <summary>Kết nối MySQL. Mật khẩu thật để ở server/appsettings.Local.json (không lên git).</summary>
    public sealed class MySqlConfig
    {
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 3306;
        public string User { get; set; } = "root";
        public string Password { get; set; } = "";
        public string Database { get; set; } = "tantu";

        public string ToConnectionString() =>
            $"Server={Host};Port={Port};User ID={User};Password={Password};Database={Database};CharSet=utf8mb4;Pooling=true;";
    }
}
