# Thiết kế map lớp 1 – Tán Tu: Bên Lề Thiên Đạo (13/12/2026)

> **Đọc cùng:**
> - `data/map.csv`: kích thước, tileset;
> - `data/map_brief.csv`: tầng cao, khu, lối nối;
> - `data/spawn.csv`, `data/npc.csv`;
> - file 06, 12.
>
> File này **thêm phần bố cục và trải nghiệm** mà dữ liệu chưa có: ai đứng đâu, nhìn thấy gì, đi đường nào, chỗ nào giấu bí mật. Tọa độ tính theo ô 64×64 px, gốc (0,0) ở góc trên trái.
>
> **Lớp 1 có 11 map:** Vương Gia Thôn, Hằng Nhạc Trấn, 3 tông (Kim, Hỏa, Thủy), Ngoại Ô Vương Gia, Hằng Nhạc Hậu Sơn, Mê Vụ Lâm, Hắc Phong Cốc, Quyết Minh Cốc, Linh Huyệt.

## 0. Luật chống "map phẳng" (bắt buộc cho mọi map, Claude Code tự kiểm)

| # | Luật | Cách kiểm |
| --- | --- | --- |
| M1 | Map vùng có **≥ 2 tầng cao** (theo `map_brief.so_tang`). Mỗi tầng cao hơn có **vách cliff cao 2 ô** nhìn rõ: mặt vách tối, đỉnh vách sáng, bóng đổ 1 ô xuống tầng dưới | Ảnh chụp map có thấy vách và bóng |
| M2 | Lên xuống tầng **chỉ qua lối nối**: dốc, bậc đá, cầu, thang dây. Số lối nối theo `so_loi_noi_tang`. Va chạm chặn ở mép vách | Thử đi xuyên vách: không được |
| M3 | Mỗi map có **≥ 3 điểm nhấn nhìn từ xa**: cây lớn, tượng, cổng, thác, tháp… cao ≥ 3 ô, phá đường chân trời | Đứng ở cổng vào phải thấy ít nhất 1 điểm nhấn |
| M4 | **Ba lớp trang trí:** nền (cỏ / đá biến thể ≥ 4 ô khác nhau, xoay ngẫu nhiên) + vật thể thấp (bụi, đá nhỏ, hoa) + vật thể cao che người (tán cây, mái hiên; nhân vật đi sau thì vật mờ 50%) | Không khối nền trơn nào lớn hơn 4×4 ô |
| M5 | **Đường chính có hình:** đường đất / đá dẫn mắt từ cổng vào tới điểm nhấn chính. Không đi thẳng một đường, uốn ≥ 2 lần | Nhìn bản đồ nhỏ thấy đường cong |
| M6 | **Ánh sáng và không khí riêng mỗi map:** 1 lớp màu phủ + 1 hiệu ứng nền (bụi sáng, sương, lá rơi, tro bay…) | Mỗi map một dòng ở cột "Không khí" |
| M7 | **Một góc bí mật / map vùng:** lối khuất sau vách hoặc thác, có rương nhỏ hoặc mảnh truyện. Không có mũi tên dẫn | Có trong bảng mỗi map |
| M8 | Quái **không đứng giữa đường chính** quá 30%. Khu quái nằm hai bên, để người đi ngang không bị kéo đánh liên tục | Đếm điểm spawn |
| M9 | Map hiển thị **≥ 3 tầng sâu thị giác:** nền xa (núi, trời, parallax chậm), map, tiền cảnh (lá, cành mờ ở mép màn hình) | Ảnh chụp có mép tiền cảnh |

## 1. Đường đi lớp 1

```
Vương Gia Thôn ──► Ngoại Ô Vương Gia ──► Hằng Nhạc Trấn ──► Tông (Kim / Hỏa / Thủy)
   (0–10 phút)        (10–30 phút)          (hub)             (chọn phái, chiêu đầu)
                                               │
                                               ▼
                    Hằng Nhạc Hậu Sơn (Ngưng Khí 1–3) ─► Mê Vụ Lâm (4–6) ─► Hắc Phong Cốc (7–9)
                                                                                │  B103 trận danh dự
                                                                                ▼
                                          Quyết Minh Cốc (Trúc Cơ 1, sau độ kiếp)
   Linh Huyệt (bí cảnh ghép đội, mở ở Ngưng Khí 5 – Q99) ◄── cổng ở Hằng Nhạc Trấn
```

