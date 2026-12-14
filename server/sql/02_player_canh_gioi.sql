-- Bổ sung của dự án (M1d). Chạy SAU 01_player_bo_sung.sql.
-- TU_QUYET 14/12/2026: file 02 §2 có kho tu vi tích trữ và tích lũy phá chướng nhưng bảng player chưa có cột.
USE tantu;
ALTER TABLE player ADD COLUMN tich_tru BIGINT NOT NULL DEFAULT 0 AFTER tu_vi;
ALTER TABLE player ADD COLUMN pha_chuong_tich_luy_bp INT NOT NULL DEFAULT 0 AFTER tich_tru;
