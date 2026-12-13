-- Bổ sung của dự án cho docs/gdd/sql/player_schema.sql (không sửa file GDD). Chạy SAU player_schema.sql.
-- TU_QUYET 13/12/2026: CHAR_CREATE (file 27) có hair_color 0–5 nhưng bảng player chưa có cột.
USE tantu;
ALTER TABLE player ADD COLUMN toc_mau TINYINT NOT NULL DEFAULT 0 AFTER gioi;