## 2. Vương Gia Thôn – `MAP_001` (40×30, 2 tầng) – "nơi mọi thứ bắt đầu"

```
 N ┌────────────────────────────────────────┐
   │ ▲▲ rừng tre (tiền cảnh)      ◆Cây đa cổ │  tầng 1: nền thôn (nhà gỗ, giếng)
   │  🏠  🏠   ⛲Giếng cổ   🏠      │ dốc ↓    │
   │      🏠   [Trưởng thôn]  🏠    ▼         │
   │ ════ vách 2 ô ═══╗ dốc ╔════════════════│
   │ ~~~~ suối ~~~~~  ║ ↓ ║ ruộng lúa  ░░░░  │  tầng 0: bờ suối, ruộng
   │ [★ Ngọc bội vỡ]  cầu gỗ   ░░░░  ░░░░    │
   │  bãi đá ven suối ───────────► cổng Đông →│ Ngoại Ô
   └────────────────────────────────────────┘
```

- **3 phút đầu (Q99):** người chơi xuất hiện ở bờ suối tầng 0 → đánh 1 con quái nhỏ → nhặt **ngọc bội vỡ** ở bãi đá (★) → tàn hồn 1 tỉnh dậy.
- **Gốc:** làng họ Vương của Thiết Trụ (truyện ch.1–2; phim tập 1). Truyện không đặt tên làng; "Vương Gia Thôn" là tên mô tả.
- **Điểm nhấn:** cây cổ thụ đầu làng (`OBJ_001_CO_THU`), xưởng mộc nhà họ Vương với đống gỗ xẻ (`OBJ_001_XUONG_MOC`), cổng làng gỗ nhìn ra dãy Hằng Nhạc mờ sương (`OBJ_001_CONG_LANG` + nền xa `OBJ_BG_HANG_NHAC`).
- **Nhà:** tường bùn vàng nhạt, mái ngói âm dương xám có rêu (`OBJ_001_NHA_DAN`, phim tập 1).
- **Không khí:** nắng ấm ban ngày, khói bếp bay nhẹ.
- **Bí mật:** giếng cũ sau xưởng mộc (`OBJ_001_GIENG`), có rương nhỏ (bình máu) + mảnh truyện về "đứa trẻ nhà họ Vương đi thi tiên môn".
- **Luật Q27:** không có NPC Vương Lâm, không đồ của nhân vật chính. Nhà họ Vương chỉ là cảnh.
- **Lối nối tầng:** 1 dốc đất ở giữa.

## 3. Ngoại Ô Vương Gia – `MAP_101` (40×30, 2 tầng)

- **Bố cục:**
  - Khu A (tầng 0): bãi cỏ ven suối, có thỏ hoang.
  - Khu B (tầng 1): gò cỏ bìa rừng, có sói xám con. Nối bằng 1 dốc và 1 bậc đá.
  - Đường đất chữ S từ cổng Tây (thôn) tới cổng Đông (Hằng Nhạc Trấn).
- **Gốc:** đường núi từ làng tới chân Hằng Nhạc Sơn (truyện ch.2; phim tập 1).
- **Điểm nhấn:** đường đất uốn men ruộng bậc thang, cầu gỗ nhỏ qua suối cạn (`OBJ_101_CAU_GO`), dãy Hằng Nhạc cao vút ở nền xa phía Bắc (`OBJ_BG_HANG_NHAC`). Bỏ cối xay gió (không hợp cảnh cổ trang Triệu Quốc).
- **Không khí:** gió thổi cỏ, bồ công anh bay.
- **Bí mật:** lều săn bỏ hoang trên gò (`OBJ_101_LEU_SAN`), có mảnh truyện "đường lên núi thi tiên môn".

## 4. Hằng Nhạc Trấn – `MAP_002` (48×36, 2 tầng) – hub lớp 1

```
   ┌──────────────── tầng 1: Quảng trường Truyền Tống ───────────────┐
   │   [Truyền Tống Trận ◎]     [Khu tuyển đệ tử: 3 bàn tông]         │
   │          ⛩ Cổng cổng chào lớn (điểm nhấn)                       │
   ├════ bậc đá rộng 4 ô ═══════════════════ bậc đá ════════════════┤
   │ tầng 0: Phố chợ  [Tiệm thuốc][Tiệm đồ][Luyện Khí Sư][Tạp hóa]    │
   │   Bến xe ngựa ◄ cổng Tây (Ngoại Ô)       cổng Bắc (Hậu Sơn) ►    │
   │   [Cổng Linh Huyệt ◈] (mở Ngưng Khí 5)     Bảng truy nã          │
   └─────────────────────────────────────────────────────────────────┘
```

