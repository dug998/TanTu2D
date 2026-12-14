# Việc M2-G2: gói tin chiêu, buff, linh lực, chọn phái (Game.Shared) + test

Giao thức: `docs/gdd/27_giao_thuc.md` (mục Chiến đấu, Kỹ năng). Mẫu: `Assets/_MainProject/Scripts/Shared/Net/Messages/KiepWave.cs`, `KiepPick.cs`, `KiepCardOffer.cs` (struct trong mảng), `PlayerInfo.cs`. Test mẫu: `server/Game.Tests/MessageRoundTripTests.cs` hàm `RoundTrip_KiepMessages_PreserveAllFields` (dùng `DecodeRoundTrip`).
Namespace `Game.Shared.Net.Messages`, mỗi public type 1 file, field public như mẫu, `Write`/`Read` theo đúng thứ tự khai báo. Mảng ghi độ dài int16 rồi từng phần tử như các mẫu; null khi ghi = mảng rỗng.

## 1. `Op.cs` – thêm hằng (giữ nguyên các hằng cũ, đặt nhóm sau `Revive` / trước `CultivationUpdate`):
`Cast = "CAST"`, `CastStart = "CAST_START"`, `BuffUpdate = "BUFF_UPDATE"`, `MpUpdate = "MP_UPDATE"`, `SectChoose = "SECT_CHOOSE"`.

## 2. Kiểu mới
- `CastReq` (C→S, op CAST): `string SkillId; long TargetId` (0 = không)`; float X; float Y` (điểm ngắm, chiêu POINT)`; int Seq`.
- `CastOk` (S→C, op CAST_OK): `int Seq; string SkillId; int CdMs; long Mp; long MpMax`.
- `CastStart` (S→C, op CAST_START, phát cho mọi người trong map): `long CasterId; string SkillId; long TargetId; float FromX; float FromY; float ToX; float ToY` (điểm đích: vị trí mục tiêu / điểm ngắm / điểm cuối lướt)`; float DirX; float DirY; int CastMs` (vận chiêu, 0 = tức thì)`; int HitDelayMs` (thời điểm trúng sau khi bắt đầu, để client khớp số bay)`.
- `BuffOp` enum : byte `{ Add = 0, Refresh = 1, Remove = 2 }`.
- `BuffUpdate` (S→C): `long EntityId; string BuffId; byte Stack; int RemainMs; BuffOp Op`.
- `MpUpdate` (S→C, chỉ gửi chủ): `long Mp; long MpMax`.
- `SkillSlot` (struct): `string SkillId; byte Level; int CdRemainMs`.
- `SectChooseReq` (C→S, op SECT_CHOOSE): `string SectId`.
- `SectChooseOk` (S→C, op SECT_CHOOSE_OK): `string SectId; SkillSlot[] Skills; long Mp; long MpMax`.

## 3. `PlayerInfo.cs` – thêm vào CUỐI (sau `SpeedTilesPerSec`), cả Write và Read:
`long Mp; long MpMax; SkillSlot[] Skills`.

## 4. `ErrorCode.cs` – thêm (theo mẫu các hằng có sẵn): `HoiChieu = "HOI_CHIEU"` (nếu đã có `DangHoiChieu` thì vẫn thêm `HoiChieu` riêng cho chiêu), `ThieuLinhLuc = "THIEU_LINH_LUC"`, `BiKhongChe = "BI_KHONG_CHE"`, `ChuaHocChieu = "CHUA_HOC_CHIEU"`, `DaCoPhai = "DA_CO_PHAI"`, `PhaiChuaMo = "PHAI_CHUA_MO"`, `XaBanTuyen = "XA_BAN_TUYEN"`. Bỏ qua hằng nào đã tồn tại.

## 5. Test – thêm hàm `RoundTrip_SkillMessages_PreserveAllFields` vào `MessageRoundTripTests.cs`
Round-trip đủ: CastReq, CastOk, CastStart, BuffUpdate (cả 3 BuffOp), MpUpdate, SectChooseReq, SectChooseOk (2 SkillSlot), và PlayerInfo có Mp/MpMax/Skills (kiểm cả trường cũ vẫn đúng). Mỗi trường một Assert. Nếu đã có test PlayerInfo cũ dựng PlayerInfo thì cập nhật cho đủ trường mới (Skills null → đọc ra mảng rỗng).

Không sửa file nào khác ngoài: `Op.cs`, `ErrorCode.cs`, `PlayerInfo.cs`, các file mới trong `Messages/`, `MessageRoundTripTests.cs`. Không tạo `.meta`.
