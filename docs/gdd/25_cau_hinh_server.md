# 25 – Cấu hình server (tỉ lệ, rơi đồ, sự kiện, hoạt động)

> Phụ thuộc: 02, 05, 06, 08, 15, 21. Được dùng bởi: mọi hệ thống có số liệu có thể chỉnh.
> Mục tiêu: **chỉnh nhanh không sửa code**. Bảo trì → sửa file cấu hình → khởi động lại → xong. Một số giá trị đổi được ngay không cần bảo trì (mục 6).
> Dữ liệu: `data/server_config.json`, `data/drop_map.csv`, `data/drop_pool.csv`, `data/event.csv`, `data/activity.csv`.

## 1. Tỉ lệ toàn server

| Khóa | Mặc định | Ảnh hưởng | Ví dụ |
| --- | --- | --- | --- |
| `rate.exp` | 1,0 | Mọi nguồn tu vi | Server x3: đặt 3,0 |
| `rate.exp_treo` | 1,0 | Tu vi từ quái và treo | |
| `rate.exp_nhiemvu` | 1,0 | Tu vi từ nhiệm vụ | |
| `rate.exp_hoatdong` | 1,0 | Tu vi từ hoạt động | |
| `rate.exp_bequan` | 1,0 | Tu vi bế quan offline | |
| `rate.drop` | 1,0 | Tỉ lệ rơi mọi vật phẩm (trừ linh thạch) | |
| `rate.drop_hiem` | 1,0 | Chỉ vật phẩm phẩm Bảo, Tiên, cực phẩm linh thạch, tàn quyển thượng, đan độ kiếp | Giữ 1,0 để không phá kinh tế |
| `rate.linhthach` | 1,0 | Linh thạch rơi và thưởng | |
| `rate.cuonghoa_cong_bp` | 0 | Cộng thẳng vào tỉ lệ cường hóa (đơn vị 1/100%) | 500 = +5% |
| `rate.phachuong_cong_bp` | 0 | Cộng tỉ lệ phá bình cảnh | |
| `rate.luyendan_cong_bp` | 0 | Cộng tỉ lệ chế tạo | |
| `rate.thienkiep_satthuong` | 1,0 | Nhân sát thương sét Thiên Kiếp | 0,9 = dễ hơn 10% |
| `rate.tinhluc_tieuhao` | 1,0 | Nhân tinh lực mỗi lần chế tạo | |

### 1.1 Công thức áp tỉ lệ

```
giá_trị_cuối = giá_trị_gốc
             × rate.<loại>                 (toàn server, ví dụ x3)
             × rate_map[map].<loại>        (nếu map có cấu hình riêng, mặc định 1)
             × (1 + Σ cộng_thêm)           (giờ vàng + sự kiện + buff tông + buff quốc gia + Ngũ Hành Trận + vật phẩm x2…)
```

- **Tỉ lệ server và tỉ lệ map nhân với nhau.** Các khoản cộng thêm **cộng với nhau** rồi mới nhân, để tránh nhân chồng quá lớn.
- Tổng cộng thêm tối đa +300% (tức ×4) cho tu vi và +100% cho rơi đồ.
- Bảng tu vi theo tầng (file 02) **không đổi** khi đổi tỉ lệ; chỉ lượng tu vi nhận vào thay đổi. Server x3 sẽ lên max nhanh khoảng 3 lần.
- Hiển thị cho người chơi: dòng "Tỉ lệ server: Tu vi ×3 · Rơi đồ ×1" ở màn hình chọn server và trong bảng nhân vật; khi có giờ vàng thì hiện biểu tượng trên HUD.

### 1.2 Giờ vàng

Danh sách khung giờ trong `gio_vang`: tên, thứ trong tuần, giờ bắt đầu, giờ kết thúc, các khoản cộng thêm. Ví dụ cuối tuần +50% tu vi treo; 19h–21h ngày thường +20% tu vi và rơi đồ.

### 1.3 Theo loại server

| Loại | Gợi ý cấu hình |
| --- | --- |
| Thường | Mọi tỉ lệ 1,0 |
| Server nhanh x3 | `rate.exp` 3,0; `rate.linhthach` 2,0; `rate.drop` 1,5; `rate.drop_hiem` 1,0 |
| Server sự kiện ngắn ngày | `rate.exp` 5,0; mở sẵn nhiều tính năng |

## 2. Bảng rơi đồ theo map

### 2.1 Cấu trúc

- `drop_map.csv`: mỗi map, mỗi loại quái trỏ tới một **pool** (bảng rơi).