- Khu tuyển đệ tử có **3 bàn tông**, mỗi bàn mang màu và cờ của một phái. Người chơi đứng gần thì thấy **chiêu mẫu** của phái đó (VFX lặp). Đây là nơi chọn phái.
- **Gốc:** điểm tập kết phàm nhân dưới chân Hằng Nhạc Sơn, nơi thi tuyển đệ tử (truyện ch.2–4; phim tập 1–2). Tên trấn do game đặt (truyện không có).
- **Điểm nhấn:**
  - **chân Đăng Sơn Thạch Giai** ở rìa Bắc (`OBJ_002_THACH_GIAI`): bậc đá rêu, trụ đá, dây xích, mất hút vào mây;
  - đài tuyển đệ tử 3 cờ tông + 1 cờ Hằng Nhạc Phái cuộn lại (`OBJ_002_DAI_TUYEN`);
  - cổng chào gỗ đỏ đèn lồng (`OBJ_002_CONG_CHAO`).
- **Thạch Giai chỉ là cảnh:** Hằng Nhạc Phái là tông của truyện. Người chơi vào tông của game (Q20). Leo được 99 bậc rồi có rào "đã hết hạn thi".
- **Không khí:** đèn lồng đỏ, người qua lại (NPC đi bộ theo đường vòng), sương từ núi tràn xuống buổi sáng.
- **Bí mật:** hòm cũ ở bậc đá thứ 99 (`OBJ_002_HOM_BAC_99`), nhắc bài thử nghị lực.

## 5. Ba tông lớp 1 – `MAP_003` Kim, `MAP_005` Hỏa, `MAP_006` Thủy (56×44, 4 tầng)

Chung một khung, khác hình (theo `map_brief`):

| Tầng | Kim – Thiên Phong Kiếm Tông | Hỏa – Xích Viêm Môn | Thủy – Huyền Băng Cung |
| --- | --- | --- | --- |
| 0 | Sơn môn đá trắng, quảng trường truyền tống | Sơn môn đá đen, Cầu Đá Nham qua rãnh dung nham | Bến băng, quảng trường trên mặt hồ |
| 1 | Diễn Võ Trường, Truyền Công Điện, Chính Điện | Diễn Võ Trường đá than, Đan Lô lớn | Diễn Võ Trường mặt băng, Băng Tuyền |
| 2 | Tàng Kinh Các, cửa Động Phủ, **Kiếm Trủng** | Tàng Kinh Các, **Địa Hỏa Lô** | Tàng Kinh Các, **Băng Kính Hồ** |
| 3 | Tổ Sư Đường, Trận nhãn hộ sơn | Tổ Sư Đường trên vành miệng núi | Tổ Sư Đường trên đảo băng |
| **Nơi độ kiếp lớp 1** | Bậc đá trước Kiếm Trủng (tầng 2) | Sân trước Địa Hỏa Lô (tầng 2) | Mặt Băng Kính Hồ (tầng 2) |
| Không khí | Gió mạnh, lá vàng bay, kiếm khí lóe xa | Tro bay, khí nóng méo hình, ánh đỏ dưới chân | Tuyết rơi, mặt băng phản chiếu, hơi lạnh |

- **Khung kiến trúc chung lấy từ Hằng Nhạc Phái** (truyện ch.2–65; phim tập 2–12), vì tông của người chơi cũng là tông môn Triệu Quốc:
  - sơn môn cuối bậc đá;
  - đại điện + quảng trường đá + **lầu chuông đồng** (`BLD_<P>_LAUCHUONG`; chuông 5 tiếng triệu tập);
  - tàng kinh các 2–3 tầng;
  - **Tạp Vụ Xứ** khu ký danh: nhà gỗ thô, chum nước, kho củi (`BLD_<P>_TAPVU`). Có NPC kiểu quản sự tạp vụ giao việc gánh nước;
  - động bế quan khoét vách, cửa đá.
  - **Phim:** ngói xanh lam `#2F4858`, cột đỏ sẫm `#7A2E2E`, lan can đá trắng.
  - **Mỗi phái chỉ đổi** đá và yếu tố thiên nhiên: Kim đá trắng + kiếm đài; Hỏa đá đen đỏ + lò đan; Thủy băng + thác hồ.
  - **Không đổi tên 3 tông** (G17 đề xuất "Hằng Nhạc Tông / Xích Viêm Viện / Huyền Thủy Các"): Hằng Nhạc Phái là tông của truyện. Tên tông người chơi đã chốt ở Q20, Q101.
