# TỰ QUYẾT – Tán Tu

| Ngày | Việc | Chọn gì | Vì sao | File liên quan |
| --- | --- | --- | --- | --- |
| 13/12/2026 | Cấu trúc thư mục | Project Unity giữ ở gốc repo (không có `client/`); server .NET để `server/` | Repo đã là project Unity có GameUp Core; dời vào `client/` làm hỏng đường dẫn/reference, không lợi gì | `CLAUDE.md`, `.gitignore` |
| 13/12/2026 | CLAUDE.md | Gộp: Phần A (GDD v12) + Phần B (GameUp Core); không ghi đè | Giữ luật code Unity của GameUp (GULogger, UIScreen…) cùng luật game | `CLAUDE.md`, `_cu/CLAUDE_gameup_goc.md` |
| 13/12/2026 | Chạy script Python trên Windows | Chạy với `PYTHONUTF8=1` | Script mở file không ghi encoding → lỗi cp1252 trên Windows; không sửa script | `tools/v11/validate_v11.py`, `tools/gen_sql.py` |
| 13/12/2026 | T0 – căn cứ phân loại nguồn | Lịch sử git: commit `a924d8668` + `Legacy/` = NSO; file sau 23/11 = ĐỘI_VIẾT trừ file ghi "theo Legacy / game mẫu" (tính NSO). So hash: không file NSO nào lẫn trong `Assets/_MainProject` | Có bằng chứng, không cần hỏi | `docs/PHAN_TICH_HIEN_TRANG.md` §9–10 |
| 13/12/2026 | T0 – mẫu nhân vật cũ | ĐỘI_VIẾT nhưng không làm mẫu chuẩn; mẫu chuẩn = `docs/gdd/mau_chuan/` đợt 0 | Lệch 5 luật kỹ thuật (75 px, ~130 màu, sheet khung, vũ khí liền, trộn tỉ lệ tile); file 28 §6 | `art_bible_lop1.md`, PHAN_TICH §6 |
| 13/12/2026 | T0 – art bên thứ ba (Tiny Swords, Cainos, FM) và art PixelLab cũ | Không chuyển | Lệch bảng 40 màu / tỉ lệ pixel; giấy phép cấm phân phối lại; lớp 1 có danh sách asset riêng | PHAN_TICH §10 |
| 13/12/2026 | T0 – dùng lại | 13 file hạ tầng C# (Serialization, Random, CollisionGrid, GridPathFinder, Vec2, CellType, CsvReader, TextTable, TextArg) + font Be Vietnam Pro; chuyển ở đầu M0 | Đội viết, sạch, C# thuần, không phụ thuộc class cũ; font đúng file 22 §1.3 | PHAN_TICH §10 |
| 13/12/2026 | T0 – "bản HTML phái Kiếm" | Bỏ qua | Không có trong repo cũ | – |
