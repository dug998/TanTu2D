using System;
using System.IO;

namespace Game.Server.Logging
{
    /// <summary>Log server ra console và file theo ngày (file 21 §8: khi test ghi thêm ra file). An toàn đa luồng.</summary>
    public static class ServerLog
    {
        private static readonly object Gate = new object();
        private static string _dir = "logs";

        public static void Init(string dir)
        {
            _dir = dir;
            Directory.CreateDirectory(_dir);
        }

        public static void Info(string tag, string message) => Write("INFO", tag, message);

        public static void Warn(string tag, string message) => Write("WARN", tag, message);

        public static void Error(string tag, string message) => Write("LOI ", tag, message);

        public static void Error(string tag, string message, Exception ex) => Write("LOI ", tag, $"{message} | {ex}");

        private static void Write(string level, string tag, string message)
        {
            DateTime now = DateTime.UtcNow;
            string line = $"{now:HH:mm:ss.fff} {level} [{tag}] {message}";
            lock (Gate)
            {
                Console.WriteLine(line);
                try
                {
                    File.AppendAllText(Path.Combine(_dir, $"server_{now:yyyyMMdd}.log"), line + Environment.NewLine);
                }
                catch (IOException)
                {
                    // Không ghi được file log thì vẫn còn console; không làm sập server.
                }
            }
        }
    }
}