- **Độ kiếp đầu tiên** diễn ra ở chỗ đẹp nhất tông (02 §3.8 cho phép ở tông môn). Mây đen tụ trên đỉnh tông, đệ tử NPC đứng quanh xem. Đây là khoảnh khắc quay clip.
- **Hành trình trong tông** đi từ dưới lên: tầng 0 nhận phái → tầng 1 học chiêu → tầng 2 độ kiếp → tầng 3 chỉ mở sau Trúc Cơ (mồi cho lớp 2).

## 6. Hằng Nhạc Hậu Sơn – `MAP_102` (60×45, 3 tầng, Ngưng Khí 1–3)

```
 ┌───────────────────── tầng 2: đỉnh đồi trúc ─────────────────────┐
 │        ◆ Hầu Vương Trúc Lâm (thủ lĩnh)      🎋 rừng trúc dày     │
 ├══ vách ══╗ bậc ruộng ╔═════════════ vách ═════╗ dốc ╔══════════┤
 │ tầng 1: sườn trúc giữa – Linh Hầu (khu B)   ruộng bậc thang       │
 ├══════════╝    ↕      ╚════ thác nhỏ ◆ ════════╝  ↕  ╚══════════┤
 │ tầng 0: thung suối chân đồi – Thanh Xà (khu A)   ← cổng Nam (trấn)│
 └─────────────────────────────────────────────────────────────────┘
```

- **Boss tân thủ B102 (Yêu lang Hậu Sơn)** xuất hiện 15 phút một lần ở bãi trống giữa tầng 1. Có tiếng hú báo trước 30 giây, cả map thấy cột sáng.
- **Gốc:** Hậu Sơn Hằng Nhạc Phái (truyện ch.5–20; phim tập 3–5). Tông đang suy nên hậu sơn bỏ ngỏ, tu sĩ nào cũng vào săn được.
- **Điểm nhấn:** khe đá Linh Tuyền + thác nhỏ (`OBJ_102_LINH_TUYEN`), rừng trúc tầng 1 + rừng thông tầng 2, vách đá nhiều hang tự nhiên ở tầng 2.
- **Trang trí:** hồ lô gỗ trôi dập dềnh ở thượng nguồn Linh Tuyền (`OBJ_102_HO_LO`, nhắc ch.9; không nhặt được – Q27). Bỏ ruộng bậc thang (hậu sơn hoang).
- **Không khí:** sương sớm trên mặt suối, tia nắng xuyên tán cây (phim tập 4).
- **Bí mật:** hang Phong Nhãn lưng chừng vách tầng 2 (`OBJ_102_HANG_PHONG_NHAN`), đi bằng gờ khuất. Trong hang trống, chỉ có mảnh truyện "lão tu sĩ đầu tiên" (gợi ý tàn hồn 1). **Không có Thiên Nghịch Châu** (Q27).

## 7. Mê Vụ Lâm – `MAP_103` (60×45, 3 tầng, Ngưng Khí 4–6)

- **Bố cục:**
  - Hồ giữa map (tầng 0) có 2 đảo nhỏ nối bằng cầu tre.
  - Rừng sương bao quanh (tầng 1).
  - Gò cổ thụ phía Bắc (tầng 2), nơi đứng của thủ lĩnh **Mộc Tinh Lão Thụ**.
- **Luật sương:** tầm nhìn 6 ô quanh nhân vật, ngoài tầm mờ dần. Đây là map đầu tiên **nhìn không hết**.
- **Gốc:** rừng nguyên sinh hoang dã Triệu Quốc có yêu thú (truyện ch.65–90). Truyện không có địa danh "Mê Vụ Lâm"; tên do game đặt.
- **Điểm nhấn:** cây cổ thụ chết trắng giữa đảo (`OBJ_103_CO_THU_CHET`), miếu sơn thần đổ nát (`OBJ_103_MIEU_DO`, thay tượng hồ ly), đèn đá rêu (`OBJ_103_DEN_DA`).
- **Không khí:** sương xanh nhạt trôi ngang, đom đóm.
- **Bí mật:** đảo thứ hai, chỉ tới được theo bậc đá chìm (`OBJ_103_BAC_DA_CHIM`, hiện khi lại gần). Trên đảo có bia đá một tán tu tọa hóa (`OBJ_103_BIA_TAN_TU`): mảnh truyện + chút tu vi. Hợp tên game "Tán Tu".

