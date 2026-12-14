# Việc G1: gói tin Thiên Kiếp (KIEP_*) + test round-trip

Mẫu cần chép phong cách: `Assets/_MainProject/Scripts/Shared/Net/Messages/PhaChuongPreviewOk.cs`, `PhaChuongDoReq.cs`, `PhaChuongDoOk.cs`, `PhaChuongLine.cs`, `CultivationUpdate.cs`; `Assets/_MainProject/Scripts/Shared/Net/Op.cs`; test mẫu `server/Game.Tests/MessageRoundTripTests.cs` (hàm `RoundTrip_CultivationMessages_PreserveAllFields`, helper `DecodeRoundTrip`).
Kiểu ghi/đọc: `IByteWriter`/`IByteReader` (WriteByte/WriteBool/WriteInt32/WriteString…); int64 dùng extension `WriteInt64`/`ReadInt64` (namespace `Game.Shared.Serialization`). Mảng: ghi độ dài bằng 1 byte rồi từng phần tử (giống PhaChuongPreviewOk). Mảng null khi ghi coi như rỗng; khi đọc mảng rỗng dùng `Array.Empty<T>()`.

## 1. Thêm vào `Op.cs` (ngay dưới `PhaChuongDo`)
```
public const string KiepPreview = "KIEP_PREVIEW";
public const string KiepStart = "KIEP_START";
public const string KiepWave = "KIEP_WAVE";
public const string KiepPick = "KIEP_PICK";
public const string KiepResult = "KIEP_RESULT";
```

## 2. Tạo file mới trong `Assets/_MainProject/Scripts/Shared/Net/Messages/` (namespace `Game.Shared.Net.Messages`, mỗi type 1 file, có `/// <summary>` tiếng Việt)
1. `KiepDanger.cs` — `public enum KiepDanger : byte { AnToan = 0, NguyHiem = 1, RatNguyHiem = 2 }`.
2. `KiepCardOffer.cs` — `public struct KiepCardOffer { public string CardId; public bool Recommended; }`.
3. `KiepSupportReq.cs` — class `KiepSupportReq : IMessage`, dùng chung cho KIEP_PREVIEW và KIEP_START (C→S): `public string[] SupportItems = Array.Empty<string>();`.
4. `KiepPreviewOk.cs` — KIEP_PREVIEW_OK S→C: `bool DuDan; int KhaNangBp; string[] HoTro; string DanId; byte SoDot; int KhangLoiBp;` (ghi theo đúng thứ tự khai báo).
5. `KiepWave.cs` — KIEP_WAVE S→C, thứ tự: `byte Wave; long Hp; long HpMax; long DmgMin; long DmgMax; KiepDanger Danger (ghi 1 byte); KiepCardOffer[] Cards (mỗi thẻ: string CardId, bool Recommended); int DeadlineMs; string[] Effects; byte TotalWaves; byte Bolts;`.
6. `KiepPick.cs` — KIEP_PICK C→S: `byte Wave; byte CardIndex;`.
7. `KiepResult.cs` — KIEP_RESULT S→C: `byte Wave; long[] Hits; long HpAfter; string Log; bool Finished; bool Success; byte Blocked;` (Hits: độ dài 1 byte rồi từng int64).

## 3. Test
Trong `server/Game.Tests/MessageRoundTripTests.cs` thêm 1 `[Fact] public void RoundTrip_KiepMessages_PreserveAllFields()` đặt ngay sau `RoundTrip_CultivationMessages_PreserveAllFields`, kiểm đủ mọi trường của cả 6 lớp trên (op dùng: `Op.KiepPreview` cho KiepSupportReq, `Op.Ok(Op.KiepPreview)` cho KiepPreviewOk, `Op.KiepWave`, `Op.KiepPick`, `Op.KiepResult`), có ít nhất 1 ca mảng rỗng (Hits rỗng). Thêm `using` cần thiết nếu thiếu, không thêm thừa.

Chỉ sửa/tạo: Op.cs, 7 file mới ở trên, MessageRoundTripTests.cs. Không tạo file .meta.