| Cột | Ý nghĩa |
| --- | --- |
| `map_id` | Map |
| `loai_quai` | `THUONG`, `TINHANH`, `THULINH`; map VIP: `T1_THUONG`, `T1_BOSS`… theo tầng vé |
| `pool_id` | Bảng rơi dùng |

- `drop_pool.csv`: mỗi dòng là một món có thể rơi.

| Cột | Ý nghĩa |
| --- | --- |
| `pool_id` | Ví dụ `POOL_MAP_103_THUONG` |
| `item_id` | Vật phẩm. Riêng `EQ_T<bậc>_PHAM<phẩm>` là **lệnh sinh trang bị**: sinh ngẫu nhiên 1 món bậc đó, phẩm đó, ô ngẫu nhiên (theo file 04) |
| `ti_le_bp` | Tỉ lệ rơi mỗi lần hạ quái, đơn vị 1/100% (10000 = chắc chắn) |
| `sl_min`, `sl_max` | Số lượng ngẫu nhiên trong khoảng |
| `dieu_kien` | Trống = luôn; `SU_KIEN` = chỉ khi có sự kiện bật; có thể ghi `event_id` cụ thể |
| `ghi_chu` | |

- Mỗi dòng **quay độc lập** (một con quái có thể rơi nhiều món). Linh thạch tính riêng theo bảng quái (file 06), nhân `rate.linhthach`.
- Hiện có **87 pool** và 840 dòng: mỗi bãi có 3 pool (quái thường, tinh anh, thủ lĩnh), mỗi tầng vé VIP có pool quái và pool boss. Map VIP rơi khác hẳn map thường: nhiều đá cấp cao, Tinh Luyện Thạch, cực phẩm linh thạch (U Minh).

### 2.2 Chỉnh rơi đồ

| Muốn | Làm |
| --- | --- |
| Tăng rơi đá ở 1 map | Sửa `ti_le_bp` dòng đá trong pool của map đó |
| Thêm vật phẩm mới vào map | Thêm dòng vào pool |
| Cho 2 map dùng chung bảng rơi | Trỏ `drop_map` của cả 2 về cùng `pool_id` |
| Rơi theo sự kiện | Thêm dòng có `dieu_kien = EVT_xxx` |
| Tăng rơi cả server | `rate.drop` |
| Tăng rơi riêng 1 map | `rate_map.MAP_xxx.drop` |

Công cụ nhập (file 21) kiểm tra: `item_id` tồn tại, tỉ lệ ≤ 10000, mọi map bãi đều có đủ pool.

## 3. Khu (kênh)

| Loại map | Số khu | Người mỗi khu |
| --- | --- | --- |
| Bãi quái | **30** (khu 1–30) | 30 |
| Thành, tông môn | 30 | 50 |
| Map VIP | 10 | 30 |
| Map PK, Chiến Vực | 5 | 60 |
| Instance | Mỗi đội/người một bản | — |

- Người chơi chọn khu ở nút "Khu" trên HUD: danh sách 30 khu kèm độ đông (Vắng / Vừa / Đông / Đầy) và số bạn bè, thành viên gia tộc đang ở khu đó.
- **Hiệu năng:** server chỉ chạy quái và AI ở khu đang có người. Khu trống quá 5 phút thì tạm dừng, khi có người vào thì hồi sinh toàn bộ quái.
- Số khu đọc từ `khu` trong `server_config.json`.
- **Mở khu theo nhu cầu (bản v5):** số khu ở bảng trên là **tối đa**. Lúc đầu mỗi map chỉ mở `khu_mo_san` khu (mặc định 3, máy chủ nhỏ 1–2). Khi mọi khu đang mở đều ≥ 80% chỗ thì mở thêm 1 khu. Khu trống quá 30 phút thì đóng (không đóng các khu mở sẵn). Mục đích: server ít người vẫn đông vui, không có 30 khu trống.
- Danh sách khu chỉ hiện các khu đang mở.

## 3b. Các mục cấu hình thêm ở bản v5