## 8. Hắc Phong Cốc – `MAP_104` (60×45, 3 tầng so le, Ngưng Khí 7–9)

- **Bố cục:**
  - Đáy hẻm (tầng 0): Phong Lang.
  - Bậc đá giữa lệch trái (tầng 1): Thạch Quỷ.
  - Đỉnh hẻm gió (tầng 2): thủ lĩnh **Hắc Phong Lang Vương**.
  - Vách đá đen cao, cliff cao nhất lớp 1.
- **Gió:** cứ 20 giây có 1 đợt gió đẩy nhẹ người chơi về phía Đông (VFX cát bay). Quái không bị đẩy.
- **B103 – trận danh dự cuối Ngưng Khí:** sân đá trên đỉnh hẻm. Đệ tử tông lớn tới ép sáp nhập; người chơi đấu 1:1, NPC đồng môn đứng xem. Thắng thì mở đường tới Quyết Minh Cốc và độ kiếp.
- **Gốc:** Huyền Đạo Tông ép các tông nhỏ sáp nhập (truyện ch.58–68 ⚠; phim tập 12–14 ⚠). Trong truyện, trận diễn ra ở quảng trường Hằng Nhạc. Game đặt sân đấu ở đỉnh hẻm, **tiền đồn Huyền Đạo Tông chặn đường lên tông của người chơi**. Tên hẻm do game đặt.
- **Điểm nhấn:** cột đá gió khoét (`OBJ_104_COT_DA_KHOET`), cờ Huyền Đạo Tông cắm dọc đường lên đỉnh (`OBJ_104_CO_HUYEN_DAO`), sân đá đỉnh hẻm nứt toác + cột đá gãy + pháp bảo gãy (`OBJ_104_COT_GAY`, `OBJ_104_PHAP_BAO_GAY`).
- **B103:** đệ tử Huyền Đạo Tông (`boss_v11` đã đổi tên).
- **Không khí:** trời xám, gió rít, lá khô xoáy.
- **Bí mật:** hang sói con sau vách lệch (giữ như cũ, rơi trứng thú cưng hiếm tỉ lệ thấp).

## 9. Quyết Minh Cốc – `MAP_201` (60×45, 3 tầng, Trúc Cơ 1)

- **Bố cục:**
  - Tầng 0 là **vực sâu không đi được**: nền đen, sương tím, hồn ma bay trôi (chỉ là trang trí).
  - Người chơi đi trên các gờ đá tầng 1–2 hai bên vực.
  - **Cầu treo** dài 12 ô nối Tây – Đông.
  - Thủ lĩnh **U Hồn Quỷ Tướng** đứng giữa cầu.
- **Ý nghĩa:** map đầu tiên sau khi lên Trúc Cơ. Cảm giác "đã sang một cấp độ nguy hiểm khác".
- **Gốc:** Quyết Minh Cốc, nơi kết thúc giai đoạn Triệu Quốc (truyện ch.105–117; phim tập 21–24): hai vách dựng khép trời, sương xám, khe nứt không gian.
- **Điểm nhấn:**
  - hai vách đá dựng khép trời;
  - cầu treo gỗ mục (`OBJ_201_CAU_TREO`, game thêm cho lối chơi);
  - **khe nứt không gian tím xanh** lơ lửng ở nền xa phía Bắc (`OBJ_201_KHE_NUT`). Chưa vào được: mồi lớp 2 **Vực Ngoại Chiến Trường**, đúng thứ tự truyện (ch.118).
  - hồn đăng dọc vách (`OBJ_201_HON_DANG`, âm khí kiểu Thi Âm Tông).
