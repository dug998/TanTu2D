# TỰ QUYẾT – Tán Tu

| Ngày | Việc | Chọn gì | Vì sao | File liên quan |
| --- | --- | --- | --- | --- |
| 13/12/2026 | Cấu trúc thư mục | Project Unity giữ ở gốc repo (không có `client/`); server .NET để `server/` | Repo đã là project Unity có GameUp Core; dời vào `client/` làm hỏng đường dẫn/reference, không lợi gì | `CLAUDE.md`, `.gitignore` |
| 13/12/2026 | CLAUDE.md | Gộp: Phần A (GDD v12) + Phần B (GameUp Core); không ghi đè | Giữ luật code Unity của GameUp (GULogger, UIScreen…) cùng luật game | `CLAUDE.md`, `_cu/CLAUDE_gameup_goc.md` |
| 13/12/2026 | Chạy script Python trên Windows | Chạy với `PYTHONUTF8=1` | Script mở file không ghi encoding → lỗi cp1252 trên Windows; không sửa script | `tools/v11/validate_v11.py`, `tools/gen_sql.py` |
