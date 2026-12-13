-- Tán Tu: Bên Lề Thiên Đạo – schema dữ liệu tĩnh, MySQL 8. SINH TỰ ĐỘNG bởi tools/gen_sql.py từ data/*.csv – không sửa tay.
-- Mọi bảng có khóa chính (bảng không có khóa tự nhiên dùng `_row`). Khóa ngoại chỉ sinh khi mọi giá trị khớp bảng đích.
-- Nạp: tools/load_sql.py (tắt FOREIGN_KEY_CHECKS khi nạp, bật lại và kiểm cuối).
SET NAMES utf8mb4;
CREATE DATABASE IF NOT EXISTS tantu CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE tantu;
SET FOREIGN_KEY_CHECKS=0;

CREATE TABLE `achievement` (
  `ac_id` VARCHAR(64) NOT NULL,
  `danh_muc` VARCHAR(64),
  `ten` VARCHAR(64),
  `dieu_kien` VARCHAR(64),
  `diem` INT,
  `thuong` VARCHAR(64),
  PRIMARY KEY (`ac_id`)
) ENGINE=InnoDB;

CREATE TABLE `activity` (
  `act_id` VARCHAR(64) NOT NULL,
  `level_mo` INT,
  `khung_gio` TEXT,
  `hinh_thuc` TEXT,
  `luot` TEXT,
  `thuong` TEXT,
  `npc` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`act_id`)
) ENGINE=InnoDB;

CREATE TABLE `agent_skill` (
  `ma` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `loai` VARCHAR(64),
  `dung_khi` TEXT,
  `lam_gi` TEXT,
  `cong_kiem` TEXT,
  `luot` INT,
  `ban_that` TEXT,
  PRIMARY KEY (`ma`)
) ENGINE=InnoDB;

CREATE TABLE `ai_profile` (
  `ai_id` VARCHAR(64) NOT NULL,
  `chu_dong` TINYINT(1),
  `tam_phat_hien_x100` INT,
  `tam_danh_x100` INT,
  `giu_khoang_cach_x100` INT,
  `toc_chay_bp` INT,
  `chu_ky_danh_ms` INT,
  `ban_kinh_tuan_x100` INT,
  `nghi_min_ms` INT,
  `nghi_max_ms` INT,
  `leash_x100` INT,
  `bo_cuoc_ms` INT,
  `doi_muc_tieu_bp` INT,
  `bay` TINYINT(1),
  `quay_ve_toc_bp` INT,
  `tim_duong_ms` INT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`ai_id`)
) ENGINE=InnoDB;

CREATE TABLE `art_spec` (
  `art_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `kich_thuoc` TEXT,
  `huong` TEXT,
  `khung_hinh` TEXT,
  `bang_mau` TEXT,
  `vien` TEXT,
  `goc_nhin` TEXT,
  `neo` TEXT,
  `dat_ten_file` TEXT,
  `mau_chuan` TEXT,
  `pixellab` TEXT,
  `dung` TEXT,
  `sai` TEXT,
  `kiem` TEXT,
  PRIMARY KEY (`art_id`)
) ENGINE=InnoDB;

CREATE TABLE `art_ref` (
  `ref_id` VARCHAR(64) NOT NULL,
  `art_id` VARCHAR(64),
  `mo_ta` TEXT,
  `duong_dan` TEXT,
  `trang_thai` TEXT,
  PRIMARY KEY (`ref_id`),
  FOREIGN KEY (`art_id`) REFERENCES `art_spec`(`art_id`)
) ENGINE=InnoDB;

CREATE TABLE `asset_list` (
  `asset_id` VARCHAR(64) NOT NULL,
  `nhom` VARCHAR(64),
  `kich_thuoc` VARCHAR(255),
  `frame` VARCHAR(255),
  `mo_ta` TEXT,
  `prompt_pixellab` TEXT,
  `tham_chieu` VARCHAR(64),
  `trang_thai` VARCHAR(64),
  PRIMARY KEY (`asset_id`)
) ENGINE=InnoDB;

CREATE TABLE `base_stats` (
  `level` INT NOT NULL,
  `hp` INT,
  `linh_luc` INT,
  `cong` INT,
  `thu` INT,
  `chinh_xac` INT,
  `ne_tranh` INT,
  `he_so_K_thu` INT,
  PRIMARY KEY (`level`)
) ENGINE=InnoDB;

CREATE TABLE `bo_di_mat_gi` (
  `ma` VARCHAR(64) NOT NULL,
  `nhom` VARCHAR(64),
  `so_phu_thuoc` INT,
  `so_noi_toi` INT,
  `bo_di_mat` TEXT,
  `muc_do` VARCHAR(64),
  PRIMARY KEY (`ma`)
) ENGINE=InnoDB;

CREATE TABLE `realm` (
  `realm_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `R` VARCHAR(64),
  `level_tu` VARCHAR(64),
  `level_den` VARCHAR(64),
  `tho_nguyen_max` VARCHAR(64),
  `dan_dot_pha` VARCHAR(64),
  `ti_le_goc` VARCHAR(64),
  `kiep` VARCHAR(64),
  `phachuong_dan` VARCHAR(64),
  PRIMARY KEY (`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `map` (
  `map_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `realm_id` VARCHAR(64),
  `level_min` INT,
  `level_max` INT,
  `tileset` VARCHAR(64),
  `rong` INT,
  `cao` INT,
  `_ten` TEXT,
  PRIMARY KEY (`map_id`),
  FOREIGN KEY (`realm_id`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss` (
  `boss_id` VARCHAR(64) NOT NULL,
  `loai_boss` VARCHAR(64),
  `level` INT,
  `he` VARCHAR(64),
  `map_id` VARCHAR(64),
  `hp_bp` INT,
  `cong_bp` INT,
  `thu_bp` INT,
  `cuong_no_sau_ms` INT,
  `cuong_no_bp_moi_phut` INT,
  `reset_khong_ai_ms` INT,
  `ai_profile` VARCHAR(64),
  `trang_thai` VARCHAR(64),
  `_ten` TEXT,
  `_ngoai_hinh` TEXT,
  PRIMARY KEY (`boss_id`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`ai_profile`) REFERENCES `ai_profile`(`ai_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss_co_che` (
  `boss_id` VARCHAR(64) NOT NULL,
  `ma` VARCHAR(64) NOT NULL,
  `tham_so` VARCHAR(255),
  `_mo_ta` TEXT,
  PRIMARY KEY (`boss_id`, `ma`),
  FOREIGN KEY (`boss_id`) REFERENCES `boss`(`boss_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss_dat` (
  `boss_id` VARCHAR(64) NOT NULL,
  `stt` INT NOT NULL,
  `map_id` VARCHAR(64),
  `x` INT,
  `y` INT,
  `kieu` VARCHAR(64),
  `act_id` VARCHAR(64),
  `so_nguoi_min` INT,
  `so_nguoi_max` INT,
  `luot` TEXT,
  `phe` VARCHAR(64),
  `_ghi_chu` TEXT,
  PRIMARY KEY (`boss_id`, `stt`),
  FOREIGN KEY (`boss_id`) REFERENCES `boss`(`boss_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`act_id`) REFERENCES `activity`(`act_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss_object` (
  `obj_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `boss_id` VARCHAR(64),
  `hp_pct_boss_bp` INT,
  `cong_pct_boss_bp` INT,
  `ai_profile` VARCHAR(64),
  `chet_khi_boss_chet` INT,
  `_ten` TEXT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`obj_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss_phase` (
  `boss_id` VARCHAR(64) NOT NULL,
  `pha` INT NOT NULL,
  `hp_tu_bp` INT,
  `he` VARCHAR(64),
  `ky_nang` TEXT,
  `effects_vao_pha` TEXT,
  `trieu_hoi` VARCHAR(64),
  `_mo_ta` TEXT,
  PRIMARY KEY (`boss_id`, `pha`),
  FOREIGN KEY (`boss_id`) REFERENCES `boss`(`boss_id`)
) ENGINE=InnoDB;

CREATE TABLE `boss_v11` (
  `boss_id` VARCHAR(64) NOT NULL,
  `realm_id` VARCHAR(64),
  `_canh_gioi` TEXT,
  `khuon_chi_so` VARCHAR(64),
  `level` INT,
  `loai` VARCHAR(64),
  `khuon` VARCHAR(64),
  `nhan` VARCHAR(64),
  `_chuong` TEXT,
  `giet_duoc` TINYINT(1),
  `co_buoc2` VARCHAR(64),
  `thuan_phuc` VARCHAR(64),
  `kiem_lai` TINYINT(1),
  `_ten_goc` TEXT,
  `_co_che` TEXT,
  PRIMARY KEY (`boss_id`),
  FOREIGN KEY (`realm_id`) REFERENCES `realm`(`realm_id`),
  FOREIGN KEY (`khuon_chi_so`) REFERENCES `boss`(`boss_id`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`)
) ENGINE=InnoDB;

CREATE TABLE `boss_value` (
  `boss_id` VARCHAR(64) NOT NULL,
  `cap` INT,
  `lich` TEXT,
  `so_nguoi` TEXT,
  `phut` INT,
  `lt_cay_cung_thoi_gian` INT,
  `lt_ky_vong_dong` INT,
  `lt_ky_vong_vang` INT,
  `doc_quyen` TEXT,
  `he_so_dang` TEXT,
  `ket_luan` TEXT,
  PRIMARY KEY (`boss_id`)
) ENGINE=InnoDB;

CREATE TABLE `buff` (
  `buff_id` VARCHAR(64) NOT NULL,
  `nhom` VARCHAR(64),
  `tot_xau` VARCHAR(64),
  `tang_toi_da` INT,
  `luat_gan_lai` VARCHAR(64),
  `giai_tru_duoc` TINYINT(1),
  `qua_chet` TINYINT(1),
  `qua_offline` TINYINT(1),
  `chan_di_chuyen` TINYINT(1),
  `chan_danh_thuong` TINYINT(1),
  `chan_than_thong` TINYINT(1),
  `ngat_van_chieu` TINYINT(1),
  `len_boss` VARCHAR(64),
  `giam_dan_pvp` TINYINT(1),
  `chi_so` VARCHAR(64),
  `gioi_han_tong_bp` INT,
  `tick_ms` INT,
  `tick_loai` VARCHAR(64),
  `kieu_st` VARCHAR(64),
  `pvp_he_so_bp` INT,
  `trigger` VARCHAR(64),
  `trigger_effects` TEXT,
  `trigger_tham_so` INT,
  `icon` VARCHAR(64),
  `vfx` VARCHAR(64),
  `_ten` TEXT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`buff_id`)
) ENGINE=InnoDB;

CREATE TABLE `cai_trang_phe` (
  `ct_id` VARCHAR(64) NOT NULL,
  `_ten_b` TEXT,
  `_mau` TEXT,
  `_dau_hieu` TEXT,
  `nguon` TEXT,
  `kenh` VARCHAR(64),
  PRIMARY KEY (`ct_id`)
) ENGINE=InnoDB;

CREATE TABLE `cam_nang_trang` (
  `trang_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `noi_dung` TEXT,
  `nguon_du_lieu` TEXT,
  PRIMARY KEY (`trang_id`)
) ENGINE=InnoDB;

CREATE TABLE `chieu_khieu` (
  `khieu` INT NOT NULL,
  `dieu_kien` TEXT,
  `gia_tri` TEXT,
  `mo_ta` TEXT,
  `tran_tong_bp` INT,
  `ghep` TEXT,
  PRIMARY KEY (`khieu`)
) ENGINE=InnoDB;

CREATE TABLE `chieu_van` (
  `cv_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `hieu_ung` TEXT,
  `gia_tri_cap1_bp` INT,
  `gia_tri_cap5_bp` INT,
  `hinh_dang_ap_dung` TEXT,
  `phai_cho_phep` TEXT,
  `vfx_tham_so` TEXT,
  `pvp_he_so_bp` INT,
  `ghi_chu` TEXT,
  `he_so_quy_doi_bp` INT,
  `diem_suc_manh_bp` INT,
  PRIMARY KEY (`cv_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect` (
  `sect_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `he` VARCHAR(64),
  `kieu_danh` VARCHAR(64),
  `vu_khi` TEXT,
  `tiem_nang_chinh` VARCHAR(64),
  `chan_truyen_a` TEXT,
  `chan_truyen_b` TEXT,
  `danh_thuong_bp` INT,
  `toc_chay_bp` INT,
  PRIMARY KEY (`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `chieu_van_pvp_test` (
  `level` INT NOT NULL,
  `sect_id` VARCHAR(64) NOT NULL,
  `khong_chieu_van` VARCHAR(64),
  `them_100` VARCHAR(64),
  `them_pvp` VARCHAR(64),
  PRIMARY KEY (`level`, `sect_id`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `co_buoc2` (
  `co_id` VARCHAR(64) NOT NULL,
  `_tuyen` TEXT,
  `dat_boi` VARCHAR(64),
  `ket_buoc1` VARCHAR(64),
  `doc_boi` VARCHAR(64),
  PRIMARY KEY (`co_id`)
) ENGINE=InnoDB;

CREATE TABLE `co_giao_dich` (
  `luat_id` VARCHAR(64) NOT NULL,
  `khoa_mac_dinh` VARCHAR(64),
  `ap_cho` TEXT,
  `_mo_ta` TEXT,
  `quyet_dinh` TEXT,
  PRIMARY KEY (`luat_id`)
) ENGINE=InnoDB;

CREATE TABLE `toa_ky_sao` (
  `sao` INT NOT NULL,
  `nguyen_lieu` VARCHAR(64),
  `so_luong` INT,
  `ti_le_bp` INT,
  `chi_so_phu_them_bp` INT,
  `mo_ngoai_hinh` VARCHAR(64),
  `may_man_that_bai_bp` INT,
  PRIMARY KEY (`sao`)
) ENGINE=InnoDB;

CREATE TABLE `co_toc_bo` (
  `bo_sao_id` VARCHAR(64) NOT NULL,
  `bo` VARCHAR(64),
  `_ten` TEXT,
  `sao` INT,
  `realm_yc` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `gia_tri_bp` VARCHAR(64),
  `_dau_hieu` TEXT,
  `nguon` TEXT,
  `nguyen_lieu` TEXT,
  `_bo_phat` VARCHAR(64),
  `_bo_phat_tac_dung` TEXT,
  `_bo_phat_diem_yeu` TEXT,
  `diem_yeu_bi_dong` VARCHAR(64),
  PRIMARY KEY (`bo_sao_id`),
  FOREIGN KEY (`sao`) REFERENCES `toa_ky_sao`(`sao`)
) ENGINE=InnoDB;

CREATE TABLE `combo` (
  `combo_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `sect_dat` VARCHAR(64),
  `skill_dat` VARCHAR(64),
  `trang_thai` VARCHAR(64),
  `sect_an` VARCHAR(64),
  `skill_an` VARCHAR(64),
  `effect_thuong` VARCHAR(64),
  `gia_tri_lv1` INT,
  `gia_tri_lv10` INT,
  `tieu_hao` INT,
  `cua_so_ms` VARCHAR(64),
  `nhip_ms` VARCHAR(64),
  `thu_tu_bam` TEXT,
  `vfx_phan_ung` VARCHAR(64),
  `sfx_phan_ung` VARCHAR(64),
  `cach_day` TEXT,
  `_ten` TEXT,
  `_vi_sao_hay` TEXT,
  `loi_ich_uoc_tinh` TEXT,
  PRIMARY KEY (`combo_id`)
) ENGINE=InnoDB;

CREATE TABLE `event` (
  `event_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `kieu_lich` VARCHAR(64),
  `bat_dau` VARCHAR(64),
  `ket_thuc` VARCHAR(64),
  `ngay_doi_qua_cuoi` INT,
  `_ghi_chu` TEXT,
  `lop` INT,
  PRIMARY KEY (`event_id`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_set` (
  `set_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `pack_id` VARCHAR(64),
  `mon` VARCHAR(64),
  `buff_2` VARCHAR(64),
  `buff_3` VARCHAR(64),
  `buff_4` VARCHAR(64),
  `han` TEXT,
  PRIMARY KEY (`set_id`)
) ENGINE=InnoDB;

CREATE TABLE `content_pack` (
  `pack_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `ten` TEXT,
  `bat_dau` VARCHAR(64),
  `ket_thuc` VARCHAR(64),
  `event_id` VARCHAR(64),
  `shop_id` VARCHAR(64),
  `set_id` VARCHAR(64),
  `mon` TEXT,
  `trang_thai` VARCHAR(64),
  PRIMARY KEY (`pack_id`),
  FOREIGN KEY (`event_id`) REFERENCES `event`(`event_id`),
  FOREIGN KEY (`set_id`) REFERENCES `fashion_set`(`set_id`)
) ENGINE=InnoDB;

CREATE TABLE `cuong_hoa_bac` (
  `bac` INT NOT NULL,
  `he_so_phi_x10` INT,
  `he_so_cu_x10` INT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`bac`)
) ENGINE=InnoDB;

CREATE TABLE `item` (
  `item_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `loai` VARCHAR(64),
  `pham` INT,
  `canh_gioi_yc` INT,
  `phai_yc` VARCHAR(64),
  `stack_max` INT,
  `khoa` VARCHAR(64),
  `ban_npc` INT,
  `vut_duoc` INT,
  `kieu_han` VARCHAR(64),
  `thoi_han` INT,
  `su_kien_id` VARCHAR(64),
  `het_han_thanh` VARCHAR(64),
  `icon` VARCHAR(64),
  PRIMARY KEY (`item_id`)
) ENGINE=InnoDB;

CREATE TABLE `cosmetic` (
  `cos_id` VARCHAR(64) NOT NULL,
  `o` VARCHAR(64),
  `bac` INT,
  `nguon_loai` VARCHAR(64),
  `dieu_kien` TEXT,
  `item_id` VARCHAR(64),
  `_ten` TEXT,
  `_hinh` TEXT,
  PRIMARY KEY (`cos_id`),
  FOREIGN KEY (`bac`) REFERENCES `cuong_hoa_bac`(`bac`),
  FOREIGN KEY (`item_id`) REFERENCES `item`(`item_id`)
) ENGINE=InnoDB;

CREATE TABLE `cuong_hoa` (
  `muc` INT NOT NULL,
  `ti_le_bp` INT,
  `da_cap` INT,
  `cuc_pham_linh_thach` INT,
  `phi_x_bac_cong_1` INT,
  `that_bai` VARCHAR(64),
  `tong_tang_chi_so_pct` INT,
  PRIMARY KEY (`muc`)
) ENGINE=InnoDB;

CREATE TABLE `currency` (
  `cur_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `giao_dich` VARCHAR(64),
  `toi_da` BIGINT,
  PRIMARY KEY (`cur_id`)
) ENGINE=InnoDB;

CREATE TABLE `cutscene` (
  `cs_id` VARCHAR(64) NOT NULL,
  `map_id` VARCHAR(64),
  `do_dai_giay` INT,
  `bo_qua_duoc` INT,
  `nhan_vat` TEXT,
  `_kich_ban` TEXT,
  PRIMARY KEY (`cs_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `daily_task` (
  `task_id` VARCHAR(64) NOT NULL,
  `chuoi` VARCHAR(64),
  `dang` TEXT,
  `obj_loai` VARCHAR(64),
  `chon_doi_tuong` TEXT,
  `so_luong` INT,
  `ti_le_rut_bp` INT,
  `thuong_tu_vi_phut` INT,
  `thuong_conghien` INT,
  `thuong_lt_khoa_x_R` INT,
  `thuong_item` TEXT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`task_id`)
) ENGINE=InnoDB;

CREATE TABLE `danh_hieu` (
  `dh_id` VARCHAR(64) NOT NULL,
  `_ten_b` TEXT,
  `ten_a` VARCHAR(64),
  `bac` INT,
  `nguon_loai` VARCHAR(64),
  `dieu_kien` TEXT,
  `chi_so` VARCHAR(64),
  `han` VARCHAR(64),
  PRIMARY KEY (`dh_id`),
  FOREIGN KEY (`bac`) REFERENCES `cuong_hoa_bac`(`bac`)
) ENGINE=InnoDB;

CREATE TABLE `dao_he` (
  `dao_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `realm_mo` VARCHAR(64),
  `level_mo` INT,
  `quest_mo` VARCHAR(64),
  `sect_than` VARCHAR(64),
  `tai_nguyen` VARCHAR(64),
  `vong_lap` VARCHAR(64),
  `_ban_chat` TEXT,
  `_gameplay` TEXT,
  `_cot_truyen` TEXT,
  PRIMARY KEY (`dao_id`),
  FOREIGN KEY (`realm_mo`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `dao_cap` (
  `dao_id` VARCHAR(64) NOT NULL,
  `cap` INT NOT NULL,
  `level_yc` INT,
  `realm_yc` VARCHAR(64),
  `chi_phi` TEXT,
  `lt` INT,
  `gio_on_duong` INT,
  `diem_ngo` INT,
  `chi_so` VARCHAR(64),
  `gia_tri` INT,
  `hieu_ung` TEXT,
  `hien_thi` TEXT,
  `mo_khoa` TEXT,
  `xung_ban_kinh_o` INT,
  `xung_hoi_ms` INT,
  PRIMARY KEY (`dao_id`, `cap`),
  FOREIGN KEY (`dao_id`) REFERENCES `dao_he`(`dao_id`),
  FOREIGN KEY (`realm_yc`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `dao_lu_cap` (
  `cap` INT NOT NULL,
  `than_mat_sau_ket` INT,
  `quyen_loi` TEXT,
  PRIMARY KEY (`cap`)
) ENGINE=InnoDB;

CREATE TABLE `deco_theme` (
  `theme_id` VARCHAR(64) NOT NULL,
  `pack_id` VARCHAR(64),
  `ten` TEXT,
  `mo_ta` TEXT,
  `thoi_tiet_vfx` TEXT,
  `nhac` VARCHAR(64),
  `mau_lut` VARCHAR(64),
  `lut_file` VARCHAR(64),
  `gio_ve` INT,
  PRIMARY KEY (`theme_id`),
  FOREIGN KEY (`pack_id`) REFERENCES `content_pack`(`pack_id`)
) ENGINE=InnoDB;

CREATE TABLE `deco_prop` (
  `prop_id` VARCHAR(64) NOT NULL,
  `theme_id` VARCHAR(64),
  `loai_cho` VARCHAR(64),
  `ten` TEXT,
  `sprite` TEXT,
  `kich_thuoc` TEXT,
  `gio_ve` INT,
  `mo_ta` TEXT,
  PRIMARY KEY (`prop_id`),
  FOREIGN KEY (`theme_id`) REFERENCES `deco_theme`(`theme_id`)
) ENGINE=InnoDB;

CREATE TABLE `deco_quota` (
  `map_id` VARCHAR(64) NOT NULL,
  `loai_cho` VARCHAR(64) NOT NULL,
  `so_cho` INT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`map_id`, `loai_cho`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `dev_spec` (
  `dev_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `module` TEXT,
  `bang` TEXT,
  `may_trang_thai` TEXT,
  `goi_tin` TEXT,
  `server_quyet` TEXT,
  `client_chi` TEXT,
  `cam` TEXT,
  `test_chap_nhan` TEXT,
  `log` TEXT,
  `file_gdd` TEXT,
  PRIMARY KEY (`dev_id`)
) ENGINE=InnoDB;

CREATE TABLE `do_tinh_luat` (
  `do_tinh` INT NOT NULL,
  `trong_so` INT,
  `nhan` VARCHAR(64),
  PRIMARY KEY (`do_tinh`)
) ENGINE=InnoDB;

CREATE TABLE `doat_bao_rule` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `pet_story` (
  `pet_id` VARCHAR(64) NOT NULL,
  `_ten_goc` TEXT,
  `he` VARCHAR(64),
  `loai` VARCHAR(64),
  `realm_mo` VARCHAR(64),
  `than_thuc_can` INT,
  `nguon` VARCHAR(64),
  `nhan` VARCHAR(64),
  `_chuong` TEXT,
  `map_moi_truong` VARCHAR(64),
  `he_so_moi_truong_bp` INT,
  `thanh_no` TINYINT(1),
  `kiem_lai` TINYINT(1),
  PRIMARY KEY (`pet_id`),
  FOREIGN KEY (`realm_mo`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `dong_hanh_loi` (
  `loi_id` VARCHAR(64) NOT NULL,
  `dong_hanh` VARCHAR(64),
  `tinh_huong` VARCHAR(64),
  `_loi` TEXT,
  PRIMARY KEY (`loi_id`),
  FOREIGN KEY (`dong_hanh`) REFERENCES `pet_story`(`pet_id`)
) ENGINE=InnoDB;

CREATE TABLE `dong_phu` (
  `dong_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `o_ra` VARCHAR(64),
  `max_bac1` INT,
  `max_bac7` INT,
  `don_vi` VARCHAR(64),
  `chi_pve` INT,
  PRIMARY KEY (`dong_id`)
) ENGINE=InnoDB;

CREATE TABLE `dong_phu_cap` (
  `cap` INT NOT NULL,
  `chi_phi_lt` BIGINT,
  `yeu_hach` VARCHAR(64),
  `so_hach` INT,
  `cuc_pham_lt` INT,
  `o_linh_dien` INT,
  `cap_lo` INT,
  `cap_tu_linh` INT,
  `o_ap_trung` INT,
  `be_quan_bp` INT,
  `pha_binh_canh_bp` INT,
  `khang_loi_bp` INT,
  PRIMARY KEY (`cap`)
) ENGINE=InnoDB;

CREATE TABLE `dong_phu_luat` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `drop_map` (
  `map_id` VARCHAR(64) NOT NULL,
  `loai_quai` VARCHAR(64) NOT NULL,
  `pool_id` VARCHAR(64),
  PRIMARY KEY (`map_id`, `loai_quai`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `drop_pool` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `pool_id` VARCHAR(64),
  `item_id` VARCHAR(64),
  `ti_le_bp` INT,
  `sl_min` INT,
  `sl_max` INT,
  `dieu_kien` VARCHAR(64),
  `ghi_chu` VARCHAR(64),
  PRIMARY KEY (`_row`)
) ENGINE=InnoDB;

CREATE TABLE `econ_quai_nguy_hiem` (
  `canh_gioi` VARCHAR(255) NOT NULL,
  `he_so_sat_thuong_quai_thuong` VARCHAR(64),
  `mat_mau_rong_pct_phut_tb` VARCHAR(64),
  `mat_mau_rong_pct_phut_can_chien_max` VARCHAR(64),
  PRIMARY KEY (`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `econ_sim` (
  `arch` VARCHAR(64) NOT NULL,
  `canh_gioi` VARCHAR(255) NOT NULL,
  `so_ngay` VARCHAR(64),
  `lt_vao` VARCHAR(64),
  `ty_le_ra_vao` VARCHAR(64),
  `thuoc_pct` VARCHAR(64),
  `cuong_hoa_pct` VARCHAR(64),
  `he_dao_pct` VARCHAR(64),
  `gia_toc_pct` VARCHAR(64),
  `dong_phu_pct` VARCHAR(64),
  `khac_pct` VARCHAR(64),
  `boss_pct_vao` VARCHAR(64),
  `ton_cuoi_ngay_thu_nhap` VARCHAR(64),
  `cuong_hoa_dat` VARCHAR(64),
  `cuong_hoa_khuyen` VARCHAR(64),
  `he_dao_cap` VARCHAR(64),
  `dong_phu` VARCHAR(64),
  PRIMARY KEY (`arch`, `canh_gioi`),
  FOREIGN KEY (`canh_gioi`) REFERENCES `econ_quai_nguy_hiem`(`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `econ_sim_ngay` (
  `arch` VARCHAR(64) NOT NULL,
  `ngay` INT NOT NULL,
  `level` INT,
  `canh_gioi` VARCHAR(255),
  `vao` INT,
  `ra` INT,
  `ton` INT,
  `cuong_hoa` INT,
  `he_dao` INT,
  `dong_phu` INT,
  PRIMARY KEY (`arch`, `ngay`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`),
  FOREIGN KEY (`canh_gioi`) REFERENCES `econ_quai_nguy_hiem`(`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `econ_thuoc` (
  `canh_gioi` VARCHAR(255) NOT NULL,
  `thuoc_moi_gio` VARCHAR(64),
  `thu_nhap_gio` VARCHAR(64),
  `ty_le` VARCHAR(64),
  `ty_le_can_chien_max` VARCHAR(64),
  PRIMARY KEY (`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `econ_truoc_chinh` (
  `arch` VARCHAR(64) NOT NULL,
  `canh_gioi` VARCHAR(255) NOT NULL,
  `so_ngay` INT,
  `lt_vao` INT,
  `ty_le_ra_vao` VARCHAR(64),
  `thuoc_pct` VARCHAR(64),
  `cuong_hoa_pct` VARCHAR(64),
  `he_dao_pct` VARCHAR(64),
  `gia_toc_pct` VARCHAR(64),
  `dong_phu_pct` VARCHAR(64),
  `khac_pct` VARCHAR(64),
  `boss_pct_vao` VARCHAR(64),
  `ton_cuoi_ngay_thu_nhap` VARCHAR(64),
  `cuong_hoa_dat` INT,
  `cuong_hoa_khuyen` INT,
  `he_dao_cap` INT,
  `dong_phu` INT,
  PRIMARY KEY (`arch`, `canh_gioi`),
  FOREIGN KEY (`canh_gioi`) REFERENCES `econ_quai_nguy_hiem`(`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `econ_tune_log` (
  `vong` INT NOT NULL,
  `hs_bac1` VARCHAR(64),
  `hs_bac2` VARCHAR(64),
  `hs_bac3` VARCHAR(64),
  `hs_bac4` VARCHAR(64),
  `hs_bac5` VARCHAR(64),
  `hs_bac6` VARCHAR(64),
  `hs_bac7` VARCHAR(64),
  `ra_vao_1` VARCHAR(64),
  `ra_vao_2` VARCHAR(64),
  `ra_vao_3` VARCHAR(64),
  `ra_vao_4` VARCHAR(64),
  `ra_vao_5` VARCHAR(64),
  `ra_vao_6` VARCHAR(64),
  `ra_vao_7` VARCHAR(64),
  PRIMARY KEY (`vong`)
) ENGINE=InnoDB;

CREATE TABLE `effect` (
  `effect_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `muc_tieu` VARCHAR(64),
  `gia_tri_lv1` INT,
  `gia_tri_lv10` INT,
  `thoi_gian_lv1_ms` INT,
  `thoi_gian_lv10_ms` INT,
  `ti_le_bp` INT,
  `so_lan` INT,
  `chu_ky_ms` INT,
  `ban_kinh_x100` INT,
  `khoang_cach_x100` INT,
  `chi_so` VARCHAR(64),
  `buff_id` VARCHAR(64),
  `kieu_st` VARCHAR(64),
  `bo_qua_thu_bp` INT,
  `zone_hinh` VARCHAR(64),
  `bam_theo` TINYINT(1),
  `con` TEXT,
  `dieu_kien` VARCHAR(64),
  `dieu_kien_tham_so` VARCHAR(64),
  `tham_chieu` VARCHAR(64),
  `hoi_noi_ms` INT,
  `so_dot` INT,
  `tre_dot` INT,
  `khong_len_boss` TINYINT(1),
  `_mo_ta` TEXT,
  PRIMARY KEY (`effect_id`),
  FOREIGN KEY (`buff_id`) REFERENCES `buff`(`buff_id`)
) ENGINE=InnoDB;

CREATE TABLE `equip_base` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `bac_do` INT,
  `level_tham_chieu` INT,
  `o` VARCHAR(64),
  `ten_o` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `gia_tri_pham_trang` INT,
  PRIMARY KEY (`_row`)
) ENGINE=InnoDB;

CREATE TABLE `error_code` (
  `code` VARCHAR(64) NOT NULL,
  `nhom` VARCHAR(64),
  `vi` VARCHAR(64),
  `_ghi_chu` VARCHAR(64),
  PRIMARY KEY (`code`)
) ENGINE=InnoDB;

CREATE TABLE `event_drop` (
  `event_id` VARCHAR(64) NOT NULL,
  `item_id` VARCHAR(64) NOT NULL,
  `ti_le_bp` INT,
  `tran_ngay` INT,
  `nguon` TEXT,
  PRIMARY KEY (`event_id`, `item_id`),
  FOREIGN KEY (`event_id`) REFERENCES `event`(`event_id`),
  FOREIGN KEY (`item_id`) REFERENCES `item`(`item_id`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_cap` (
  `chi_so` VARCHAR(64) NOT NULL,
  `tran_bp` INT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`chi_so`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_collection` (
  `moc` INT NOT NULL,
  `buff` VARCHAR(64),
  `danh_hieu` TEXT,
  `cach_tinh` TEXT,
  PRIMARY KEY (`moc`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_slot` (
  `slot_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `lop_z` INT,
  `neo` TEXT,
  `hoat_anh` TEXT,
  `cach_lam` TEXT,
  `gio_ve_moi_mon` INT,
  PRIMARY KEY (`slot_id`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_piece` (
  `piece_id` VARCHAR(64) NOT NULL,
  `slot_id` VARCHAR(64),
  `gioi` VARCHAR(64),
  `sect_id` VARCHAR(64),
  `kieu_ve` VARCHAR(64),
  `goc` VARCHAR(64),
  `pack_id` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `gia_tri_bp` INT,
  `gio_ve` INT,
  `sprite` TEXT,
  `_ten` TEXT,
  `_hinh` TEXT,
  PRIMARY KEY (`piece_id`),
  FOREIGN KEY (`slot_id`) REFERENCES `fashion_slot`(`slot_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`pack_id`) REFERENCES `content_pack`(`pack_id`)
) ENGINE=InnoDB;

CREATE TABLE `fashion_roll` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `roll_id` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `trong_so_dong` INT,
  `pham` VARCHAR(64),
  `ten_pham` TEXT,
  `ti_le_pham_bp` INT,
  `gia_tri_min_bp` INT,
  `gia_tri_max_bp` INT,
  `tay_gia_tri_xu` INT,
  `doi_dong_xu` INT,
  `tien_te_tay` TEXT,
  `cong_khai` TEXT,
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`chi_so`) REFERENCES `fashion_cap`(`chi_so`)
) ENGINE=InnoDB;

CREATE TABLE `feel` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` VARCHAR(64),
  `don_vi` VARCHAR(64),
  `ghi_chu` VARCHAR(64),
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `gia_toc_cap` (
  `cap` INT NOT NULL,
  `cho_theo_cap` INT,
  `tv_toi_thieu` INT,
  `diem_xay_dung` INT,
  `chi_phi_lt` BIGINT,
  `realm_toa_tran` VARCHAR(64),
  `so_toa_tran` INT,
  `_mo_them` TEXT,
  PRIMARY KEY (`cap`),
  FOREIGN KEY (`realm_toa_tran`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `gia_toc_kynang` (
  `kn_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `chi_so` VARCHAR(64),
  `moi_cap_bp` INT,
  `he_so_tran` INT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`kn_id`)
) ENGINE=InnoDB;

CREATE TABLE `gift_code_loai` (
  `loai` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `luot_moi_tk` INT,
  `han_ngay` INT,
  `tran_gio_thu_nhap` INT,
  `qua_mau` VARCHAR(64),
  `khi_nao` VARCHAR(255),
  PRIMARY KEY (`loai`)
) ENGINE=InnoDB;

CREATE TABLE `gift_code_luat` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `han_su_dung` (
  `han_id` VARCHAR(64) NOT NULL,
  `so_ngay` INT,
  `ti_le_gia_bp` INT,
  `cach_nhan` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`han_id`)
) ENGINE=InnoDB;

CREATE TABLE `hieu_ung_ngoai_hinh` (
  `hu_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `dieu_kien` VARCHAR(64),
  `o_gan` VARCHAR(64),
  `vfx_id` VARCHAR(64),
  `uu_tien` INT,
  `lop` INT,
  `_ghi_chu` VARCHAR(64),
  PRIMARY KEY (`hu_id`)
) ENGINE=InnoDB;

CREATE TABLE `item_effect` (
  `item_id` VARCHAR(64) NOT NULL,
  `effects` VARCHAR(64),
  `hoi_chieu_ms` INT,
  `nhom_hoi_chieu` VARCHAR(64),
  PRIMARY KEY (`item_id`)
) ENGINE=InnoDB;

CREATE TABLE `item_source` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `item_id` VARCHAR(64),
  `loai_nguon` VARCHAR(64),
  `ma_nguon` VARCHAR(64),
  `chi_tiet` TEXT,
  PRIMARY KEY (`_row`)
) ENGINE=InnoDB;

CREATE TABLE `item_use` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `item_id` VARCHAR(64),
  `loai_dung` VARCHAR(64),
  `ma_dich` VARCHAR(64),
  `chi_tiet` TEXT,
  PRIMARY KEY (`_row`)
) ENGINE=InnoDB;

CREATE TABLE `ket_dan_pham` (
  `pham` INT NOT NULL,
  `hp_con_pct_min` VARCHAR(64),
  `thuong_hp_bp` INT,
  `thien_tuong_id` VARCHAR(64),
  `thong_bao_server` INT,
  `tay_dan` TEXT,
  PRIMARY KEY (`pham`)
) ENGINE=InnoDB;

CREATE TABLE `kiem_cheo` (
  `kc_id` VARCHAR(64) NOT NULL,
  `nhom` TEXT,
  `khang_dinh` TEXT,
  `cach_kiem` TEXT,
  `file` TEXT,
  `ai` TEXT,
  PRIMARY KEY (`kc_id`)
) ENGINE=InnoDB;

CREATE TABLE `kiep_sim` (
  `den_realm` VARCHAR(64) NOT NULL,
  `canh_gioi` VARCHAR(255),
  `k_R_bp` VARCHAR(64),
  `tam_ma_hs_bp` VARCHAR(64),
  `co_chuan_bi` VARCHAR(64),
  `khong_chuan_bi` VARCHAR(64),
  `qua_set_co_chuan_bi` VARCHAR(64),
  `thang_tam_ma_khi_qua_set` VARCHAR(64),
  `co_chuan_bi_KIM` VARCHAR(64),
  `co_chuan_bi_THO` VARCHAR(64),
  `co_chuan_bi_HOA` VARCHAR(64),
  `co_chuan_bi_THUY` VARCHAR(64),
  `co_chuan_bi_MOC` VARCHAR(64),
  `hp_con_tb_pct` VARCHAR(64),
  `pham_1_pct` VARCHAR(64),
  `pham_2_pct` VARCHAR(64),
  `pham_3_pct` VARCHAR(64),
  `pham_4_pct` VARCHAR(64),
  `pham_5_pct` VARCHAR(64),
  `pham_6_pct` VARCHAR(64),
  `pham_7_pct` VARCHAR(64),
  `pham_8_pct` VARCHAR(64),
  `pham_9_pct` VARCHAR(64),
  PRIMARY KEY (`den_realm`),
  FOREIGN KEY (`canh_gioi`) REFERENCES `econ_quai_nguy_hiem`(`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `kiep_tune_log` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `den_realm` VARCHAR(64),
  `buoc` VARCHAR(64),
  `vong` INT,
  `k_bp` INT,
  `qua_set_co_chuan_bi` VARCHAR(64),
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`den_realm`) REFERENCES `kiep_sim`(`den_realm`),
  FOREIGN KEY (`vong`) REFERENCES `econ_tune_log`(`vong`)
) ENGINE=InnoDB;

CREATE TABLE `level_exp` (
  `level` INT NOT NULL,
  `realm_id` VARCHAR(64),
  `realm_name` VARCHAR(64),
  `tang` INT,
  `tu_vi_can` INT,
  `tu_vi_tich_luy` INT,
  `tu_vi_moi_gio_qd` INT,
  `gio_qd_du_kien` VARCHAR(64),
  `ngay_tich_luy_du_kien` VARCHAR(64),
  PRIMARY KEY (`level`),
  FOREIGN KEY (`realm_id`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `lich_ngay` (
  `ngay` VARCHAR(64) NOT NULL,
  `gio` VARCHAR(64) NOT NULL,
  `phut` INT,
  `act_id` VARCHAR(64),
  `quy_mo` VARCHAR(64),
  `uoc_ccu_bp` INT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`ngay`, `gio`),
  FOREIGN KEY (`act_id`) REFERENCES `activity`(`act_id`)
) ENGINE=InnoDB;

CREATE TABLE `linh_van` (
  `van_id` VARCHAR(64) NOT NULL,
  `he` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `cap` INT,
  `gia_tri` VARCHAR(64),
  PRIMARY KEY (`van_id`)
) ENGINE=InnoDB;

CREATE TABLE `lop_asset` (
  `asset_id` VARCHAR(64) NOT NULL,
  `lop` INT,
  `realm` VARCHAR(64),
  `phai` VARCHAR(64),
  `frame_uoc` INT,
  PRIMARY KEY (`asset_id`)
) ENGINE=InnoDB;

CREATE TABLE `lop_noi_dung` (
  `doi_tuong_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `realm` VARCHAR(64),
  `lop` INT,
  PRIMARY KEY (`doi_tuong_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_brief` (
  `map_id` VARCHAR(64) NOT NULL,
  `so_tang` INT,
  `dia_hinh` TEXT,
  `tang_0` TEXT,
  `tang_1` TEXT,
  `tang_2` TEXT,
  `tang_3` TEXT,
  `so_dao` INT,
  `so_loi_noi_tang` INT,
  `linh_mach_tang` INT,
  `khu_theo_tang` TEXT,
  `thu_linh` TEXT,
  `thu_linh_tang` INT,
  `tileset_pixellab` TEXT,
  `_ten` TEXT,
  PRIMARY KEY (`map_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_duong` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `map_id` VARCHAR(64),
  `duong_id` VARCHAR(64),
  `thu_tu` INT,
  `x` INT,
  `y` INT,
  `tang` INT,
  `_ghi_chu` VARCHAR(64),
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_gate` (
  `gate_id` VARCHAR(64) NOT NULL,
  `map_a` VARCHAR(64),
  `x_a` INT,
  `y_a` INT,
  `huong_a` VARCHAR(64),
  `map_b` VARCHAR(64),
  `x_b` INT,
  `y_b` INT,
  `huong_b` VARCHAR(64),
  `kieu` VARCHAR(64),
  `level_mo` INT,
  `hai_chieu` TINYINT(1),
  `_ghi_chu` TEXT,
  PRIMARY KEY (`gate_id`),
  FOREIGN KEY (`map_a`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`map_b`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_luat` (
  `map_id` VARCHAR(64) NOT NULL,
  `vung` VARCHAR(64),
  `pk_tu_level` INT,
  `tinh_sat_khi` INT,
  `chet_roi_tui_bp` INT,
  `he_so_tu_vi_bp` INT,
  `he_so_roi_bp` INT,
  `_ghi_chu` VARCHAR(64),
  PRIMARY KEY (`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_thong_so_lop1` (
  `map_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `goc` VARCHAR(255),
  `tileset` VARCHAR(64),
  `mau_chu_dao` VARCHAR(64),
  `lop_phu` VARCHAR(64),
  `landmark` VARCHAR(255),
  `tile_can_ve` VARCHAR(255),
  `khong_khi` VARCHAR(64),
  PRIMARY KEY (`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `map_thong_so_lop2` (
  `map_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `goc` VARCHAR(255),
  `tileset` VARCHAR(64),
  `mau_chu_dao` VARCHAR(64),
  `lop_phu` VARCHAR(64),
  `landmark` VARCHAR(255),
  `tile_can_ve` VARCHAR(64),
  `khong_khi` VARCHAR(64),
  PRIMARY KEY (`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `material` (
  `mat_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `map_id` VARCHAR(64),
  PRIMARY KEY (`mat_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `mob` (
  `mob_id` VARCHAR(64) NOT NULL,
  `map_id` VARCHAR(64),
  `level` INT,
  `he` VARCHAR(64),
  `ai_profile` VARCHAR(64),
  `hp` BIGINT,
  `cong` INT,
  `thu` INT,
  `tu_vi` BIGINT,
  `lt_tb` INT,
  `da_cap` INT,
  `ky_nang` TEXT,
  `kich_thuoc_bp` INT,
  `_ten` TEXT,
  `_ngoai_hinh` TEXT,
  PRIMARY KEY (`mob_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`),
  FOREIGN KEY (`ai_profile`) REFERENCES `ai_profile`(`ai_id`)
) ENGINE=InnoDB;

CREATE TABLE `mob_rank` (
  `rank` VARCHAR(64) NOT NULL,
  `hp_bp` INT,
  `cong_bp` INT,
  `thu_bp` INT,
  `tu_vi_bp` INT,
  `kich_thuoc_bp` INT,
  `so_con_moi_map` INT,
  `hoi_sinh_ms` INT,
  `ky_nang_them` TEXT,
  `bao_ca_map` TINYINT(1),
  `vien_mau` VARCHAR(64),
  `khong_che` VARCHAR(64),
  PRIMARY KEY (`rank`)
) ENGINE=InnoDB;

CREATE TABLE `mob_skill` (
  `mskill_id` VARCHAR(64) NOT NULL,
  `hinh_dang` VARCHAR(64),
  `tam_x100` INT,
  `rong_x100` INT,
  `ban_kinh_x100` INT,
  `goc_do` INT,
  `so_diem` INT,
  `canh_bao_ms` INT,
  `cd_ms` INT,
  `effects` TEXT,
  `vfx` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`mskill_id`)
) ENGINE=InnoDB;

CREATE TABLE `nghe_bac` (
  `bac` INT NOT NULL,
  `kinh_nghiem_can` INT,
  `realm_mo` VARCHAR(64),
  `_ten` TEXT,
  `can_thi` INT,
  PRIMARY KEY (`bac`),
  FOREIGN KEY (`realm_mo`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `quest` (
  `quest_id` VARCHAR(64) NOT NULL,
  `chuoi` VARCHAR(64),
  `thu_tu` INT,
  `level_yc` INT,
  `quest_truoc` VARCHAR(64),
  `npc_nhan` VARCHAR(64),
  `npc_tra` VARCHAR(64),
  `tu_dong_nhan_tiep` TINYINT(1),
  `_ten` TEXT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`quest_id`)
) ENGINE=InnoDB;

CREATE TABLE `npc` (
  `npc_id` VARCHAR(64) NOT NULL,
  `map_id` VARCHAR(64),
  `x` INT,
  `y` INT,
  `huong` VARCHAR(64),
  `sect_id` VARCHAR(64),
  `vai_tro` VARCHAR(64),
  `chuc_nang` TEXT,
  `tham_chieu` VARCHAR(255),
  `hien_khi_quest` VARCHAR(64),
  `_ten` TEXT,
  `_ngoai_hinh` TEXT,
  PRIMARY KEY (`npc_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`hien_khi_quest`) REFERENCES `quest`(`quest_id`)
) ENGINE=InnoDB;

CREATE TABLE `npc_dialogue` (
  `npc_id` VARCHAR(64) NOT NULL,
  `ten` VARCHAR(64),
  `cau_1` VARCHAR(255),
  `cau_2` VARCHAR(255),
  `cau_3` VARCHAR(64),
  PRIMARY KEY (`npc_id`)
) ENGINE=InnoDB;

CREATE TABLE `outfit` (
  `outfit_id` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64),
  `bac` VARCHAR(64),
  `level_mo` VARCHAR(64),
  `dieu_kien` VARCHAR(64),
  `kieu_ve` VARCHAR(64),
  `goc` VARCHAR(64),
  `can_truoc` VARCHAR(64),
  `sprite_nam` VARCHAR(64),
  `sprite_nu` VARCHAR(64),
  `gio_ve` VARCHAR(64),
  `trang_thai_art` VARCHAR(64),
  `du_phong` VARCHAR(64),
  `giai_doan` INT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`outfit_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `pha_chuong` (
  `realm_id` VARCHAR(64) NOT NULL,
  `dan` VARCHAR(64),
  `ti_le_3_4_bp` INT,
  `ti_le_6_7_bp` INT,
  `tich_luy_moi_lan_bp` INT,
  `tich_luy_max_bp` INT,
  `giu_thanh_khi_that_bai_bp` INT,
  PRIMARY KEY (`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `pham_tam` (
  `dong_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `don_vi` VARCHAR(64),
  `min` INT,
  `max` INT,
  `so_dong` INT,
  `tay_khi` VARCHAR(64),
  `khoa_khi` VARCHAR(64),
  PRIMARY KEY (`dong_id`),
  FOREIGN KEY (`tay_khi`) REFERENCES `realm`(`realm_id`),
  FOREIGN KEY (`khoa_khi`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `ten_rieng` (
  `ten_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `_ten_goc` TEXT,
  `_ten_b` TEXT,
  `_ten_a` TEXT,
  `_lien_ket` TEXT,
  PRIMARY KEY (`ten_id`)
) ENGINE=InnoDB;

CREATE TABLE `phap_bao` (
  `pb_id` VARCHAR(64) NOT NULL,
  `bac_id` VARCHAR(64),
  `ten_id` VARCHAR(64),
  `_ten_goc` TEXT,
  `loai` VARCHAR(64),
  `realm_co` VARCHAR(64),
  `nguon` VARCHAR(64),
  `ban_menh_duoc` TINYINT(1),
  `nhanh_hop` VARCHAR(64),
  `_chuong` TEXT,
  `kiem_lai` TINYINT(1),
  PRIMARY KEY (`pb_id`),
  FOREIGN KEY (`ten_id`) REFERENCES `ten_rieng`(`ten_id`),
  FOREIGN KEY (`realm_co`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `phap_bao_bac` (
  `bac_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `realm_mo` VARCHAR(64),
  `so_chieu` INT,
  `khi_linh` TINYINT(1),
  `co_dong_buoc2` TINYINT(1),
  `pham` VARCHAR(64) NOT NULL,
  `he_so_bp` INT,
  `nang_cap` VARCHAR(64),
  PRIMARY KEY (`bac_id`, `pham`),
  FOREIGN KEY (`realm_mo`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `playtest_doatbao` (
  `arch` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64) NOT NULL,
  `phien` VARCHAR(64),
  `ti_le_rut` VARCHAR(64),
  `tan_hon` VARCHAR(64),
  `chieu_van` VARCHAR(64),
  `lt_moi_phien` VARCHAR(64),
  `lt_moi_gio_quy_doi` VARCHAR(64),
  `gap_cay_cung_thoi_gian` VARCHAR(64),
  PRIMARY KEY (`arch`, `sect_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `playtest_kiep` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `arch` VARCHAR(64),
  `sect_id` VARCHAR(64),
  `den` TEXT,
  `so_lan` INT,
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `playtest_kinhte` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `arch` VARCHAR(64),
  `sect_id` VARCHAR(64),
  `canh_gioi` VARCHAR(255),
  `so_ngay` INT,
  `tieu_tren_kiem` VARCHAR(64),
  `thuoc_pct` VARCHAR(64),
  `cuong_hoa_pct` VARCHAR(64),
  `tinh_luyen_pct` VARCHAR(64),
  `tay_dp_pct` VARCHAR(64),
  `ton_cuoi_ngay_thu_nhap` VARCHAR(64),
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`canh_gioi`) REFERENCES `econ_quai_nguy_hiem`(`canh_gioi`)
) ENGINE=InnoDB;

CREATE TABLE `playtest_moc` (
  `arch` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64) NOT NULL,
  `ngay_R1` VARCHAR(64),
  `ngay_R2` VARCHAR(64),
  `ngay_R3` VARCHAR(64),
  `ngay_R4` VARCHAR(64),
  `ngay_R5` VARCHAR(64),
  `ngay_R6` VARCHAR(64),
  `ngay_R7` VARCHAR(64),
  `level_ngay_30` VARCHAR(64),
  `level_ngay_90` VARCHAR(64),
  `tong_lan_do_kiep` VARCHAR(64),
  `lan_truot` VARCHAR(64),
  `ngay_lv63` VARCHAR(64),
  `sao_tinh_luyen_260` VARCHAR(64),
  `luot_tay_260` VARCHAR(64),
  PRIMARY KEY (`arch`, `sect_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `playtest_sukien` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `arch` VARCHAR(64),
  `sect_id` VARCHAR(64),
  `pack_id` VARCHAR(64),
  `ngay_tham_gia` VARCHAR(64),
  `xu_con` VARCHAR(64),
  `ban_3_ngay_tich` VARCHAR(64),
  `mat_na_pham` TEXT,
  `lan_tay` VARCHAR(64),
  `ngay_dat_pham_muon` TEXT,
  `trang_phuc` TEXT,
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`pack_id`) REFERENCES `content_pack`(`pack_id`)
) ENGINE=InnoDB;

CREATE TABLE `pvp_balance_log` (
  `vong` VARCHAR(64) NOT NULL,
  `KIM_heso` VARCHAR(64),
  `THO_heso` VARCHAR(64),
  `HOA_heso` VARCHAR(64),
  `THUY_heso` VARCHAR(64),
  `MOC_heso` VARCHAR(64),
  `KIM_thang` VARCHAR(64),
  `THO_thang` VARCHAR(64),
  `HOA_thang` VARCHAR(64),
  `THUY_thang` VARCHAR(64),
  `MOC_thang` VARCHAR(64),
  PRIMARY KEY (`vong`)
) ENGINE=InnoDB;

CREATE TABLE `pvp_he_so` (
  `sect_id` VARCHAR(64) NOT NULL,
  `level` INT NOT NULL,
  `he_so_bp` INT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`sect_id`, `level`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`)
) ENGINE=InnoDB;

CREATE TABLE `pvp_matrix` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `level` INT,
  `sect_a` VARCHAR(64),
  `sect_b` VARCHAR(64),
  `ti_le_thang_a` VARCHAR(64),
  `giay_tb` VARCHAR(64),
  `quan_he` VARCHAR(64),
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`)
) ENGINE=InnoDB;

CREATE TABLE `quest_objective` (
  `quest_id` VARCHAR(64) NOT NULL,
  `stt` INT NOT NULL,
  `loai` VARCHAR(64),
  `doi_tuong` VARCHAR(64),
  `so_luong` INT,
  `map_id` VARCHAR(64),
  `x` INT,
  `y` INT,
  `ti_le_roi_bp` INT,
  `_mo_ta` TEXT,
  PRIMARY KEY (`quest_id`, `stt`),
  FOREIGN KEY (`quest_id`) REFERENCES `quest`(`quest_id`)
) ENGINE=InnoDB;

CREATE TABLE `quest_reward` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `quest_id` VARCHAR(64),
  `loai` VARCHAR(64),
  `ma` VARCHAR(64),
  `so_luong` BIGINT,
  `tham_so` VARCHAR(64),
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`quest_id`) REFERENCES `quest`(`quest_id`)
) ENGINE=InnoDB;

CREATE TABLE `realm_buoc2` (
  `realm_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `R` INT,
  `level_tu` INT,
  `level_den` INT,
  `dong` TINYINT(1),
  `kiem_lai` TINYINT(1),
  `_ghi_chu` TEXT,
  PRIMARY KEY (`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `realm_quyen_loi` (
  `realm_id` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `gio_choi_uoc` TEXT,
  `mo_map` TEXT,
  `mo_he` TEXT,
  `mo_tinh_nang` TEXT,
  `mo_hoat_dong` TEXT,
  `chuc_vi_tong` TEXT,
  `ngoai_hinh` TEXT,
  `dong_doi` TEXT,
  `muc_tieu_ngan` TEXT,
  `muc_tieu_dai` TEXT,
  PRIMARY KEY (`realm_id`),
  FOREIGN KEY (`realm_id`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `recipe` (
  `recipe_id` VARCHAR(64) NOT NULL,
  `nghe` VARCHAR(64),
  `thanh_pham` VARCHAR(64),
  `so_luong` INT,
  `nguyen_lieu` TEXT,
  `cap_nghe` INT,
  `ti_le_goc_bp` INT,
  `tinh_luc` INT,
  `kinh_nghiem` INT,
  PRIMARY KEY (`recipe_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect_balance_log` (
  `vong` INT NOT NULL,
  `sai_lech_lon_nhat` VARCHAR(64),
  `KIM_st` VARCHAR(64),
  `KIM_aoe` VARCHAR(64),
  `THO_st` VARCHAR(64),
  `THO_aoe` VARCHAR(64),
  `HOA_st` VARCHAR(64),
  `HOA_aoe` VARCHAR(64),
  `THUY_st` VARCHAR(64),
  `THUY_aoe` VARCHAR(64),
  `MOC_st` VARCHAR(64),
  `MOC_aoe` VARCHAR(64),
  PRIMARY KEY (`vong`)
) ENGINE=InnoDB;

CREATE TABLE `sect_identity` (
  `sect_id` VARCHAR(64) NOT NULL,
  `muc_tieu_don` VARCHAR(64),
  `muc_tieu_don_quai` VARCHAR(64),
  `muc_tieu_song` VARCHAR(64),
  `muc_tieu_khong` VARCHAR(64),
  `muc_tieu_ho_tro` VARCHAR(64),
  `mo_phong_don` VARCHAR(64),
  `mo_phong_don_quai` VARCHAR(64),
  `mo_phong_song` VARCHAR(64),
  `mo_phong_khong` VARCHAR(64),
  `mo_phong_ho_tro` VARCHAR(64),
  `dps_boss_tb` VARCHAR(64),
  `quai_moi_phut_tb` VARCHAR(64),
  `mat_mau_pct_phut` VARCHAR(64),
  `he_so_don` VARCHAR(64),
  `he_so_dien_rong` VARCHAR(64),
  PRIMARY KEY (`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect_profile` (
  `sect_id` VARCHAR(64) NOT NULL,
  `map_id` VARCHAR(64),
  `vi_tri` TEXT,
  `to_su` TEXT,
  `nam_lap` INT,
  `triet_ly` TEXT,
  `dao_than` VARCHAR(64),
  `dao_dia` TEXT,
  `hau_mon` VARCHAR(64),
  `ho_son_thu` TEXT,
  `mau` TEXT,
  `kien_truc` TEXT,
  `am_nhac` TEXT,
  `bi_mat` TEXT,
  `vai_cot_truyen` TEXT,
  `nhap_mon` TEXT,
  PRIMARY KEY (`sect_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`hau_mon`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect_rank` (
  `rank_id` VARCHAR(64) NOT NULL,
  `level_yc` INT,
  `dieu_kien` TEXT,
  `quyen_loi` TEXT,
  `hien_thi` TEXT,
  `_ten` TEXT,
  PRIMARY KEY (`rank_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect_relation` (
  `sect_a` VARCHAR(64) NOT NULL,
  `sect_b` VARCHAR(64) NOT NULL,
  `quan_he` VARCHAR(64),
  `hieu_ung` TEXT,
  `_lore` TEXT,
  PRIMARY KEY (`sect_a`, `sect_b`),
  FOREIGN KEY (`sect_a`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`sect_b`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `sect_zone` (
  `zone_id` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64),
  `map_id` VARCHAR(64),
  `ma_khu` VARCHAR(64),
  `tang` INT,
  `x` INT,
  `y` INT,
  `w` INT,
  `h` INT,
  `rank_yc` VARCHAR(64),
  `khach` TINYINT(1),
  `co_che` TEXT,
  `_ten` TEXT,
  `_tong` TEXT,
  PRIMARY KEY (`zone_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `seed` (
  `seed_id` VARCHAR(64) NOT NULL,
  `herb_id` VARCHAR(64),
  `realm` VARCHAR(64),
  `phut_lon` INT,
  `thu_min` INT,
  `thu_max` INT,
  `_nguon` TEXT,
  PRIMARY KEY (`seed_id`),
  FOREIGN KEY (`seed_id`) REFERENCES `item`(`item_id`),
  FOREIGN KEY (`realm`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `shop` (
  `_row` INT NOT NULL AUTO_INCREMENT,
  `shop_id` VARCHAR(64),
  `item_id` VARCHAR(64),
  `gia` INT,
  `tien_te` VARCHAR(64),
  `canh_gioi_yc` INT,
  `gioi_han` VARCHAR(64),
  `so_luong_gioi_han` INT,
  `mo_tu` VARCHAR(64),
  `den` VARCHAR(64),
  `han_ngay` INT,
  PRIMARY KEY (`_row`),
  FOREIGN KEY (`item_id`) REFERENCES `item`(`item_id`)
) ENGINE=InnoDB;

CREATE TABLE `skill` (
  `skill_id` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64),
  `o` VARCHAR(64),
  `loai` VARCHAR(64),
  `mo_level` INT,
  `chan_truyen` VARCHAR(64),
  `hinh_dang` VARCHAR(64),
  `chon` VARCHAR(64),
  `tam_x100` INT,
  `rong_x100` INT,
  `ban_kinh_x100` INT,
  `goc_do` INT,
  `so_vung` INT,
  `xuyen` TINYINT(1),
  `huong_luot` VARCHAR(64),
  `linh_luc_bp` INT,
  `cd_ms` INT,
  `van_chieu_ms` INT,
  `frame_trung` INT,
  `effects` TEXT,
  `effects_bi_dong` TEXT,
  `vfx` VARCHAR(64),
  `sfx_cast` VARCHAR(64),
  `sfx_hit` VARCHAR(64),
  `icon` VARCHAR(64),
  `_ten` TEXT,
  `hoc_phi_conghien` INT,
  PRIMARY KEY (`skill_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `skill_dao` (
  `skill_id` VARCHAR(64) NOT NULL,
  `sect_id` VARCHAR(64),
  `y_canh_cap` INT,
  `bien_hoa` TEXT,
  `vfx_moi` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`skill_id`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`)
) ENGINE=InnoDB;

CREATE TABLE `spawn` (
  `map_id` VARCHAR(64) NOT NULL,
  `khu` VARCHAR(64) NOT NULL,
  `tam_x` INT,
  `tam_y` INT,
  `ban_kinh` INT,
  `mob_id` VARCHAR(64),
  `so_con` INT,
  `hoi_sinh_giay` INT,
  `tang` INT,
  PRIMARY KEY (`map_id`, `khu`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`),
  FOREIGN KEY (`mob_id`) REFERENCES `mob`(`mob_id`)
) ENGINE=InnoDB;

CREATE TABLE `story_arc` (
  `chuong` INT NOT NULL,
  `realm_id` VARCHAR(64),
  `ten` TEXT,
  `boi_canh` TEXT,
  `xung_dot` TEXT,
  `dao_mo` VARCHAR(64),
  `he_lo` TEXT,
  `boss_chuong` VARCHAR(64),
  `quest_mo` VARCHAR(64),
  `quest_ket` VARCHAR(64),
  `tong_vai_tro` TEXT,
  PRIMARY KEY (`chuong`),
  FOREIGN KEY (`realm_id`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `su_kien_xu` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `summon` (
  `summon_id` VARCHAR(64) NOT NULL,
  `ke_thua_lv1_bp` INT,
  `ke_thua_lv10_bp` INT,
  `so_luong` INT,
  `khieu_khich` TINYINT(1),
  `biet_danh` TINYINT(1),
  `ai_profile` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`summon_id`),
  FOREIGN KEY (`ai_profile`) REFERENCES `ai_profile`(`ai_id`)
) ENGINE=InnoDB;

CREATE TABLE `tam_ma_phai` (
  `sect_id` VARCHAR(64) NOT NULL,
  `den_realm` VARCHAR(64) NOT NULL,
  `he_so_bong_bp` VARCHAR(64),
  `ghi_chu` TEXT,
  PRIMARY KEY (`sect_id`, `den_realm`),
  FOREIGN KEY (`sect_id`) REFERENCES `sect`(`sect_id`),
  FOREIGN KEY (`den_realm`) REFERENCES `kiep_sim`(`den_realm`)
) ENGINE=InnoDB;

CREATE TABLE `tan_hon` (
  `tan_hon_id` VARCHAR(64) NOT NULL,
  `vai` VARCHAR(64),
  `realm_tu` VARCHAR(64),
  `realm_den` VARCHAR(64),
  `bay` TINYINT(1),
  `nut_cam_nang` TINYINT(1),
  PRIMARY KEY (`tan_hon_id`),
  FOREIGN KEY (`realm_tu`) REFERENCES `realm`(`realm_id`),
  FOREIGN KEY (`realm_den`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `tan_hon_loi` (
  `loi_id` VARCHAR(64) NOT NULL,
  `tan_hon_id` VARCHAR(64),
  `moc` VARCHAR(64),
  `_loi` TEXT,
  `trang_cam_nang` VARCHAR(64),
  PRIMARY KEY (`loi_id`),
  FOREIGN KEY (`tan_hon_id`) REFERENCES `tan_hon`(`tan_hon_id`),
  FOREIGN KEY (`trang_cam_nang`) REFERENCES `cam_nang_trang`(`trang_id`)
) ENGINE=InnoDB;

CREATE TABLE `team_sim` (
  `level` INT NOT NULL,
  `doi` VARCHAR(255) NOT NULL,
  `dps_boss` VARCHAR(64),
  `song_tuong_doi` VARCHAR(64),
  `dap_quai_phut` VARCHAR(64),
  PRIMARY KEY (`level`, `doi`),
  FOREIGN KEY (`level`) REFERENCES `base_stats`(`level`)
) ENGINE=InnoDB;

CREATE TABLE `text` (
  `key` VARCHAR(64) NOT NULL,
  `vi` TEXT,
  PRIMARY KEY (`key`)
) ENGINE=InnoDB;

CREATE TABLE `thien_kiep` (
  `den_realm` VARCHAR(64) NOT NULL,
  `dan_do_kiep` VARCHAR(64),
  `k_R_bp` INT,
  `g_R_bp` INT,
  `so_dot` INT,
  `giay_chon_the` INT,
  `he_so_hp_chuan` VARCHAR(64),
  `tam_ma` INT,
  `tam_ma_hs_bp` INT,
  `tam_ma_giay` INT,
  PRIMARY KEY (`den_realm`)
) ENGINE=InnoDB;

CREATE TABLE `thien_kiep_the` (
  `the_id` VARCHAR(64) NOT NULL,
  `loai` VARCHAR(64),
  `hiem` TINYINT(1),
  `trong_so` INT,
  `gioi_han_loai` VARCHAR(64),
  `gioi_han_so` INT,
  `can_ho_phap` TINYINT(1),
  `cam_o_dot` TEXT,
  `effects` TEXT,
  `icon` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`the_id`)
) ENGINE=InnoDB;

CREATE TABLE `thuat_dao` (
  `thuat_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `vai` VARCHAR(64),
  `bang_mau` VARCHAR(64),
  `hat_ban_nguyen_buoc2` VARCHAR(64),
  `_chuong` TEXT,
  `realm_mo` VARCHAR(64),
  `he_so_bp` INT,
  PRIMARY KEY (`thuat_id`),
  FOREIGN KEY (`realm_mo`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

CREATE TABLE `tinh_luyen` (
  `cap` INT NOT NULL,
  `ti_le_bp` VARCHAR(64),
  `that_bai` VARCHAR(64),
  `stn_tinhluyen` INT,
  `gio_thu_nhap_moi_lan` VARCHAR(64),
  `tang_gia_tri_bp` INT,
  `ky_vong_gio` VARCHAR(64),
  PRIMARY KEY (`cap`)
) ENGINE=InnoDB;

CREATE TABLE `tinh_luyen_luat` (
  `khoa` VARCHAR(64) NOT NULL,
  `gia_tri` TEXT,
  `ghi_chu` TEXT,
  PRIMARY KEY (`khoa`)
) ENGINE=InnoDB;

CREATE TABLE `toa_ky_v11` (
  `mount_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `loai` VARCHAR(64),
  `he` VARCHAR(64),
  `realm_mo` VARCHAR(64),
  `nguon` TEXT,
  `sao_toi_da` INT,
  `hinh_thai` VARCHAR(64),
  `nguon_tag` VARCHAR(64),
  `_ghi_chu` TEXT,
  PRIMARY KEY (`mount_id`)
) ENGINE=InnoDB;

CREATE TABLE `ton_tai` (
  `ma` VARCHAR(64) NOT NULL,
  `nhom` VARCHAR(64),
  `ten` TEXT,
  `q1_hinh_hai` TEXT,
  `q2_xuat_hien` TEXT,
  `q3_cach_co` TEXT,
  `q4_dieu_kien` TEXT,
  `q5_cach_dung` TEXT,
  `q6_tac_dung` TEXT,
  `q7_muc_dich` TEXT,
  `vong_lap` VARCHAR(64),
  `q8_vong_doi` TEXT,
  `q9_lien_ket` TEXT,
  `q10_gap_lan_dau` TEXT,
  `q11_gia_tri_lau_dai` TEXT,
  `q12_choi_cung` VARCHAR(64),
  `art_id` VARCHAR(64),
  `dev_id` VARCHAR(64),
  `level_gap` INT,
  `trang_thai` VARCHAR(64),
  `ghi_chu` TEXT,
  PRIMARY KEY (`ma`),
  FOREIGN KEY (`art_id`) REFERENCES `art_spec`(`art_id`),
  FOREIGN KEY (`dev_id`) REFERENCES `dev_spec`(`dev_id`)
) ENGINE=InnoDB;

CREATE TABLE `trang_bi_thu` (
  `tbt_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `o` VARCHAR(64),
  `bac` INT,
  `realm_yc` VARCHAR(64),
  `chi_so` VARCHAR(64),
  `gia_tri_bp` INT,
  `nguon` TEXT,
  `giao_dich` VARCHAR(64),
  PRIMARY KEY (`tbt_id`),
  FOREIGN KEY (`bac`) REFERENCES `cuong_hoa_bac`(`bac`)
) ENGINE=InnoDB;

CREATE TABLE `tu_dao` (
  `ma` VARCHAR(64) NOT NULL,
  `ten` TEXT,
  `he_so_tu_vi_bp` INT,
  `he_so_cung_canh_bp` INT,
  `dot_kiep_them` INT,
  `loi_phat_moi_phut_bp` INT,
  `than_thong_effects` TEXT,
  `than_thong_mo_level` INT,
  `than_thong_vfx` VARCHAR(64),
  `_mo_ta` TEXT,
  PRIMARY KEY (`ma`)
) ENGINE=InnoDB;

CREATE TABLE `tutorial_step` (
  `step_id` VARCHAR(64) NOT NULL,
  `quest_id` VARCHAR(64),
  `stt` INT,
  `kich_hoat` VARCHAR(64),
  `hanh_dong` VARCHAR(64),
  `muc_tieu_ui` VARCHAR(64),
  `text_key` VARCHAR(64),
  `ket_thuc` VARCHAR(64),
  `timeout_ms` INT,
  PRIMARY KEY (`step_id`),
  FOREIGN KEY (`quest_id`) REFERENCES `quest`(`quest_id`),
  FOREIGN KEY (`text_key`) REFERENCES `text`(`key`)
) ENGINE=InnoDB;

CREATE TABLE `unlock` (
  `unlock_id` VARCHAR(64) NOT NULL,
  `level_yc` INT,
  `quest_yc` VARCHAR(64),
  `nut_hud` VARCHAR(64),
  `thong_bao` TINYINT(1),
  `file_gdd` TEXT,
  `_ten` TEXT,
  PRIMARY KEY (`unlock_id`),
  FOREIGN KEY (`quest_yc`) REFERENCES `quest`(`quest_id`)
) ENGINE=InnoDB;

CREATE TABLE `vandap` (
  `cau_id` VARCHAR(64) NOT NULL,
  `cau_hoi` VARCHAR(255),
  `A` VARCHAR(64),
  `B` VARCHAR(64),
  `C` VARCHAR(64),
  `D` VARCHAR(64),
  `dap_an` VARCHAR(64),
  PRIMARY KEY (`cau_id`)
) ENGINE=InnoDB;

CREATE TABLE `vfx_spec` (
  `vfx_id` VARCHAR(64) NOT NULL,
  `nguon` VARCHAR(64),
  `loai` VARCHAR(64),
  `hinh` VARCHAR(64),
  `kich_thuoc_o` VARCHAR(64),
  `mo_ta_vung` TEXT,
  `canh_bao_ms` VARCHAR(64),
  `mau_chinh` VARCHAR(64),
  `mau_phu` VARCHAR(64),
  `lop` VARCHAR(64),
  `frame_trung` TEXT,
  `hit_stop_ms` INT,
  `rung_man_px` INT,
  `so_sat_thuong` VARCHAR(64),
  `khung_hinh` TEXT,
  `do_ro` TEXT,
  `am_thanh` VARCHAR(64),
  `_ten` TEXT,
  PRIMARY KEY (`vfx_id`)
) ENGINE=InnoDB;

CREATE TABLE `world_map` (
  `map_id` VARCHAR(64) NOT NULL,
  `vung` VARCHAR(64),
  `world_x` INT,
  `world_y` INT,
  PRIMARY KEY (`map_id`),
  FOREIGN KEY (`map_id`) REFERENCES `map`(`map_id`)
) ENGINE=InnoDB;

CREATE TABLE `y_canh_nhanh` (
  `nhanh_id` VARCHAR(64) NOT NULL,
  `_ten` TEXT,
  `vai` VARCHAR(64),
  `bang_mau` VARCHAR(64),
  `hat_ban_nguyen` VARCHAR(64),
  `_chuong` TEXT,
  `kiem_lai` TINYINT(1),
  `realm_chon_chinh` VARCHAR(64),
  `realm_cham_nhan_qua` VARCHAR(64),
  `mat_tien_do_doi_bp` INT,
  PRIMARY KEY (`nhanh_id`),
  FOREIGN KEY (`realm_chon_chinh`) REFERENCES `realm`(`realm_id`),
  FOREIGN KEY (`realm_cham_nhan_qua`) REFERENCES `realm`(`realm_id`)
) ENGINE=InnoDB;

-- Khóa ngoại vòng (2 bảng trỏ nhau): thêm sau khi đủ bảng.
ALTER TABLE `fashion_set` ADD FOREIGN KEY (`pack_id`) REFERENCES `content_pack`(`pack_id`);
SET FOREIGN_KEY_CHECKS=1;