- **Không khí:** sương xám, tím xanh từ khe nứt, cát đá bay.
- **Bí mật:** gờ đá dưới cầu (đi bằng bậc khuất), có mảnh truyện mở đầu lớp 2.
- **Không lấy hang Phong Nhãn** (G17 đề xuất): truyện đặt hang đó cạnh Hằng Nhạc, nên đã chuyển sang Hằng Nhạc Hậu Sơn.
- **Cuối lớp 1:** NPC truyền tin báo "Tu Ma Hải đang náo loạn" → hook lớp 2.

## 10. Linh Huyệt – `MAP_903` (40×40, sửa từ "phẳng" thành 3 phòng)

```
 [Cổng] → Phòng 1: sóng quái 2 đợt → Phòng 2: hành lang bậc đá (bẫy linh mạch phun, né) → Phòng 3: Huyệt Tâm – thủ lĩnh
          (tầng 0)                     (lên tầng 1)                                      (tầng 1, vòng sáng linh mạch)
```

- **Đội 2–5 người**, ghép đội tự động, 10 phút (Q99). Máu và sát thương quái theo số người (`server_config.pho_ban_so_nguoi`).
- **Thưởng cuối:** rương theo đóng góp. Lần đầu luôn rơi 1 món độ tinh cao (mồi đồ hiếm đầu – điểm chạm 4).
- **Gốc:** động bế quan khoét vách, cửa đá (truyện, Hằng Nhạc Phái); linh khí kiểu Linh Tuyền. Tên phó bản do game đặt.
- **Điểm nhấn:** cửa đá khắc trận văn ở lối vào (`OBJ_903_CUA_DA`), tinh thể mạch linh khí xanh ngọc dọc vách (`OBJ_903_MACH_LINH`), đài đá bế quan có suối linh khí ở phòng 3 (`OBJ_903_DAI_BE_QUAN`).
- **Không khí:** hang đá ngọc lam phát sáng, mạch linh khí chảy trên sàn.
- **Bí mật:** tường nứt ở phòng 2 (`OBJ_903_TUONG_NUT`), đánh vỡ mở kho nhỏ (linh thảo).

## 11. Cách Claude Code làm map

1. Dùng tileset theo `map.csv.tileset` + `map_brief.tileset_pixellab`.
2. Dựng theo sơ đồ ở trên + bảng `map_brief` (tầng, khu, lối nối) + **đường chính `map_duong.csv`** (đường đất / đá vẽ đúng các điểm này).
3. Điểm spawn đặt theo `spawn.csv`. Sửa vị trí, số quái hay đường thì chạy lại `python tools/v11/can_bang_map_lop1.py docs/gdd/data`: phải ra **0 bãi trượt, 0 lỗi vị trí** (mã thoát 0).
4. Chụp 1 ảnh toàn map + 1 ảnh ở cổng vào, tự kiểm 9 luật M1–M9. Map nào trượt thì sửa trước khi làm map kế.

## 12. Cân bằng map (Q103, tính bằng `tools/v11/can_bang_map_lop1.py`)

Trước 13/12 bãi quái ở 5 map **cùng một bộ tọa độ mẫu** (15,14 / 43,14 / 17,34 / 43,32). Đó là đặt bừa. Hậu Sơn còn đặt quái ngược với sơ đồ. Đã sửa. Mọi số dưới đây do công cụ tính, chạy lại được.

**Đầu vào:**
- Tốc chạy 4 ô/giây.
- Đánh thường 0,8 giây/đòn, quái thường chết sau 3 đòn (file 01, 06).
- Khu đầy = 24 người (30 người/khu × 80% ngưỡng mở khu mới, file 25).
- Mục tiêu 360 con/giờ quy đổi (file 06).

**Luật đạt:**

| # | Luật | Vì sao |
| --- | --- | --- |
| C1 | Khu đầy (24 người chia theo số quái), mỗi người còn **≥ 50%** tốc hạ quái so với lúc đánh một mình | Thời gian đứng chờ quái không quá một nửa |
| C2 | Dồn 1,5 lần người vào 1 bãi (nhiệm vụ cùng loại quái) vẫn còn **≥ 35%** | Giờ cao điểm, nhiệm vụ chính dồn người |
| C3 | Bãi cách mép map ≥ 3 ô, cách bãi khác ≥ 4 ô, cách cổng ≥ 6 ô | Vào map không bị quái vồ; các bãi không dính nhau |
| C4 | Đường chính (`map_duong.csv`) cách tâm bãi ≥ bán kính + 1; mọi cổng nằm trên đường chính | Luật M8: người đi ngang không bị kéo đánh |
| C5 | Từ cổng vào tới bãi gần nhất ≤ 8 giây chạy | Không phải đi lâu mới gặp việc |

