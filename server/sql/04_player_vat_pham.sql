-- Bổ sung của dự án (M3-G3). Chạy SAU 03_player_kiep.sql.
-- Trang bị sinh động EQ_T*_PHAM* không có dòng trong bảng tĩnh item (file 04 v10.1);
-- bổ sung cột trang bị, sức chứa hành trang và bảng giới hạn mua shop NPC.
USE tantu;

ALTER TABLE player_item DROP FOREIGN KEY player_item_ibfk_2;

ALTER TABLE player_item
  ADD COLUMN eq_o VARCHAR(4) NULL AFTER item_id,
  ADD COLUMN bac TINYINT NOT NULL DEFAULT 0 AFTER eq_o,
  ADD COLUMN pham TINYINT NOT NULL DEFAULT 0 AFTER bac,
  ADD COLUMN tich_luy_bp INT NOT NULL DEFAULT 0 AFTER cuong_hoa;

ALTER TABLE player ADD COLUMN tui_o INT NOT NULL DEFAULT 30 AFTER kiep_that_bai;

CREATE TABLE player_shop_limit (
  player_id BIGINT NOT NULL,
  shop_id   VARCHAR(64) NOT NULL,
  item_id   VARCHAR(64) NOT NULL,
  ky        BIGINT NOT NULL,
  da_mua    INT NOT NULL,
  PRIMARY KEY (player_id, shop_id, item_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id)
) ENGINE=InnoDB;
