# A0 – Nhân vật ghép xương: thiết kế kỹ thuật (hợp đồng chung)

Nguồn: `docs/gdd/nhan_vat_ghep_xuong.md`, skill `tt-nhan-vat-ghep-xuong`. File này chốt **định dạng dữ liệu** để nhiều người (Claude, Gemini) làm song song. Đổi định dạng → sửa file này trước.

## 1. Hệ tọa độ
- Khung nhân vật 96×96 px, gốc ảnh **góc trên trái, y hướng xuống** (như PIL). Nhân vật cao 64 px, chân chạm y = 92, tâm chân (48,92) = xương `goc`.
- Unity: 64 px = 1 unit. Đổi điểm ảnh (x,y) → vị trí so với `goc`: `((x-48)/64, (92-y)/64)`.
- Góc xoay: độ, **dương = ngược chiều kim đồng hồ** (như Unity). Nhân vật nhìn **sang phải**; quay trái = lật `scale.x = -1` ở gốc.

## 2. File khuôn đầu vào (người viết tay): `tools/khuon/<ma>_spec.json`

```json
{
  "ma": "KHUON_NV",
  "khung": [96, 96],
  "o": [48, 48],           // cỡ 1 ô trên tờ bộ phận
  "luoi": [4, 4],          // cột × hàng → tờ 192×192
  "xuong": [ {"ten": "goc", "cha": "", "x": 48, "y": 92}, ... ],   // cha đứng trước con
  "o_gan": [ {"ten": "O_TAY_P", "xuong": "co_tay_P", "x": 59, "y": 72}, ... ],
  "bo_phan": [
    {"ten": "dau", "xuong": "dau", "z": 11, "mau": "#C9C3B8",
     "hinh": {"loai": "elip", "x": 36, "y": 28, "w": 26, "h": 27}},
    {"ten": "tay_ao_tren_P", "xuong": "vai_P", "z": 13, "mau": "#9A948A",
     "hinh": {"loai": "doan", "tu": [52,57], "den": [56,64], "day": 5}}
  ]
}
```
- `hinh.loai`: `chu_nhat` (x,y,w,h) · `elip` (x,y,w,h – khung bao) · `doan` (đoạn thẳng `tu`→`den`, độ dày `day`, đầu tròn) · `da_giac` (`diem`: [[x,y],...]).
- **Chấm khớp** của bộ phận = vị trí xương nó gắn (`xuong`). Bộ phận thứ i (theo thứ tự mảng) nằm ở ô i: cột = i % 4, hàng = i // 4.
- `z`: thứ tự vẽ, lớn = phía trước. Màu `mau` chỉ dùng cho khuôn (mỗi bộ phận một màu).

## 3. File khuôn đầu ra (máy sinh): `tools/khuon_<ma_thuong>.json` và bản chép `Assets/_MainProject/Resources/Rig/<ma_thuong>.json`
Ví dụ `tools/khuon_nv.json`. Định dạng **dùng được với Unity `JsonUtility`** (không dictionary, không mảng lồng mảng):

```json
{
  "ma": "KHUON_NV", "khungW": 96, "khungH": 96, "oW": 48, "oH": 48, "cot": 4, "hang": 4,
  "xuong":  [ {"ten": "hong", "cha": "goc", "x": 48, "y": 72} ],
  "oGan":   [ {"ten": "O_TAY_P", "xuong": "co_tay_P", "x": 59, "y": 72} ],
  "boPhan": [ {"ten": "dau", "xuong": "dau", "z": 11,
               "oX": 0, "oY": 0,          // góc trên trái của ô trên tờ (px, y xuống)
               "khopX": 24, "khopY": 40,  // chấm khớp, tính trong ô (px, y xuống)
               "khungX": 36, "khungY": 28, "rong": 26, "cao": 27 } ]  // khung bao hình trong khung 96×96
}
```
- Đặt hình vào ô: dời nguyên khối sao cho **tâm khung bao trùng tâm ô** (làm tròn xuống), không co giãn. Hình lớn hơn ô 2 px lề → báo lỗi.
- `khopX/Y` = (vị trí xương − góc khung bao) + độ dời. Unity cắt sprite bằng ô, pivot = khớp.

## 4. Ảnh khuôn (máy sinh) – PNG nền trong suốt, không khử răng cưa
- `khuon_<ma>.png` 96×96: ghép mọi bộ phận theo `z`, đúng dáng chữ A, mỗi bộ phận màu riêng, viền 1 px `#4A4741`.
- `khuon_<ma>_bo_phan.png` 192×192 (4×4 ô 48): mỗi ô viền 1 px `#6E6A63`, tên bộ phận chữ pixel nhỏ ở mép trên (font bitmap 3×5 tự vẽ, màu `#9A948A`, cắt bớt nếu dài), hình bộ phận, **chấm khớp 1 px màu `#F0533A`** ở `khop`. Ô thừa để trống.
- Bản chép cho khách hàng gửi Gemini: `ref/khuon/` (cả 2 ảnh).
- Bản xám tạm cho game: `Assets/_MainProject/Resources/Rig/BoPhan/XAM_<ma>.png` = tờ bộ phận **không có viền, chữ, chấm**, mọi bộ phận tô xám theo bảng: thân `#C9C3B8`, tay/chân `#9A948A`, đầu `#E6E6E6`, tóc/vạt `#6E6A63`, viền 1 px `#4A4741`.