| Mục | Ý nghĩa | Mặc định |
| --- | --- | --- |
| `tho_nguyen.suy_tu_vi_bp` | Khí huyết suy: giảm tu vi | 500 (−5%) |
| `tho_nguyen.tan_tu_vi_bp` | Thọ tận: giảm tu vi | 1000 |
| `tho_nguyen.tan_phachuong_bp` | Thọ tận: giảm tỉ lệ phá bình cảnh | 500 |
| `tho_nguyen.tan_khang_loi_bp` | Thọ tận: giảm kháng lôi Thiên Kiếp | 500 |
| `tho_nguyen.tan_pvp_gay_bp`, `tan_pvp_nhan_bp` | Thọ tận, đánh người cùng đại cảnh giới | 300, 300 |
| `chat_kenh_mo` | Kênh chat được mở | Bản test: THEGIOI, KHU, DOI, RIENG |
| `truyen_tong_co` | Phí trận cổ theo nhóm đích (LT) | 100 / 10.000 / 30.000 |
| `khu.khu_mo_san`, `khu.nguong_mo_bp`, `khu.dong_sau_phut` | Mở khu theo nhu cầu | 3, 8000, 30 |

## 4. Sự kiện và hoạt động

| Muốn | Làm |
| --- | --- |
| Bật/tắt sự kiện | Thêm/bớt `event_id` trong `su_kien_bat`; thời gian chạy lấy từ `event.csv` |
| Tắt một hoạt động | Thêm `act_id` vào `hoat_dong_tat` |
| Đổi giờ hoạt động | `hoat_dong_doi_gio`: `{ "ACT_BOSS_TG": ["12:00", "20:00"] }` |
| Đổi thưởng hoạt động | Cột hệ số thưởng trong `activity.csv` |
| Bật tính năng mới (tinh luyện, Tiên Duyên) | `tinh_nang.<tên>`: true |

## 5. Quy trình bảo trì

1. Thông báo bảo trì trước 30 phút (kênh hệ thống, thông báo chạy).
2. Đặt `bao_tri.dang_bao_tri = true` → server đá mọi người ra, không cho vào (trừ tài khoản GM).
3. Sửa `server_config.json` và các CSV.
4. Chạy công cụ kiểm tra dữ liệu. Có lỗi thì không cho khởi động.
5. Khởi động lại server, GM vào kiểm tra nhanh (đăng nhập, đánh quái, mở shop, hoạt động đang bật).
6. Tắt bảo trì, gửi thư bồi thường (nếu có), đăng nhật ký cập nhật.
7. Mọi thay đổi cấu hình ghi log: ai đổi, khóa nào, giá trị cũ, giá trị mới.

## 6. Đổi nóng không cần bảo trì

Lệnh GM `/config set <khóa> <giá trị>` có hiệu lực ngay với các khóa:

- `rate.*`, `rate_map.*`, `gio_vang`
- `su_kien_bat`, `hoat_dong_tat`, `hoat_dong_doi_gio`
- `tinh_nang.giao_dich`, `tinh_nang.cho`, `tinh_nang.nap` (tắt khẩn cấp khi phát hiện lỗi)

Các khóa khác (số khu, `kiep_fail_penalty`, dữ liệu CSV) cần khởi động lại. Thay đổi nóng cũng phải ghi vào file để lần khởi động sau không mất.

## 7. Tiêu chí hoàn thành

- [ ] Đọc `server_config.json` lúc khởi động; mọi hệ thống lấy tỉ lệ qua một lớp `ServerRates` duy nhất theo công thức mục 1.1.
- [ ] Giờ vàng, tỉ lệ theo map, giới hạn cộng thêm.
- [ ] Rơi đồ hoàn toàn theo `drop_map` + `drop_pool`, có lệnh sinh trang bị `EQ_T*_PHAM*`.
- [ ] 30 khu, chọn khu có độ đông, tạm dừng khu trống.
- [ ] Bật/tắt sự kiện, hoạt động, tính năng bằng cấu hình.
- [ ] Chế độ bảo trì, lệnh đổi nóng, log thay đổi cấu hình.

## v11 (12/12/2026) – Chỉ số giữ chân và tham số đổi nóng (Q63, Q80, Q81)
- Vận hành theo dõi hằng ngày **12 chỉ số giữ chân** (Q99), mỗi chỉ số có ngưỡng báo động và việc phải làm khi chạm ngưỡng. Bảng đầy đủ ở `claude/mo-phong-ban-2.md` §3.
- **Mốc nhỏ hằng tuần cho người chơi bận** ở ngày 22–38 (Kết Đan → Nguyên Anh). Chi tiết ở §4 cùng file.
- **Tham số đổi nóng** không cần khởi động lại (`dev_spec` `V11_CAU_HINH_NONG`):
  - `giao_dich`;
  - `bua`;
  - `ti_le_roi_chinh_nong`;
  - `do_thach`;
  - `luyen_v11`;
  - `di_bao`;
  - `pho_ban_so_nguoi`;
  - `canh_gioi`.
