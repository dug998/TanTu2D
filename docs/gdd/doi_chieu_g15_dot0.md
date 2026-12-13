# Đối chiếu G15 – Đợt 0 khóa phong cách (Gemini, 13/12/2026)

> Nguồn: 5 ảnh Gemini + bảng tự chấm (`nguon/gemini-G15-dot0-khong-co-anh.md` là bản báo nhầm trước đó). Studio đo bằng `tools/khoa_style.py`, không dựa vào tự chấm của Gemini (Gemini tự chấm cả 5 ảnh đạt 0 câu "Không").

## Kết quả đo

| Ảnh | Lưới pixel thật | Cỡ phần vẽ | Chuẩn | Lệch màu | Viền tối | Kết luận |
| --- | --- | --- | --- | --- | --- | --- |
| Kim | 1 pixel vẽ = 13 px ảnh | 51×101 | cao 60–68 | 0% | 88% | Đẹp, đúng phái. **Quá cỡ** (cao 101) |
| Hỏa | 13 | 47×94 | cao 60–68 | 3% | 92% | Quá cỡ. **Nhìn thẳng**, sai hướng 3/4 phải (C2) |
| Thủy | 13 | 57×94 | cao 60–68 | 24% | 39% | Quá cỡ; dải lụa và váy lệch màu, viền nhạt |
| Thỏ | 13 | 62×75 | 64×64 | 0% | 50% | Dễ thương, đúng hướng. Quá cỡ |
| Phong Lang | 13 | 100×93 | 96×96 | 11% | 66% | Ngầu, hơi lệch "đáng sợ dễ thương". Vừa sát khung |
| Khung UI | 6,5 | 383×255 (đã tách 9 mảnh) | bảng UI 45 màu | 0% | (UI viền đồng) | **ĐẠT, dùng thật.** Đã xóa logo Gemini ở góc |
| Bình máu | 17,2 | 16×22 | 32×32 | 30% | 36% | Trượt màu (kính, đỏ) |
| Trúc Cơ Đan | 17,25 | 17×15 | 32×32 | 0% | 0% | Trượt: không viền tối, hào quang mờ |
| Kiếm sắt | 17,2 | 22×22 | 32×32 | 0% | 90% | **ĐẠT, dùng thật** |
| Đá cường hóa | 17,2 | 13×22 | 32×32 | 32% | 48% | Trượt màu (tím lam) |
| Lừa xám | 17,15 | 23×22 | 32×32 | 0% | 83% | **ĐẠT, dùng thật** |
| Góc map | (không dò được) | – | tileset 64 | – | – | Chỉ tham khảo: lưới đen vẽ dính vào ảnh, logo Gemini, không cắt thành tileset được. Vách 2 ô, bóng, suối đúng tinh thần |

## Quyết định (Q105)

1. **Phong cách ĐẠT → khóa làm mẫu chuẩn** (`mau_chuan/`): màu phái, nét cổ trang, viền tối, độ chi tiết. Mọi ảnh sau so cạnh các ảnh này.
2. **Dùng thật ngay:** khung UI (`ui_kit_dot0.png`), icon kiếm sắt, icon lừa xám (đã đặt vào khung 32×32).
3. **Vẽ lại:**
   - Nhân vật và quái: vẽ thành **tờ bộ phận theo khuôn**, đúng cỡ (`nhan_vat_ghep_xuong.md`).
   - Bình máu, đan, đá: vẽ lại theo đúng bảng màu.
   - Map: tileset theo khuôn ô 64.
4. Gemini tự chấm "đạt hết" trong khi đo thấy 8/12 mục trượt → **không dùng tự chấm của AI**. Luôn đo bằng máy + chấm cạnh mẫu chuẩn.