## 5. Tờ bộ phận thật (Gemini vẽ) → `tools/cat_bo_phan.py`
`python tools/cat_bo_phan.py <anh.png> --khuon tools/khuon_nv.json [--ra Assets/_MainProject/Resources/Rig/BoPhan] [--ma CHR_KIM_M_T1]`
1. Ảnh khác 192×192 → chạy `tools/khoa_style.py` để đưa về lưới pixel gốc (xem cách gọi trong file đó), rồi kiểm lại cỡ.
2. Mỗi ô: tìm chấm `#F0533A` (sai số màu ≤ 24 mỗi kênh). Lệch so với `khop` > 2 px → **trượt** ô đó. Không thấy chấm → cảnh báo, dùng `khop` khuôn.
3. Xóa chấm (thay bằng màu trung bình 4 điểm kề không trong suốt, hoặc trong suốt).
4. Ghi `<ra>/<ma>.png` (192×192, đã sạch) + `<ra>/<ma>.bao_cao.json` (`{"ma":..,"dat":true/false,"o":[{"ten":..,"lech":[dx,dy],"dat":..}]}`). In tóm tắt, mã thoát 1 nếu có ô trượt.

## 6. Hoạt ảnh: `Assets/_MainProject/Resources/Rig/anim_<ma_thuong>.json` (JsonUtility)
```json
{ "fps": 12,
  "clip": [
    { "ten": "run", "soKhung": 8, "lap": true,
      "kenh": [ {"xuong": "dui_P", "loai": "xoay", "khoa": [ {"k": 0, "v": 30}, {"k": 4, "v": -30}, {"k": 8, "v": 30} ]},
                {"xuong": "goc",   "loai": "y",    "khoa": [ {"k": 0, "v": 0}, {"k": 2, "v": 2}, {"k": 4, "v": 0} ]} ],
      "suKien": [ {"k": 3, "ten": "trung"} ] } ] }
```
- `loai`: `xoay` (độ, cộng vào góc gốc 0) · `x` / `y` (dời, **pixel**, y dương = lên). Giữa 2 khóa nội suy tuyến tính; vị trí làm tròn về số nguyên pixel. Khung cuối = `soKhung` (bằng khung 0 nếu lặp).
- Chạy theo bước 1/12 giây (không mượt giữa khung – đúng chất pixel).
- 8 clip bắt buộc: `idle` (lặp, thở ±1 px), `run` (lặp, nhún 2 px, tay chân đánh ngược pha), `attack` (một lần, vung tay P, `suKien` "trung" ở khung đỉnh), `cast` (một lần, 2 tay đưa ra trước), `hurt` (một lần, ngửa ra sau), `die` (một lần, ngã ra sau, giữ khung cuối), `meditate` (lặp, ngồi khoanh – hạ `goc` y, gập `dui`), `ride` (lặp, ngồi – như meditate nhưng chân buông, nhún theo tọa kỵ).
- Giới hạn: tay (`vai_*`, `khuyu_*`) **|góc| ≤ 60°**. Xương lò xo (`toc_sau_1`, `vat_truoc_1`, `vat_sau_1`) **không** có kênh – do mã lò xo xử lý.

## 7. Unity runtime – `Assets/_MainProject/Scripts/Client/Rig/` (namespace `Game.Client.Rig`)
| Kiểu | Việc |
| --- | --- |
| `RigDef`, `RigBoneDef`, `RigSocketDef`, `RigPartDef` | `[Serializable]` khớp §3. `RigDef.Load(string ma)` đọc `Resources/Rig/<ma>`. |
| `RigAnimDef`, `RigClipDef`, `RigChannelDef`, `RigKeyDef`, `RigEventDef` | `[Serializable]` khớp §6. |
| `PartSheet` | Từ `Texture2D` tờ bộ phận + `RigDef` → `Sprite` từng bộ phận (`Sprite.Create`, rect = ô, pivot = khớp, PPU 64, `FilterMode.Point`). Cache theo mã. |
| `CharacterRig` (MonoBehaviour) | Dựng cây xương (GameObject), `SpriteRenderer` mỗi bộ phận (sortingOrder = gốc + z), ổ gắn. `SetSheet(PartSheet)` = Sprite Swap cả bộ; `SetTint(Color)`; `SetFacingRight(bool)`; `GetSocket(string)`; `SetSortingBase(int)`. |
| `RigAnimator` (MonoBehaviour) | `Play(string clip, bool restart=false)`, bước 12 fps, `event Action<string> EventFired`, clip một lần xong tự về `idle` (trừ `die`). |
| `SpringBone` (MonoBehaviour) | Gắn xương lò xo: góc = −k × vận tốc ngang của gốc (đã nhân hướng mặt), lò xo tắt dần, kẹp ±35°. |
| `AppearanceEffects` (MonoBehaviour) | Nhận danh sách `hu_id`, tối đa 3 theo `uu_tien` (nhỏ = trước), gắn hiệu ứng hạt tạm vào ổ. Lớp 1: `HU_VK_8`, `HU_DU_BO`, `HU_DOT_PHA` (theo `hieu_ung_ngoai_hinh.csv`). |
- Không dùng `UnityEngine.Debug` (dùng `GULogger`), không LINQ / cấp phát trong `Update`.

## 8. Camera
URP 2D Renderer + `PixelPerfectCamera` (Assets PPU 64, ref **1280×720**, Grid Snapping = **Upscale Render Texture**). Ref 1280×720 (không phải 640×360) để giữ khung nhìn M0 và khung UI 1280×720 – xem TU_QUYET.
