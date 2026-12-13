using System;
using System.Collections.Generic;
using System.Text;

namespace Game.Shared.Text
{
    /// <summary>Đọc CSV kiểu Excel (RFC 4180): dấu phẩy, ô trong ngoặc kép, "" là ngoặc kép, xuống dòng trong ô. Dùng chung cho mọi công cụ nhập CSV của GDD.</summary>
    public static class CsvReader
    {
        /// <summary>Tách toàn bộ nội dung thành các dòng, mỗi dòng là danh sách ô. Bỏ BOM đầu file và dòng trống hoàn toàn.</summary>
        public static List<List<string>> Parse(string content)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            var rows = new List<List<string>>();
            var row = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false;
            int start = content.Length > 0 && content[0] == '﻿' ? 1 : 0;

            for (int i = start; i < content.Length; i++)
            {
                char c = content[i];
                if (quoted)
                {
                    if (c != '"')
                    {
                        cell.Append(c);
                    }
                    else if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                    }
                    continue;
                }

                switch (c)
                {
                    case '"':
                        quoted = true;
                        break;
                    case ',':
                        row.Add(cell.ToString());
                        cell.Clear();
                        break;
                    case '\r':
                        break;
                    case '\n':
                        EndRow(rows, row, cell);
                        row = new List<string>();
                        break;
                    default:
                        cell.Append(c);
                        break;
                }
            }

            if (quoted) throw new FormatException("CSV có ô mở ngoặc kép mà không đóng.");
            EndRow(rows, row, cell);
            return rows;
        }

        private static void EndRow(List<List<string>> rows, List<string> row, StringBuilder cell)
        {
            row.Add(cell.ToString());
            cell.Clear();
            if (row.Count == 1 && row[0].Length == 0) return;
            rows.Add(row);
        }
    }
}