**Kết quả** (cấu hình cũ 12 quái / 8 giây / bán kính 6: khu đầy còn 37–51%, dồn người 26%):

| Map | Bãi | Quái/bãi | Hồi | Bán kính | Khu đầy | Dồn ×1,5 |
| --- | --- | --- | --- | --- | --- | --- |
| Ngoại Ô `MAP_101` | 3 | 16 | 6 giây | 5 | 58% | 39% |
| Hậu Sơn `MAP_102` | 3 | 16 | 6 giây | 7 | 58% | 39% |
| Mê Vụ Lâm `MAP_103` | 4 | 16 | 6 giây | 6 | 76% | 52% |
| Hắc Phong Cốc `MAP_104` | 3 | 16 | 6 giây | 7 | 58% | 39% |
| Quyết Minh Cốc `MAP_201` | 4 | 16 | 6 giây | 6 | 76% | 52% |

- Luật vị trí C3–C5: **0 lỗi**.
- Đường đi: cổng → bãi gần nhất 2–4 giây; xuyên map cổng ↔ cổng ≤ 19 giây.

**Thời gian ở map** (từ `level_exp.csv`; quái góp 50% tu vi):

| Map | Level | GQĐ | Quái phải hạ |
| --- | --- | --- | --- |
| Hậu Sơn | 1–3 | 6,7 | ≈ 2.200 |
| Mê Vụ Lâm | 4–6 | 10,2 | ≈ 3.400 |
| Hắc Phong Cốc | 7–9 | 15,6 | ≈ 3.900 |
| Quyết Minh Cốc | 10–12 | 15,7 | ≈ 5.200 |

Hệ quả bố cục: Hắc Phong Cốc là map người chơi ở lâu nhất lớp 1 (khoảng ngày 2–3), nên phải có nhiều điểm nhấn và bí mật nhất.

## 13. Gốc truyện và phim của map (Q103 → chốt Q106 theo G17)

Nguồn: `nguon/gemini-G17-dia-hinh-map-lop1.md`, đối chiếu ở `doi_chieu_g17.md`.

| Map | Tên (Q101: tên theo truyện khi truyện có) | Gốc |
| --- | --- | --- |
| `MAP_001` | Vương Gia Thôn | Làng họ Vương, ch.1–2, phim tập 1. Tên mô tả vì truyện không đặt tên ⚠ |
| `MAP_101` | Ngoại Ô Vương Gia | Đường núi tới chân Hằng Nhạc, ch.2 |
| `MAP_002` | Hằng Nhạc Trấn | Điểm tập kết thi tuyển dưới chân núi, ch.2–4. Tên trấn tự đặt ⚠ |
| `MAP_003/005/006` | (giữ tên Q20) | Kiến trúc theo Hằng Nhạc Phái, ch.2–65, phim tập 2–12 |
| `MAP_102` | Hằng Nhạc Hậu Sơn | ch.5–20, phim tập 3–5 |
| `MAP_103` | Mê Vụ Lâm | Rừng hoang Triệu Quốc, ch.65–90. Tên tự đặt ⚠ |
| `MAP_104` | Hắc Phong Cốc | Huyền Đạo ép sáp nhập, ch.58–68 ⚠. Tên tự đặt |
| `MAP_201` | Quyết Minh Cốc | ch.105–117, phim tập 21–24. Khe nứt → lớp 2 Vực Ngoại |
| `MAP_903` | Linh Huyệt | Động bế quan + Linh Tuyền. Tên tự đặt |

**Thứ tự tiến trình khớp truyện:** làng (ch.1) → đường núi (ch.2) → chân núi thi tuyển (ch.2–4) → tông + hậu sơn (ch.5–20) → rừng hoang (ch.65–90) → Huyền Đạo ép sáp nhập (ch.58–68) → Quyết Minh Cốc (ch.105–117) → lớp 2 Vực Ngoại (ch.118).

Chỉ rừng hoang (Mê Vụ Lâm) đứng trước trận Huyền Đạo trong game. Đây là đảo thứ tự có chủ đích: trận ép sáp nhập là đỉnh cảm xúc cuối Ngưng Khí (B103), nên đặt sau cùng.

