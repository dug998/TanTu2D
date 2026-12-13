using System;
using System.Collections.Generic;
using System.Text;

namespace Game.Shared.Text
{
    /// <summary>
    /// Bảng chữ hiển thị theo text ID (GDD 21 §6). Thiếu ID thì trả <c>[ID]</c> để thấy ngay trên màn hình, không ném lỗi.
    /// </summary>
    public sealed class TextTable
    {
        private readonly Dictionary<string, string> _texts;

        public TextTable(IEnumerable<KeyValuePair<string, string>> entries)
        {
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            _texts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> entry in entries)
            {
                if (string.IsNullOrEmpty(entry.Key)) throw new ArgumentException("Text ID rỗng.", nameof(entries));
                if (_texts.ContainsKey(entry.Key)) throw new ArgumentException($"Text ID trùng: {entry.Key}.", nameof(entries));
                _texts.Add(entry.Key, entry.Value ?? string.Empty);
            }
        }

        public int Count => _texts.Count;

        public bool Contains(string id) => id != null && _texts.ContainsKey(id);

        public string Get(string id)
        {
            if (id != null && _texts.TryGetValue(id, out string text)) return text;
            return $"[{id}]";
        }

        /// <summary>Lấy câu rồi thay mọi <c>{tên}</c> bằng giá trị tương ứng; biến không có trong <paramref name="args"/> giữ nguyên.</summary>
        public string Format(string id, params TextArg[] args)
        {
            string template = Get(id);
            if (args == null || args.Length == 0 || template.IndexOf('{') < 0) return template;

            var result = new StringBuilder(template.Length + 16);
            int i = 0;
            while (i < template.Length)
            {
                int open = template.IndexOf('{', i);
                int close = open < 0 ? -1 : template.IndexOf('}', open + 1);
                if (close < 0)
                {
                    result.Append(template, i, template.Length - i);
                    break;
                }

                result.Append(template, i, open - i);
                string name = template.Substring(open + 1, close - open - 1);
                string value = FindArg(args, name);
                result.Append(value ?? template.Substring(open, close - open + 1));
                i = close + 1;
            }

            return result.ToString();
        }

        private static string FindArg(TextArg[] args, string name)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i].Name, name, StringComparison.Ordinal)) return args[i].Value ?? string.Empty;
            }
            return null;
        }
    }
}
