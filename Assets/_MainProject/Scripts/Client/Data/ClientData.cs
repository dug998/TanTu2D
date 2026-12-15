using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Game.Shared.Item;
using Game.Shared.Net.Messages;
using Game.Shared.Text;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Data
{
    /// <summary>
    /// Dữ liệu client cần để hiển thị, đọc từ Resources/Data/*.csv (chép từ docs/gdd/data bằng tools/chep_du_lieu_client.py).
    /// Client không quyết định kết quả nên chỉ cần phần hiển thị (file 21 §3.1).
    /// </summary>
    public static partial class ClientData
    {
        private static readonly Regex StudioNoteParen = new Regex(@"\s*\(v\d+.*\)", RegexOptions.Compiled);
        private static readonly Regex StudioNoteLine = new Regex(@"^\s*v\d+\b", RegexOptions.Compiled);
        private static readonly Regex BuffIdToken = new Regex(@"BUFF_[A-Z_]+", RegexOptions.Compiled);

        private const string Tag = "Data";
        private const string Folder = "Data/";
        private const float TilesDivisor = 100f;

        private static readonly Dictionary<string, string> FallbackErrors = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "TUI_DAY", "Hành trang đã đầy" },
            { "THIEU_TIEN", "Không đủ linh thạch" },
            { "THIEU_DA", "Thiếu đá cường hóa" },
            { "CHUA_DUOC_NHAT", "Vật phẩm của người khác" },
            { "XA_NPC", "Đến gần NPC hơn" },
            { "HET_GIOI_HAN", "Đã hết lượt mua hôm nay" },
            { "GIA_DOI", "Giá đã thay đổi" },
            { "THIEU_DAN", "Thiếu đan dược" },
            { "CANH_GIOI_THAP", "Cảnh giới chưa đủ" },
            { "KHONG_BAN_DUOC", "Không bán được" },
            { "DA_TOI_DA", "Đã tối đa" },
            { "XA_VAT_PHAM", "Vật phẩm ở quá xa" },
            { "KHONG_CO_VAT_PHAM", "Không tìm thấy vật phẩm" },
            { "KHONG_DUNG_DUOC", "Không thể dùng lúc này" },
            { "SAI_PHAI", "Không đúng tông phái" },
            { "HOI_CHIEU", "Đang hồi chiêu" }
        };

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
        private static Dictionary<string, ClientItemRow> _items;
        private static Dictionary<string, SubStatRow> _subStats;
        private static EquipTables _equipTables;
        private static Dictionary<string, List<ClientNpcRow>> _npcsByMap;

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

        /// <summary>Câu hiển thị cho mã lỗi (error_code.csv cột vi, kèm dự phòng cho mã mới); thiếu thì trả chính mã.</summary>
        public static string Error(string code)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(code))
            {
                return "";
            }

            if (_errors.Contains(code))
            {
                return _errors.Get(code);
            }

            return FallbackErrors.TryGetValue(code, out string fallback) ? fallback : code;
        }

        /// <summary>Câu hiển thị cho mã lỗi (bí danh gọi <see cref="Error"/>).</summary>
        public static string ErrorText(string code) => Error(code);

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

        /// <summary>Bảng tra cứu trang bị và cường hóa dựng từ các CSV client.</summary>
        public static EquipTables EquipTables
        {
            get
            {
                EnsureEquipLoaded();
                return _equipTables;
            }
        }

        /// <summary>Tra vật phẩm từ item.csv hoặc nguyên liệu từ material.csv.</summary>
        public static bool TryGetItem(string id, out ClientItemRow row)
        {
            EnsureItemsLoaded();
            if (string.IsNullOrEmpty(id))
            {
                row = null;
                return false;
            }

            return _items.TryGetValue(id, out row);
        }

        /// <summary>Tên hiển thị của một món vật phẩm: trang bị dùng EquipNames.Display, vật phẩm thường lấy từ item.csv.</summary>
        public static string GetItemDisplayName(ItemView item)
        {
            if (item == null)
            {
                return "";
            }

            return GetItemDisplayName(item.ItemId, item.Bac, item.EqSlot);
        }

        /// <summary>Tên hiển thị của một món theo mã, bậc và ô trang bị (nếu có).</summary>
        public static string GetItemDisplayName(string itemId, int bac = 0, string eqSlot = null)
        {
            if (!string.IsNullOrEmpty(eqSlot))
            {
                return EquipNames.Display(bac, eqSlot);
            }

            if (TryGetItem(itemId, out ClientItemRow row) && !string.IsNullOrEmpty(row.Ten))
            {
                return row.Ten;
            }

            if (EquipCode.TryParse(itemId, out int parsedBac, out _))
            {
                return $"{EquipNames.GetTierName(parsedBac)} Trang bị";
            }

            return itemId ?? "";
        }

        /// <summary>Đơn giá bán NPC của một món (khớp công thức server PlayerItems.GetNpcSellUnitPrice).</summary>
        public static long GetNpcSellUnitPrice(ItemView item)
        {
            if (item == null)
            {
                return 0L;
            }

            if (TryGetItem(item.ItemId, out ClientItemRow row))
            {
                return row.BanNpc;
            }

            if (!string.IsNullOrEmpty(item.EqSlot))
            {
                return 10L * (item.Bac + 1) * (item.Pham + 1) * (100L + item.Enhance * 10L) / 100L;
            }

            return 0L;
        }

        /// <summary>Tra dòng chỉ số phụ từ dong_phu.csv.</summary>
        public static bool TryGetSubStat(string id, out SubStatRow row)
        {
            EnsureEquipLoaded();
            if (string.IsNullOrEmpty(id))
            {
                row = null;
                return false;
            }

            return _subStats.TryGetValue(id, out row);
        }

        /// <summary>Tên tiếng Việt của dòng phụ hoặc dòng đặc biệt đồ Tiên (TIEN_*).</summary>
        public static string DongPhuName(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return "";
            }

            switch (id)
            {
                case SpecialLines.ThienPhat:
                    return "Thiên Phạt";
                case SpecialLines.BatDong:
                    return "Bất Động";
                case SpecialLines.HuyetMa:
                    return "Huyết Ma";
                case SpecialLines.NguHanh:
                    return "Ngũ Hành Quy Nhất";
                case SpecialLines.TruongThanh:
                    return "Trường Thanh";
            }

            EnsureEquipLoaded();
            return _subStats.TryGetValue(id, out SubStatRow row) && !string.IsNullOrEmpty(row.Ten) ? row.Ten : id;
        }

        /// <summary>Mô tả ngắn của dòng đặc biệt đồ Tiên (file 04 §2.5).</summary>
        public static string GetSpecialLineDesc(string id)
        {
            switch (id)
            {
                case SpecialLines.ThienPhat:
                    return "3% gọi sét 150% Công quanh mục tiêu";
                case SpecialLines.BatDong:
                    return "Giảm 30% thời gian bị khống chế";
                case SpecialLines.HuyetMa:
                    return "Hạ mục tiêu hồi 5% HP";
                case SpecialLines.NguHanh:
                    return "+10% sát thương lên mục tiêu bị khắc";
                case SpecialLines.TruongThanh:
                    return "Hồi 1% HP mỗi 5 giây";
                default:
                    return "";
            }
        }

        /// <summary>Dòng phụ có đơn vị phần trăm (PCT_BP) hay không (ngược lại là điểm phẳng DIEM).</summary>
        public static bool DongPhuIsPercent(string id)
        {
            return TryGetSubStat(id, out SubStatRow row)
                && string.Equals(row.DonVi, "PCT_BP", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Danh sách NPC trên bản đồ <paramref name="mapId"/> với tọa độ thế giới đã quy đổi.</summary>
        public static IReadOnlyList<ClientNpcRow> NpcsOf(string mapId)
        {
            EnsureNpcsLoaded();
            return !string.IsNullOrEmpty(mapId) && _npcsByMap.TryGetValue(mapId, out List<ClientNpcRow> list)
                ? (IReadOnlyList<ClientNpcRow>)list
                : Array.Empty<ClientNpcRow>();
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

        private static long ParseLongOrDefault(string raw, long fallback)
        {
            return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value) ? value : fallback;
        }

        private static void EnsureItemsLoaded()
        {
            if (_items != null)
            {
                return;
            }

            _items = new Dictionary<string, ClientItemRow>(StringComparer.Ordinal);
            // Nạp nguyên liệu trước để dòng item chính thức luôn được ưu tiên.
            List<List<string>> materials = ReadRows("material");
            if (materials.Count > 0)
            {
                int matIdCol = materials[0].IndexOf("mat_id");
                int matNameCol = materials[0].IndexOf("ten");
                for (int i = 1; i < materials.Count; i++)
                {
                    string id = ReadCell(materials[i], matIdCol);
                    if (!string.IsNullOrEmpty(id))
                    {
                        _items[id] = ItemRow.CreateMaterial<ClientItemRow>(id, ReadCell(materials[i], matNameCol));
                    }
                }
            }

            List<List<string>> rows = ReadRows("item");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("item_id");
            int tenCol = header.IndexOf("ten");
            int loaiCol = header.IndexOf("loai");
            int phamCol = header.IndexOf("pham");
            int realmCol = header.IndexOf("canh_gioi_yc");
            int sectCol = header.IndexOf("phai_yc");
            int stackCol = header.IndexOf("stack_max");
            int khoaCol = header.IndexOf("khoa");
            int banNpcCol = header.IndexOf("ban_npc");
            int vutCol = header.IndexOf("vut_duoc");
            int kieuHanCol = header.IndexOf("kieu_han");
            int iconCol = header.IndexOf("icon");
            if (idCol < 0)
            {
                return;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string itemId = ReadCell(row, idCol);
                if (string.IsNullOrEmpty(itemId))
                {
                    continue;
                }

                string ten = ReadCell(row, tenCol);
                _items[itemId] = new ClientItemRow
                {
                    Id = itemId,
                    Ten = string.IsNullOrEmpty(ten) ? itemId : ten,
                    Loai = ReadCell(row, loaiCol),
                    Pham = ParseIntOrDefault(ReadCell(row, phamCol), 0),
                    CanhGioiYc = ParseIntOrDefault(ReadCell(row, realmCol), 0),
                    PhaiYc = ReadCell(row, sectCol),
                    StackMax = ParseIntOrDefault(ReadCell(row, stackCol), 1),
                    Khoa = ReadCell(row, khoaCol),
                    BanNpc = ParseLongOrDefault(ReadCell(row, banNpcCol), 0L),
                    VutDuoc = ParseIntOrDefault(ReadCell(row, vutCol), 0) != 0,
                    KieuHan = ReadCell(row, kieuHanCol),
                    Icon = ReadCell(row, iconCol)
                };
            }
        }

        private static void EnsureEquipLoaded()
        {
            if (_equipTables != null)
            {
                return;
            }

            _subStats = new Dictionary<string, SubStatRow>(StringComparer.Ordinal);
            List<EquipBaseRow> equipBase = LoadEquipBaseRows();
            List<SubStatRow> subStatList = LoadSubStatRows();
            List<QualityWeightRow> qualityWeights = LoadQualityWeightRows();
            List<EnhanceRow> enhances = LoadEnhanceRows();
            List<EnhanceTierRow> enhanceTiers = LoadEnhanceTierRows();
            string soDongTheoPham = LoadSoDongTheoPham();

            for (int i = 0; i < subStatList.Count; i++)
            {
                SubStatRow sub = subStatList[i];
                if (!string.IsNullOrEmpty(sub.Id))
                {
                    _subStats[sub.Id] = sub;
                }
            }

            _equipTables = new EquipTables(equipBase, subStatList, qualityWeights, enhances, enhanceTiers, soDongTheoPham);
        }

        private static List<EquipBaseRow> LoadEquipBaseRows()
        {
            var result = new List<EquipBaseRow>();
            List<List<string>> rows = ReadRows("equip_base");
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> header = rows[0];
            int bacCol = header.IndexOf("bac_do");
            int lvCol = header.IndexOf("level_tham_chieu");
            int oCol = header.IndexOf("o");
            int tenOCol = header.IndexOf("ten_o");
            int chiSoCol = header.IndexOf("chi_so");
            int valCol = header.IndexOf("gia_tri_pham_trang");
            if (bacCol < 0 || oCol < 0 || chiSoCol < 0)
            {
                return result;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string o = ReadCell(row, oCol);
                if (string.IsNullOrEmpty(o))
                {
                    continue;
                }

                result.Add(new EquipBaseRow
                {
                    Bac = ParseIntOrDefault(ReadCell(row, bacCol), 0),
                    LevelThamChieu = ParseIntOrDefault(ReadCell(row, lvCol), 0),
                    O = o,
                    TenO = ReadCell(row, tenOCol),
                    ChiSo = ReadCell(row, chiSoCol),
                    GiaTriPhamTrang = ParseLongOrDefault(ReadCell(row, valCol), 0L)
                });
            }

            return result;
        }

        private static List<SubStatRow> LoadSubStatRows()
        {
            var result = new List<SubStatRow>();
            List<List<string>> rows = ReadRows("dong_phu");
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("dong_id");
            int tenCol = header.IndexOf("ten");
            int oRaCol = header.IndexOf("o_ra");
            int max1Col = header.IndexOf("max_bac1");
            int max7Col = header.IndexOf("max_bac7");
            int donViCol = header.IndexOf("don_vi");
            int chiPveCol = header.IndexOf("chi_pve");
            if (idCol < 0)
            {
                return result;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string id = ReadCell(row, idCol);
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                result.Add(new SubStatRow
                {
                    Id = id,
                    Ten = ReadCell(row, tenCol),
                    ORa = SplitSemicolon(ReadCell(row, oRaCol)),
                    MaxBac1 = ParseIntOrDefault(ReadCell(row, max1Col), 0),
                    MaxBac7 = ParseIntOrDefault(ReadCell(row, max7Col), 0),
                    DonVi = ReadCell(row, donViCol),
                    ChiPve = ParseIntOrDefault(ReadCell(row, chiPveCol), 0) != 0
                });
            }

            return result;
        }

        private static List<QualityWeightRow> LoadQualityWeightRows()
        {
            var result = new List<QualityWeightRow>();
            List<List<string>> rows = ReadRows("do_tinh_luat");
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> header = rows[0];
            int dtCol = header.IndexOf("do_tinh");
            int wCol = header.IndexOf("trong_so");
            int nhanCol = header.IndexOf("nhan");
            if (dtCol < 0)
            {
                return result;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (string.IsNullOrEmpty(ReadCell(row, dtCol)))
                {
                    continue;
                }

                result.Add(new QualityWeightRow
                {
                    DoTinh = ParseIntOrDefault(ReadCell(row, dtCol), 90),
                    TrongSo = ParseIntOrDefault(ReadCell(row, wCol), 0),
                    Nhan = ReadCell(row, nhanCol)
                });
            }

            return result;
        }

        private static List<EnhanceRow> LoadEnhanceRows()
        {
            var result = new List<EnhanceRow>();
            List<List<string>> rows = ReadRows("cuong_hoa");
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> header = rows[0];
            int mucCol = header.IndexOf("muc");
            int rateCol = header.IndexOf("ti_le_bp");
            int daCol = header.IndexOf("da_cap");
            int cpCol = header.IndexOf("cuc_pham_linh_thach");
            int phiCol = header.IndexOf("phi_x_bac_cong_1");
            int failCol = header.IndexOf("that_bai");
            int pctCol = header.IndexOf("tong_tang_chi_so_pct");
            if (mucCol < 0)
            {
                return result;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (string.IsNullOrEmpty(ReadCell(row, mucCol)))
                {
                    continue;
                }

                result.Add(new EnhanceRow
                {
                    Muc = ParseIntOrDefault(ReadCell(row, mucCol), 0),
                    TiLeBp = ParseIntOrDefault(ReadCell(row, rateCol), 0),
                    DaCap = ParseIntOrDefault(ReadCell(row, daCol), 1),
                    CucPhamLinhThach = ParseIntOrDefault(ReadCell(row, cpCol), 0),
                    PhiXBacCong1 = ParseLongOrDefault(ReadCell(row, phiCol), 0L),
                    ThatBai = ReadCell(row, failCol),
                    TongTangChiSoPct = ParseIntOrDefault(ReadCell(row, pctCol), 0)
                });
            }

            return result;
        }

        private static List<EnhanceTierRow> LoadEnhanceTierRows()
        {
            var result = new List<EnhanceTierRow>();
            List<List<string>> rows = ReadRows("cuong_hoa_bac");
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> header = rows[0];
            int bacCol = header.IndexOf("bac");
            int coefCol = header.IndexOf("he_so_phi_x10");
            if (bacCol < 0)
            {
                return result;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (string.IsNullOrEmpty(ReadCell(row, bacCol)))
                {
                    continue;
                }

                result.Add(new EnhanceTierRow
                {
                    Bac = ParseIntOrDefault(ReadCell(row, bacCol), 0),
                    HeSoPhiX10 = ParseIntOrDefault(ReadCell(row, coefCol), 10)
                });
            }

            return result;
        }

        private static string LoadSoDongTheoPham()
        {
            List<List<string>> rows = ReadRows("dong_phu_luat");
            if (rows.Count == 0)
            {
                return "";
            }

            List<string> header = rows[0];
            int keyCol = header.IndexOf("khoa");
            int valCol = header.IndexOf("gia_tri");
            if (keyCol < 0 || valCol < 0)
            {
                return "";
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                if (string.Equals(ReadCell(row, keyCol), "so_dong_theo_pham", StringComparison.Ordinal))
                {
                    return ReadCell(row, valCol);
                }
            }

            return "";
        }

        private static void EnsureNpcsLoaded()
        {
            if (_npcsByMap != null)
            {
                return;
            }

            EnsureLoaded();
            _npcsByMap = new Dictionary<string, List<ClientNpcRow>>(StringComparer.Ordinal);
            List<List<string>> rows = ReadRows("npc");
            if (rows.Count == 0)
            {
                return;
            }

            List<string> header = rows[0];
            int idCol = header.IndexOf("npc_id");
            int mapCol = header.IndexOf("map_id");
            int xCol = header.IndexOf("x");
            int yCol = header.IndexOf("y");
            int sectCol = header.IndexOf("sect_id");
            int roleCol = header.IndexOf("vai_tro");
            int facingCol = header.IndexOf("huong");
            int questCol = header.IndexOf("hien_khi_quest");
            int funcCol = header.IndexOf("chuc_nang");
            int refCol = header.IndexOf("tham_chieu");
            int nameCol = header.IndexOf("_ten");
            if (idCol < 0 || mapCol < 0)
            {
                return;
            }

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string npcId = ReadCell(row, idCol);
                string mapId = ReadCell(row, mapCol);
                if (string.IsNullOrEmpty(npcId) || string.IsNullOrEmpty(mapId))
                {
                    continue;
                }

                int csvX = ParseIntOrDefault(ReadCell(row, xCol), 0);
                int csvY = ParseIntOrDefault(ReadCell(row, yCol), 0);
                Vector2Int mapSize = MapSize(mapId);
                string npcName = ReadCell(row, nameCol);

                var entry = new ClientNpcRow
                {
                    Id = npcId,
                    MapId = mapId,
                    Ten = string.IsNullOrEmpty(npcName) ? npcId : npcName,
                    WorldX = csvX + 0.5f,
                    WorldY = mapSize.y - csvY - 0.5f,
                    SectId = ReadCell(row, sectCol),
                    Role = ReadCell(row, roleCol),
                    Huong = ReadCell(row, facingCol),
                    VisibleQuest = ReadCell(row, questCol),
                    ChucNang = ReadCell(row, funcCol),
                    ShopId = ReadCell(row, refCol)
                };

                if (!_npcsByMap.TryGetValue(mapId, out List<ClientNpcRow> list))
                {
                    list = new List<ClientNpcRow>();
                    _npcsByMap[mapId] = list;
                }

                list.Add(entry);
            }
        }

        private static string[] SplitSemicolon(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Array.Empty<string>();
            }

            string[] parts = raw.Split(';');
            var clean = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (trimmed.Length > 0)
                {
                    clean.Add(trimmed);
                }
            }

            return clean.Count > 0 ? clean.ToArray() : Array.Empty<string>();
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
