using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Game.Shared.Text;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Data
{
    /// <summary>
    /// Dữ liệu client cần để hiển thị, đọc từ Resources/Data/*.csv (chép từ docs/gdd/data bằng tools/chep_du_lieu_client.py).
    /// Client không quyết định kết quả nên chỉ cần phần hiển thị (file 21 §3.1).
    /// </summary>
    public static class ClientData
    {
        private static readonly Regex StudioNoteParen = new Regex(@"\s*\(v\d+.*\)", RegexOptions.Compiled);
        private static readonly Regex StudioNoteLine = new Regex(@"^\s*v\d+\b", RegexOptions.Compiled);
        private static readonly Regex BuffIdToken = new Regex(@"BUFF_[A-Z_]+", RegexOptions.Compiled);

        private const string Tag = "Data";
        private const string Folder = "Data/";
        private const float TilesDivisor = 100f;

        private struct SkillEntry
        {
            public string SectId;
            public string Slot;
            public string Loai;
            public int MoLevel;
            public string Chon;
            public float TamTiles;
            public int MpBp;
            public int CdMs;
            public string VfxId;
            public string Name;
            public string Description;
        }

        private struct SectEntry
        {
            public string Name;
            public string Element;
            public string KieuDanh;
            public string Weapon;
        }

        private static TextTable _texts;
        private static TextTable _errors;
        private static Dictionary<string, Vector2Int> _mapSizes;
        private static Dictionary<string, string> _mapNames;
        private static TextTable _realmNames;
        private static Dictionary<string, string> _effectDescriptions;
        private static Dictionary<string, string> _kiepCardNames;
        private static Dictionary<string, string> _kiepCardKinds;
        private static HashSet<string> _kiepCardRares;
        private static Dictionary<string, string> _kiepCardTexts;
        private static Dictionary<string, SkillEntry> _skills;
        private static Dictionary<string, List<string>> _skillsBySect;
        private static Dictionary<string, SectEntry> _sects;
        private static Dictionary<string, string> _buffNames;
        private static Dictionary<string, VfxSpecRow> _vfxRows;

        /// <summary>Chữ theo text ID (text.csv).</summary>
        public static string Text(string textId)
        {
            EnsureLoaded();
            return _texts.Get(textId);
        }

        /// <summary>Tra text.csv (có thay biến nếu có); không có khóa trong text.csv thì trả nguyên textId.</summary>
        public static string TextOrRaw(string textId, Dictionary<string, string> args = null)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(textId))
            {
                return "";
            }

            if (!_texts.Contains(textId))
            {
                return textId;
            }

            if (args == null || args.Count == 0)
            {
                return _texts.Get(textId);
            }

            var textArgs = new TextArg[args.Count];
            int idx = 0;
            foreach (KeyValuePair<string, string> pair in args)
            {
                textArgs[idx++] = new TextArg(pair.Key, pair.Value);
            }

            return _texts.Format(textId, textArgs);
        }

        /// <summary>Câu hiển thị cho mã lỗi (error_code.csv cột vi); mã chưa có câu thì trả chính mã.</summary>
        public static string Error(string code)
        {
            EnsureLoaded();
            return _errors.Contains(code) ? _errors.Get(code) : code;
        }

        public static Vector2Int MapSize(string mapId)
        {
            EnsureLoaded();
            return _mapSizes.TryGetValue(mapId ?? "", out Vector2Int size) ? size : new Vector2Int(40, 30);
        }

        /// <summary>Tên cảnh giới (realm.csv cột ten); thiếu thì trả mã.</summary>
        public static string RealmName(string realmId)
        {
            EnsureLoaded();
            return _realmNames.Contains(realmId) ? _realmNames.Get(realmId) : realmId;
        }

        public static string MapName(string mapId)
        {
            EnsureLoaded();
            return _mapNames.TryGetValue(mapId ?? "", out string name) ? name : mapId;
        }

        /// <summary>Tên thẻ Thiên Kiếp (thien_kiep_the.csv cột _ten); thiếu thì trả mã thẻ.</summary>
        public static string KiepCardName(string cardId)
        {
            EnsureLoaded();
            return _kiepCardNames.TryGetValue(cardId ?? "", out string name) ? name : cardId;
        }

        /// <summary>Nhãn loại thẻ Thiên Kiếp (An toàn / Chiến lược / Mạo hiểm); thiếu thì trả rỗng.</summary>
        public static string KiepCardKind(string cardId)
        {
            EnsureLoaded();
            return _kiepCardKinds.TryGetValue(cardId ?? "", out string kind) ? kind : "";
        }

        /// <summary>Thẻ Thiên Kiếp có phải thẻ hiếm (cột hiem == 1) hay không.</summary>
        public static bool KiepCardRare(string cardId)
        {
            EnsureLoaded();
            return !string.IsNullOrEmpty(cardId) && _kiepCardRares.Contains(cardId);
        }

        /// <summary>Mô tả thẻ Thiên Kiếp (nối _mo_ta các effect bằng ". "); thiếu thì trả rỗng.</summary>
        public static string KiepCardText(string cardId)
        {
            EnsureLoaded();
            return _kiepCardTexts.TryGetValue(cardId ?? "", out string text) ? text : "";
        }

        /// <summary>Tên kỹ năng (skill.csv cột _ten); thiếu thì trả mã.</summary>
        public static string SkillName(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.Name : (id ?? "");
        }

        /// <summary>Ô kỹ năng (skill.csv cột o: A01..A04, P01…); thiếu thì trả rỗng.</summary>
        public static string SkillSlotOf(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.Slot : "";
        }

        /// <summary>Loại kỹ năng (CHU_DONG / BI_DONG); thiếu thì trả rỗng.</summary>
        public static string SkillLoai(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.Loai : "";
        }

        /// <summary>Tông phái của kỹ năng (skill.csv cột sect_id); thiếu thì trả rỗng.</summary>
        public static string SkillSect(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.SectId : "";
        }

        /// <summary>Tầng mở kỹ năng (skill.csv cột mo_level); thiếu thì trả 1.</summary>
        public static int SkillMoLevel(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.MoLevel : 1;
        }

        /// <summary>Thời gian hồi chiêu tính bằng mili-giây (skill.csv cột cd_ms).</summary>
        public static int SkillCdMs(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.CdMs : 0;
        }

        /// <summary>Tiêu hao linh lực dạng phần vạn (skill.csv cột linh_luc_bp).</summary>
        public static int SkillMpBp(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.MpBp : 0;
        }

        /// <summary>Tầm chiêu tính theo ô (skill.csv cột tam_x100 / 100).</summary>
        public static float SkillTamTiles(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.TamTiles : 0f;
        }

        /// <summary>Kiểu chọn mục tiêu (ENEMY / POINT / SELF… từ skill.csv cột chon).</summary>
        public static string SkillChon(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.Chon : "";
        }

        /// <summary>Mã hiệu ứng VFX của kỹ năng (skill.csv cột vfx).</summary>
        public static string SkillVfx(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.VfxId : "";
        }

        /// <summary>Danh sách skill_id của một phái theo đúng thứ tự trong skill.csv.</summary>
        public static IReadOnlyList<string> SkillsOfSect(string sectId)
        {
            EnsureSkillsLoaded();
            return _skillsBySect.TryGetValue(sectId ?? "", out List<string> list) ? list : Array.Empty<string>();
        }

        /// <summary>Mô tả chiêu thức (nối _mo_ta các effect của chiêu bằng "; ").</summary>
        public static string SkillDescription(string id)
        {
            EnsureSkillsLoaded();
            return _skills.TryGetValue(id ?? "", out SkillEntry entry) ? entry.Description : "";
        }

        /// <summary>Tên tông phái (sect.csv cột ten); thiếu thì trả mã.</summary>
        public static string SectName(string id)
        {
            EnsureSectsLoaded();
            return _sects.TryGetValue(id ?? "", out SectEntry entry) ? entry.Name : (id ?? "");
        }

        /// <summary>Hệ ngũ hành của tông phái (sect.csv cột he: KIM, HOA, THUY…).</summary>
        public static string SectElement(string id)
        {
            EnsureSectsLoaded();
            return _sects.TryGetValue(id ?? "", out SectEntry entry) ? entry.Element : "";
        }

        /// <summary>Kiểu đánh của tông phái (sect.csv cột kieu_danh: CAN / XA).</summary>
        public static string SectKieuDanh(string id)
        {
            EnsureSectsLoaded();
            return _sects.TryGetValue(id ?? "", out SectEntry entry) ? entry.KieuDanh : "";
        }

        /// <summary>Vũ khí đặc trưng của tông phái (sect.csv cột vu_khi).</summary>
        public static string SectWeapon(string id)
        {
            EnsureSectsLoaded();
            return _sects.TryGetValue(id ?? "", out SectEntry entry) ? entry.Weapon : "";
        }

        /// <summary>Tên trạng thái buff/debuff (buff.csv cột _ten); thiếu thì trả mã.</summary>
        public static string BuffName(string id)
        {
            EnsureBuffsLoaded();
            return _buffNames.TryGetValue(id ?? "", out string name) ? name : (id ?? "");
        }

        /// <summary>Cấu hình VFX theo mã (vfx_spec.csv); không có thì trả null.</summary>
        public static VfxSpecRow VfxRow(string id)
        {
            EnsureVfxLoaded();
            return !string.IsNullOrEmpty(id) && _vfxRows.TryGetValue(id, out VfxSpecRow row) ? row : null;
        }

        private static void EnsureLoaded()
        {
            if (_texts != null)
            {
                return;
            }

            _texts = new TextTable(ReadPairs("text", "key", "vi"));
            _errors = new TextTable(ReadPairs("error_code", "code", "vi"));
            _realmNames = new TextTable(ReadPairs("realm", "realm_id", "ten"));
            LoadMaps();
            LoadKiepCards();
        }

        private static void EnsureEffectDescriptionsLoaded()
        {
            if (_effectDescriptions != null)
            {
                return;
            }

            _effectDescriptions = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> pair in ReadPairs("effect", "effect_id", "_mo_ta"))
            {
                _effectDescriptions[pair.Key] = pair.Value;
            }
        }

        private static void EnsureSkillsLoaded()
        {
            if (_skills != null)
            {
                return;
            }

            _skills = new Dictionary<string, SkillEntry>(StringComparer.Ordinal);
            _skillsBySect = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            EnsureEffectDescriptionsLoaded();

            List<List<string>> rows = ReadRows("skill");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("skill_id");
            int sectCol = header.IndexOf("sect_id");
            int slotCol = header.IndexOf("o");
            int loaiCol = header.IndexOf("loai");
            int moLevelCol = header.IndexOf("mo_level");
            int chonCol = header.IndexOf("chon");
            int tamCol = header.IndexOf("tam_x100");
            int mpCol = header.IndexOf("linh_luc_bp");
            int cdCol = header.IndexOf("cd_ms");
            int effectsCol = header.IndexOf("effects");
            int passiveEffectsCol = header.IndexOf("effects_bi_dong");
            int vfxCol = header.IndexOf("vfx");
            int nameCol = header.IndexOf("_ten");
            if (idCol < 0)
            {
                return;
            }

            var parts = new List<string>();
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string skillId = ReadCell(row, idCol);
                if (string.IsNullOrEmpty(skillId))
                {
                    continue;
                }

                string sectId = ReadCell(row, sectCol);
                string rawEffects = ReadCell(row, effectsCol);
                if (string.IsNullOrEmpty(rawEffects))
                {
                    rawEffects = ReadCell(row, passiveEffectsCol);
                }

                string desc = JoinEffectDescriptions(rawEffects, "; ", parts);
                string skillName = ReadCell(row, nameCol);
                if (string.IsNullOrEmpty(skillName))
                {
                    skillName = skillId;
                }

                int tamX100 = ParseIntOrDefault(ReadCell(row, tamCol), 0);
                var entry = new SkillEntry
                {
                    SectId = sectId,
                    Slot = ReadCell(row, slotCol),
                    Loai = ReadCell(row, loaiCol),
                    MoLevel = ParseIntOrDefault(ReadCell(row, moLevelCol), 1),
                    Chon = ReadCell(row, chonCol),
                    TamTiles = tamX100 / TilesDivisor,
                    MpBp = ParseIntOrDefault(ReadCell(row, mpCol), 0),
                    CdMs = ParseIntOrDefault(ReadCell(row, cdCol), 0),
                    VfxId = ReadCell(row, vfxCol),
                    Name = skillName,
                    Description = desc
                };

                _skills[skillId] = entry;
                if (!string.IsNullOrEmpty(sectId))
                {
                    if (!_skillsBySect.TryGetValue(sectId, out List<string> list))
                    {
                        list = new List<string>();
                        _skillsBySect[sectId] = list;
                    }

                    list.Add(skillId);
                }
            }
        }

        private static void EnsureSectsLoaded()
        {
            if (_sects != null)
            {
                return;
            }

            _sects = new Dictionary<string, SectEntry>(StringComparer.Ordinal);
            List<List<string>> rows = ReadRows("sect");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("sect_id");
            int nameCol = header.IndexOf("ten");
            int elementCol = header.IndexOf("he");
            int styleCol = header.IndexOf("kieu_danh");
            int weaponCol = header.IndexOf("vu_khi");
            if (idCol < 0)
            {
                return;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string sectId = ReadCell(row, idCol);
                if (string.IsNullOrEmpty(sectId))
                {
                    continue;
                }

                string sectName = ReadCell(row, nameCol);
                _sects[sectId] = new SectEntry
                {
                    Name = string.IsNullOrEmpty(sectName) ? sectId : sectName,
                    Element = ReadCell(row, elementCol),
                    KieuDanh = ReadCell(row, styleCol),
                    Weapon = ReadCell(row, weaponCol)
                };
            }
        }

        private static void EnsureBuffsLoaded()
        {
            if (_buffNames != null)
            {
                return;
            }

            _buffNames = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> pair in ReadPairs("buff", "buff_id", "_ten"))
            {
                _buffNames[pair.Key] = string.IsNullOrEmpty(pair.Value) ? pair.Key : pair.Value;
            }
        }

        private static void EnsureVfxLoaded()
        {
            if (_vfxRows != null)
            {
                return;
            }

            _vfxRows = new Dictionary<string, VfxSpecRow>(StringComparer.Ordinal);
            List<List<string>> rows = ReadRows("vfx_spec");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("vfx_id");
            int shapeCol = header.IndexOf("hinh");
            int sizeCol = header.IndexOf("kich_thuoc_o");
            int mainColorCol = header.IndexOf("mau_chinh");
            int subColorCol = header.IndexOf("mau_phu");
            int hitStopCol = header.IndexOf("hit_stop_ms");
            int shakeCol = header.IndexOf("rung_man_px");
            if (idCol < 0)
            {
                return;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string vfxId = ReadCell(row, idCol);
                if (string.IsNullOrEmpty(vfxId))
                {
                    continue;
                }

                _vfxRows[vfxId] = new VfxSpecRow
                {
                    Id = vfxId,
                    Hinh = ReadCell(row, shapeCol),
                    KichThuoc = ReadCell(row, sizeCol),
                    MauChinh = ParseColorOrDefault(ReadCell(row, mainColorCol), Color.white),
                    MauPhu = ParseColorOrDefault(ReadCell(row, subColorCol), Color.white),
                    HitStopMs = ParseIntOrDefault(ReadCell(row, hitStopCol), 0),
                    RungManPx = ParseIntOrDefault(ReadCell(row, shakeCol), 0)
                };
            }
        }

        private static void LoadMaps()
        {
            _mapSizes = new Dictionary<string, Vector2Int>();
            _mapNames = new Dictionary<string, string>();
            List<List<string>> rows = ReadRows("map");
            if (rows.Count == 0)
            {
                return;
            }

            int id = rows[0].IndexOf("map_id");
            int width = rows[0].IndexOf("rong");
            int height = rows[0].IndexOf("cao");
            int name = rows[0].IndexOf("_ten");
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (int.TryParse(row[width], out int w) && int.TryParse(row[height], out int h))
                {
                    _mapSizes[row[id]] = new Vector2Int(w, h);
                }

                _mapNames[row[id]] = name >= 0 ? row[name] : row[id];
            }
        }

        private static void LoadKiepCards()
        {
            _kiepCardNames = new Dictionary<string, string>();
            _kiepCardKinds = new Dictionary<string, string>();
            _kiepCardRares = new HashSet<string>();
            _kiepCardTexts = new Dictionary<string, string>();

            EnsureEffectDescriptionsLoaded();

            List<List<string>> rows = ReadRows("thien_kiep_the");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("the_id");
            int kindCol = header.IndexOf("loai");
            int rareCol = header.IndexOf("hiem");
            int effectsCol = header.IndexOf("effects");
            int nameCol = header.IndexOf("_ten");
            if (idCol < 0)
            {
                return;
            }

            var parts = new List<string>();
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (idCol >= row.Count || string.IsNullOrEmpty(row[idCol]))
                {
                    continue;
                }

                string cardId = row[idCol];
                string cardName = nameCol >= 0 && nameCol < row.Count && !string.IsNullOrEmpty(row[nameCol]) ? row[nameCol] : cardId;
                _kiepCardNames[cardId] = cardName;

                string rawKind = kindCol >= 0 && kindCol < row.Count ? row[kindCol] : "";
                _kiepCardKinds[cardId] = FormatKiepCardKind(rawKind);

                if (rareCol >= 0 && rareCol < row.Count && row[rareCol] == "1")
                {
                    _kiepCardRares.Add(cardId);
                }

                string rawEffects = effectsCol >= 0 && effectsCol < row.Count ? row[effectsCol] : "";
                _kiepCardTexts[cardId] = JoinEffectDescriptions(rawEffects, ". ", parts);
            }
        }

        /// <summary>
        /// Bỏ ghi chú nội bộ của studio trong cột _mo_ta (effect.csv): đoạn "(v9 …)" và tiền tố "v9 combo …:";
        /// đổi mã buff (BUFF_*) thành tên buff.
        /// </summary>
        private static string CleanStudioNotes(string desc)
        {
            if (string.IsNullOrEmpty(desc))
            {
                return "";
            }

            string text = desc;
            if (StudioNoteLine.IsMatch(text))
            {
                int colon = text.IndexOf(": ", StringComparison.Ordinal);
                if (colon < 0)
                {
                    return "";
                }

                text = text.Substring(colon + 2);
            }

            text = StudioNoteParen.Replace(text, "");
            text = BuffIdToken.Replace(text, ReplaceBuffId);
            return text.Trim();
        }

        private static string ReplaceBuffId(Match match) => BuffName(match.Value);

        private static string JoinEffectDescriptions(string rawEffects, string separator, List<string> buffer)
        {
            buffer.Clear();
            if (!string.IsNullOrEmpty(rawEffects))
            {
                string[] effectIds = rawEffects.Split(';');
                for (int j = 0; j < effectIds.Length; j++)
                {
                    string effectId = effectIds[j].Trim();
                    if (effectId.Length > 0 && _effectDescriptions.TryGetValue(effectId, out string desc))
                    {
                        string clean = CleanStudioNotes(desc);
                        if (clean.Length > 0)
                        {
                            buffer.Add(clean);
                        }
                    }
                }
            }

            return buffer.Count > 0 ? string.Join(separator, buffer) : "";
        }

        private static string ReadCell(List<string> row, int col)
        {
            return col >= 0 && col < row.Count ? row[col] : "";
        }

        private static int ParseIntOrDefault(string raw, int fallback)
        {
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : fallback;
        }

        private static Color ParseColorOrDefault(string raw, Color fallback)
        {
            return !string.IsNullOrEmpty(raw) && ColorUtility.TryParseHtmlString(raw.Trim(), out Color parsed) ? parsed : fallback;
        }

        private static string FormatKiepCardKind(string rawKind)
        {
            switch (rawKind)
            {
                case "AN_TOAN":
                    return "An toàn";
                case "CHIEN_LUOC":
                    return "Chiến lược";
                case "MAO_HIEM":
                    return "Mạo hiểm";
                default:
                    return "";
            }
        }

        private static IEnumerable<KeyValuePair<string, string>> ReadPairs(string file, string keyColumn, string valueColumn)
        {
            var pairs = new Dictionary<string, string>();
            List<List<string>> rows = ReadRows(file);
            if (rows.Count == 0)
            {
                return pairs;
            }

            int key = rows[0].IndexOf(keyColumn);
            int value = rows[0].IndexOf(valueColumn);
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (key < row.Count && !string.IsNullOrEmpty(row[key]))
                {
                    pairs[row[key]] = value < row.Count ? row[value] : "";
                }
            }

            return pairs;
        }

        private static List<List<string>> ReadRows(string file)
        {
            var asset = Resources.Load<TextAsset>(Folder + file);
            if (asset == null)
            {
                GULogger.Error(Tag, $"thiếu Resources/{Folder}{file}.csv – chạy tools/chep_du_lieu_client.py");
                return new List<List<string>>();
            }

            return CsvReader.Parse(asset.text);
        }
    }
}
