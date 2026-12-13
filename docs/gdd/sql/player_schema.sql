-- Tán Tu – dữ liệu người chơi lớp 1 (MySQL 8). Viết tay; chạy SAU sql/schema.sql (cùng database `tantu`).
-- Luật: mọi bảng có khóa chính; tham chiếu dữ liệu tĩnh là khóa ngoại tới bảng tĩnh; thời gian lưu UTC dạng DATETIME(3).
-- Server là nơi duy nhất ghi các bảng này (file 21). Client không bao giờ ghi DB.
USE tantu;

CREATE TABLE account (
  account_id      BIGINT NOT NULL AUTO_INCREMENT,
  ten_dang_nhap   VARCHAR(32) NOT NULL UNIQUE,
  mat_khau_hash   VARCHAR(128) NOT NULL,           -- argon2id hoặc bcrypt
  so_dien_thoai   VARCHAR(16) NULL,                -- gom tài khoản cùng SĐT (Q61, Q94); lớp 1 chưa bắt buộc
  tao_luc         DATETIME(3) NOT NULL,
  khoa_den        DATETIME(3) NULL,
  PRIMARY KEY (account_id),
  KEY (so_dien_thoai)
) ENGINE=InnoDB;

CREATE TABLE player (
  player_id       BIGINT NOT NULL AUTO_INCREMENT,
  account_id      BIGINT NOT NULL,
  ten             VARCHAR(16) NOT NULL UNIQUE,
  gioi            ENUM('M','F') NOT NULL,
  sect_id         VARCHAR(64) NULL,                -- NULL khi chưa chọn phái (tân thủ)
  level           INT NOT NULL DEFAULT 1,
  realm_id        VARCHAR(64) NOT NULL DEFAULT 'REALM_01',
  tu_vi           BIGINT NOT NULL DEFAULT 0,
  map_id          VARCHAR(64) NOT NULL DEFAULT 'MAP_001',
  x               INT NOT NULL DEFAULT 0,
  y               INT NOT NULL DEFAULT 0,
  tang_cao        INT NOT NULL DEFAULT 0,          -- tầng cao trên map nhiều tầng
  hp              INT NOT NULL,
  mp              INT NOT NULL,
  dao_tam         ENUM('CHUA','THUAN','NGHICH') NOT NULL DEFAULT 'CHUA',
  doi_dao_tam_con TINYINT NOT NULL DEFAULT 1,      -- đổi Thuận/Nghịch 1 lần (Q95)
  tao_luc         DATETIME(3) NOT NULL,
  online_cuoi     DATETIME(3) NULL,
  PRIMARY KEY (player_id),
  FOREIGN KEY (account_id) REFERENCES account(account_id),
  FOREIGN KEY (sect_id)    REFERENCES sect(sect_id),
  FOREIGN KEY (realm_id)   REFERENCES realm(realm_id),
  FOREIGN KEY (map_id)     REFERENCES map(map_id)
) ENGINE=InnoDB;

CREATE TABLE player_potential (            -- tiềm năng (file 01)
  player_id BIGINT NOT NULL, chi_so VARCHAR(16) NOT NULL, diem INT NOT NULL DEFAULT 0,
  PRIMARY KEY (player_id, chi_so), FOREIGN KEY (player_id) REFERENCES player(player_id)
) ENGINE=InnoDB;

