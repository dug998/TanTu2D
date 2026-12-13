# Việc M1b-1: gói tin chiến đấu + nạp dữ liệu quái

Đọc trước: `docs/gdd/27_giao_thuc.md` (dòng `ATTACK`, `DAMAGE`, `DEATH`, `REVIVE`), mẫu gói tin `Assets/_MainProject/Scripts/Shared/Net/Messages/EntityDespawn.cs`, `Assets/_MainProject/Scripts/Shared/Net/Op.cs`, `server/Game.Server/Data/StaticData.cs`, `server/Game.Server/Data/MapDef.cs`, `docs/gdd/data/mob.csv`, `mob_rank.csv`, `spawn.csv`, test mẫu `server/Game.Tests/MessageRoundTripTests.cs`.

## Phần 1 – gói tin (Shared, C# thuần, C# 9, một public type mỗi file)
Tạo trong `Assets/_MainProject/Scripts/Shared/Net/Messages/` (namespace `Game.Shared.Net.Messages`), cùng kiểu `IMessage` như EntityDespawn:
- `AttackReq` (C→S): `long TargetId`.
- `DamageKind.cs` enum byte theo file 27: `Thuong=0, Bao=1, Khac=2, BiKhac=3, Dot=4, Ne=5, Mien=6, Chan=7, Hoi=8`.
- `DamageMsg` (S→C): `long SrcId, DstId, Value; DamageKind Kind; sbyte Elem; long HpAfter; sbyte HitIndex`.
- `ReviveMode.cs` enum byte: `DiemHoiSinh=0, TaiCho=1`.
- `DeathMsg` (S→C): `long EntityId, KillerId; ReviveMode[] ReviveOptions` (ghi độ dài bằng 1 byte rồi từng phần tử).
- `ReviveReq` (C→S): `ReviveMode Mode`.
Thêm vào `Op.cs` các hằng: `Attack = "ATTACK"`, `Damage = "DAMAGE"`, `Death = "DEATH"`, `Revive = "REVIVE"` (chỉ thêm dòng, không đổi dòng cũ).

## Phần 2 – dữ liệu quái (server)
Tạo trong `server/Game.Server/Data/` (namespace `Game.Server.Data`):
- `MobDef.cs`: `Id, MapId, Level, He (string), AiProfile, Hp (long), Cong (int), Thu (int), TuVi (long), KichThuocBp (int), Ten`.
- `SpawnDef.cs`: `MapId, Khu, TamX, TamY, BanKinh, MobId, SoCon, HoiSinhGiay, Tang`.
Sửa `StaticData.cs` (chỉ THÊM): nạp bảng `mob` và `spawn` từ MySQL theo đúng kiểu code đang có (cột như CSV; `_ten` là tên hiển thị); thêm `TryGetMob(string id, out MobDef)`, `IReadOnlyList<SpawnDef> SpawnsOf(string mapId)` (map không có thì danh sách rỗng), `MobCount`. Cột NULL đọc thành 0 / chuỗi rỗng.

## Test
Thêm test round-trip cho 4 gói mới vào file MỚI `server/Game.Tests/CombatMessageTests.cs` (cùng kiểu helper với MessageRoundTripTests; DeathMsg thử mảng 0 và 2 phần tử). Không test StaticData (cần DB).

## Báo cáo cuối
Danh sách file, tóm tắt thay đổi StaticData.
