-- Bổ sung của dự án (M1e). Chạy SAU 02_player_canh_gioi.sql.
-- TU_QUYET 14/12/2026: file 02 §3.4 "kinh nghiệm độ kiếp" (mỗi lần thất bại +4% kháng lôi, về 0 khi thành công) cần lưu số lần thất bại.
USE tantu;
ALTER TABLE player ADD COLUMN kiep_that_bai INT NOT NULL DEFAULT 0 AFTER pha_chuong_tich_luy_bp;