CREATE TABLE player_skill (
  player_id BIGINT NOT NULL, skill_id VARCHAR(64) NOT NULL, cap INT NOT NULL DEFAULT 1, o_phim TINYINT NULL,
  PRIMARY KEY (player_id, skill_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (skill_id) REFERENCES skill(skill_id)
) ENGINE=InnoDB;

CREATE TABLE player_item (                 -- mỗi món một dòng, có uid (file 21 §3.2)
  item_uid    BIGINT NOT NULL AUTO_INCREMENT,
  player_id   BIGINT NOT NULL,
  item_id     VARCHAR(64) NOT NULL,
  so_luong    INT NOT NULL DEFAULT 1,
  vi_tri      ENUM('TUI','MAC','KHO') NOT NULL DEFAULT 'TUI',
  o           INT NOT NULL,                -- ô túi / ô trang bị
  cuong_hoa   INT NOT NULL DEFAULT 0,
  do_tinh     INT NULL,                    -- 90–100 (Q69); NULL nếu không phải trang bị
  dong_phu    JSON NULL,                   -- dòng phụ ngẫu nhiên
  khoa        TINYINT(1) NOT NULL DEFAULT 0,
  het_han     DATETIME(3) NULL,
  PRIMARY KEY (item_uid),
  UNIQUE KEY (player_id, vi_tri, o),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (item_id) REFERENCES item(item_id)
) ENGINE=InnoDB;

CREATE TABLE player_currency (
  player_id BIGINT NOT NULL, cur_id VARCHAR(64) NOT NULL, so_du BIGINT NOT NULL DEFAULT 0,
  PRIMARY KEY (player_id, cur_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (cur_id) REFERENCES currency(cur_id)
) ENGINE=InnoDB;

CREATE TABLE player_quest (
  player_id BIGINT NOT NULL, quest_id VARCHAR(64) NOT NULL,
  trang_thai ENUM('NHAN','XONG','TRA') NOT NULL, tien_do JSON NULL, cap_nhat DATETIME(3) NOT NULL,
  PRIMARY KEY (player_id, quest_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (quest_id) REFERENCES quest(quest_id)
) ENGINE=InnoDB;

CREATE TABLE player_buff (
  player_id BIGINT NOT NULL, buff_id VARCHAR(64) NOT NULL, het_luc DATETIME(3) NOT NULL, tang INT NOT NULL DEFAULT 1,
  PRIMARY KEY (player_id, buff_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (buff_id) REFERENCES buff(buff_id)
) ENGINE=InnoDB;

CREATE TABLE player_mount (                -- tọa kỵ (Q89): cấp, sao
  player_id BIGINT NOT NULL, mount_id VARCHAR(64) NOT NULL, cap INT NOT NULL DEFAULT 1, sao INT NOT NULL DEFAULT 0,
  may_man_bp INT NOT NULL DEFAULT 0, dang_cuoi TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (player_id, mount_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (mount_id) REFERENCES toa_ky_v11(mount_id)
) ENGINE=InnoDB;

CREATE TABLE player_kiep_log (             -- lịch sử độ kiếp, để cân bằng và phễu tân thủ
  kiep_uid BIGINT NOT NULL AUTO_INCREMENT, player_id BIGINT NOT NULL, den_realm VARCHAR(64) NOT NULL,
  ket_qua ENUM('QUA','TRUOT') NOT NULL, dot_dat INT NOT NULL, luc DATETIME(3) NOT NULL,
  PRIMARY KEY (kiep_uid), FOREIGN KEY (player_id) REFERENCES player(player_id), FOREIGN KEY (den_realm) REFERENCES realm(realm_id)
) ENGINE=InnoDB;

CREATE TABLE party (                       -- tổ đội lớp 1 (2–5 người); giữ trong bộ nhớ server, bảng này chỉ để log
  party_uid BIGINT NOT NULL AUTO_INCREMENT, truong_nhom BIGINT NOT NULL, tao_luc DATETIME(3) NOT NULL, giai_tan DATETIME(3) NULL,
  PRIMARY KEY (party_uid), FOREIGN KEY (truong_nhom) REFERENCES player(player_id)
) ENGINE=InnoDB;

CREATE TABLE chat_log (                    -- kênh lớp 1: THE_GIOI, TONG, DOI, RIENG
  chat_uid BIGINT NOT NULL AUTO_INCREMENT, kenh ENUM('THE_GIOI','TONG','DOI','RIENG') NOT NULL,
  nguoi_gui BIGINT NOT NULL, nguoi_nhan BIGINT NULL, noi_dung VARCHAR(200) NOT NULL, luc DATETIME(3) NOT NULL,
  PRIMARY KEY (chat_uid), KEY (kenh, luc), FOREIGN KEY (nguoi_gui) REFERENCES player(player_id)
) ENGINE=InnoDB;

CREATE TABLE funnel_event (                -- phễu tân thủ + 12 chỉ số giữ chân (Q99)
  ev_uid BIGINT NOT NULL AUTO_INCREMENT, player_id BIGINT NOT NULL, buoc VARCHAR(64) NOT NULL, luc DATETIME(3) NOT NULL, them JSON NULL,
  PRIMARY KEY (ev_uid), KEY (buoc, luc), FOREIGN KEY (player_id) REFERENCES player(player_id)
) ENGINE=InnoDB;
