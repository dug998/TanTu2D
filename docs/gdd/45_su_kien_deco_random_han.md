# 45 – Sự kiện: trang trí map, chỉ số ngẫu nhiên, hạn sử dụng

> v10. Nguồn: `deco_theme.csv`, `deco_prop.csv`, `deco_quota.csv`, `fashion_roll.csv`, `han_su_dung.csv`, `su_kien_xu.csv`. Kết quả chơi thử: `playtest_sukien.csv`.

## 1. Vòng giữ chân
Ngày tham gia → xu sự kiện → (a) đổi bản thuê/vĩnh viễn trang phục chính, (b) tẩy chỉ số mặt nạ/vũ khí → mốc ngày tặng 3 ngày mặc thử → thích bộ đó → cày tiếp để mua đứt. **120 ngày dùng cộng dồn cùng một món = vĩnh viễn** – người chỉ thuê vẫn có đích.

## 2. Xu sự kiện
| Khóa | Giá trị | Ý nghĩa |
|---|---|---|
| co_ban | 40 | Xu mỗi ngày tham gia sự kiện |
| moi_gio | 20 | Xu thêm mỗi giờ chơi chủ động |
| tran | 200 | Tối đa xu mỗi ngày |
| moc_3d | 1;3;5;7;10 | Ngày sự kiện nhận bản 3 ngày của trang phục chính |

Trần 200 xu/ngày chặn người cày 14 giờ bỏ xa người 1 giờ quá 5 lần (40+20×1 = 60 so với 200 = 3,3 lần).

## 3. Hạn sử dụng (cột `han_ngay` trong shop)
| Mã | Ngày | Giá so với vĩnh viễn | Có ở đâu |
|---|---|---|---|
| HAN_3D | 3 | 10% | Quà mốc ngày của sự kiện (ngày 1, 3, 5, 7, 10) – không bán |
| HAN_7D | 7 | 20% | Shop sự kiện, Trân Bảo |
| HAN_30D | 30 | 45% | Shop sự kiện, Trân Bảo |
| HAN_90D | 90 | 70% | Trân Bảo; shop sự kiện chỉ mở ở 3 ngày cuối |
| HAN_VV | 0 | 100% | Shop sự kiện (đủ xu cả mùa), Trân Bảo, tích đủ 120 ngày |

Luật: hết hạn món vẫn nằm trong tủ (xám), bấm Gia hạn; ngày đã dùng cộng vào mốc 120. Món thuê **không cộng chỉ số** (chỉ món vĩnh viễn hoặc món có dòng ngẫu nhiên mới cộng) → thuê là mua nhìn, không mua sức mạnh.

## 4. Chỉ số ngẫu nhiên (mặt nạ, vũ khí sự kiện)
Mỗi món 1 dòng; dòng chọn theo trọng số, phẩm chọn theo tỉ lệ công khai, giá trị đều trong khoảng phẩm × trần dòng.

| Loại | Phẩm | Tỉ lệ | Từ (% trần) | Đến (% trần) | Tẩy giá trị (xu) | Đổi dòng (xu) |
|---|---|---|---|---|---|---|
| ROLL_MAT_NA | Thường | 60% | 0.3% | 0.6% | 60 | 120 |
| ROLL_MAT_NA | Tốt | 28% | 0.6% | 0.98% | 60 | 120 |
| ROLL_MAT_NA | Hiếm | 10% | 0.98% | 1.35% | 60 | 120 |
| ROLL_MAT_NA | Cực phẩm | 2% | 1.35% | 1.5% | 60 | 120 |
| ROLL_VU_KHI | Thường | 60% | 0.3% | 0.6% | 80 | 160 |
| ROLL_VU_KHI | Tốt | 28% | 0.6% | 0.98% | 80 | 160 |
| ROLL_VU_KHI | Hiếm | 10% | 0.98% | 1.35% | 80 | 160 |
| ROLL_VU_KHI | Cực phẩm | 2% | 1.35% | 1.5% | 80 | 160 |

Trần dòng (bp): mặt nạ ATK/HP 150, Tu vi 300, Rơi đồ 200; vũ khí ATK 150, HP 100, Tu vi 200, Rơi đồ 150. Tẩy cho chọn giữ cũ/mới. **Không bán lượt tẩy bằng Linh Ngọc** (LT16/LT24 chặn trong validator).

## 5. Trang trí map theo mùa
| Chủ đề | Tên | Đồ trang trí | Thời tiết | Nhạc | Màu LUT | Giờ vẽ |
|---|---|---|---|---|---|---|
| DECO_TET | Tết | Mai vàng, đào, câu đối đỏ, đèn lồng đỏ, bánh chưng bày sạp | Cánh hoa mai bay | BGM_TET | #FFD54A | 41 |
| DECO_GIOTO | Giỗ Tổ | Trống đồng, cờ ngũ sắc, cổng tre | Khói hương mỏng | BGM_GIOTO | #C9A227 | 41 |
| DECO_HE | Hè | Thuyền, lưới, dừa, đèn cá | Bọt sóng, đom đóm tối | BGM_HE | #5BC0EB | 41 |
| DECO_TRUNGTHU | Trung Thu | Đèn ông sao, đèn kéo quân, cây đa, mâm cỗ | Đèn trời bay lên | BGM_TRUNGTHU | #FF9F1C | 41 |
| DECO_HALLOWEEN | Bách Quỷ | Đèn giấy đen, bí đỏ khắc mặt, mạng nhện, quỷ hỏa | Sương tím thấp | BGM_BACHQUY | #7B2CBF | 41 |
| DECO_NOEL | Tuyết Linh | Cây tùng phủ tuyết, chuông, người tuyết | Tuyết rơi | BGM_TUYETLINH | #E6FBFF | 41 |

Cách làm (không đụng tilemap): map có lớp `DECO_SLOT` gồm điểm neo theo 6 loại chỗ (đèn, cây, cổng, sạp, cờ, thảm nền). Khi pack sự kiện bật, client đặt prop của chủ đề vào điểm neo đúng loại; hết sự kiện gỡ. 1 prop dùng chung mọi map. Số điểm neo theo map: MAP_001 33, MAP_002 50, MAP_008 50, MAP_009 50, MAP_908 33, MAP_003 17, MAP_004 17, MAP_005 17, MAP_006 17, MAP_007 17.

Chi phí art: mỗi chủ đề 6 prop + 1 LUT ≈ 41 giờ vẽ. Server không đổi gì (prop chỉ client).

## 6. Kết quả chơi thử 260 ngày (4 sự kiện × 5 phái)
| Kiểu chơi | Có trang phục vĩnh viễn | Phẩm mặt nạ cuối | Lần tẩy TB | Ngày tham gia TB |
|---|---|---|---|---|
| BẬN 1h+4h treo | 15/20 | Tốt 13, Thường 4, Hiếm 2, Cực phẩm 1 | 0.6 | 24 |
| CHUẨN 3h+9h | 20/20 | Hiếm 16, Tốt 4 | 6.3 | 24 |
| CÀY 6h+14h | 20/20 | Hiếm 15, Cực phẩm 5 | 35.5 | 24 |

Đọc: người chơi 1 giờ vẫn có trang phục vĩnh viễn ở 3/4 sự kiện và mặt nạ phẩm Tốt; người cày có Cực phẩm khoảng 1/2 sự kiện. Mặt nạ Cực phẩm ATK +1,5% – đủ để săn, không đủ lệch PvP (trần thời trang chung 5%).