**Bảng màu:** lấy từ phim, ép về bảng 40 màu + 6 màu môi trường (file 22 §1.2).

**Ảnh hưởng thứ tự làm:** G17 đã có. Claude Code dựng map đủ trang trí theo §14, không cần đợi khối xám nữa.

## 14. Bảng thông số vẽ map lớp 1 (Q106) – nguồn `data/map_thong_so_lop1.csv`

| Map | Tileset | Màu chủ đạo (bảng 46 màu) | Lớp phủ | Landmark (asset) | Tile cần vẽ thêm |
| --- | --- | --- | --- | --- | --- |
| Vương Gia Thôn | TS_DQ | `#6B4423` gỗ, `#D9B26F` tường bùn, `#6E6A63` ngói, `#6B8E4E` lá, `#E8B28F` nắng | nắng ấm 10% | cổ thụ, xưởng mộc, cổng làng, nhà dân, giếng; nền xa Hằng Nhạc | đường đất, rào tre, ruộng lúa, bờ suối đá cuội |
| Ngoại Ô Vương Gia | TS_DQ | `#9BD45A` `#4CAF50` cỏ, `#A0703C` đất, `#D9B26F` lúa, `#BFE3F2` suối | – | cầu gỗ, lều săn; nền xa Hằng Nhạc | ruộng bậc thang, suối cạn, gò cỏ |
| Hằng Nhạc Trấn | TS_TM | `#9A948A` đá, `#E6E6E6` mây, `#2E473B` thông, `#4A4741` đất núi, `#9AB8CC` trời xa | sương sáng 10% | **Thạch Giai**, đài tuyển 3 cờ, cổng chào, hòm bậc 99, trận truyền tống | bậc đá rêu (autotile bậc), phố lát đá, quảng trường |
| 3 tông | TS_TM | `#2F4858` ngói, `#7A2E2E` cột, `#D8DEE6` đá trắng, `#5A6B7A` núi, `#FFE08A` nắng | theo phái | 13 công trình + lầu chuông + Tạp Vụ Xứ / phái | sân phiến đá, bậc nhiều tầng, lan can trắng, vách khoét động |
| Hằng Nhạc Hậu Sơn | TS_DQ | `#488B8F` nước ngọc, `#2E473B` rừng, `#6E6A63` đá cuội, `#E6E6E6` sương, `#B8902A` hồ lô | sương 15% + tia nắng | Linh Tuyền + thác, hồ lô trôi, hang Phong Nhãn | suối nước ngọc (4 frame), rừng trúc, rừng thông, vách có hang |
| Mê Vụ Lâm | TS_DQ | `#2E473B` `#6B8E4E` rừng, `#9AB8CC` `#D8DEE6` sương, `#4A4741` rễ | sương 20%, nhìn 6 ô | cổ thụ chết trắng, miếu đổ, đèn đá, bia tán tu, bậc đá chìm | mặt hồ, đảo nhỏ, cầu tre, rễ trồi |
| Hắc Phong Cốc | TS_ND | `#4E4A5E` đá xám, `#1F6FB2` cờ Huyền Đạo, `#E8C547` kim, `#7A2E2E` đỏ thẫm, `#2B2523` đen | xám lạnh 15% | cột đá khoét, cờ Huyền Đạo, sân nứt + cột gãy + pháp bảo gãy | vách đá đen cao 2 ô, đáy hẻm cát sỏi, bậc so le |
| Quyết Minh Cốc | TS_ND | `#4A4741` đá cằn, `#9A948A` sương, `#6B4C9A` tím khe nứt, `#3FA9F5` điện, `#1B1B24` vực | xám tím 25% | cầu treo, **khe nứt không gian** (nền xa), hồn đăng | gờ đá hẹp, mép vực, vực sương |
| Linh Huyệt | TS_ND | `#1B1B24` `#4E4A5E` đá, `#2E473B` rêu, `#488B8F` ngọc, `#D8DEE6` sáng | tối 30% | cửa đá trận văn, mạch linh khí, đài bế quan, tường nứt | sàn hang ướt, vách hang, mạch linh khí trên sàn (4 frame) |

Tổng asset mới: **31 vật thể map** (`OBJ_*`) + **6 công trình tông** (`BLD_<P>_LAUCHUONG`, `BLD_<P>_TAPVU`). Đã thêm vào `asset_list.csv`, lớp 1 tự xếp trong `lop_asset.csv`.
