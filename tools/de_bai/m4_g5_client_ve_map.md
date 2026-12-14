# Việc M4-G5: client vẽ map từ bố cục (tilemap nhiều tầng, vách, trang trí, không khí), va chạm dự đoán, NPC đứng trên map

Đã có: `Shared/Map/MapLayout.cs` (`Parse`, `GetKind`, `GetTier`, `Objects`, `ToCollisionGrid`), `MapCellKind`, `MapObjectKind`, `MapObjectPlacement`, `MoveCollision` (`Slide`, `CanStand`, `BodyHalfExtent`); 12 file `Assets/_MainProject/Resources/Maps/MAP_*.txt` (TextAsset); server đã chặn va chạm và có cổng, `NPC_TELEPORT`, `EntityView.Rank/SizeBp`.
Đọc: `Client/World/WorldView.cs` (`ApplyMap`, `_ground` nền tạm, `SetupCamera`, `ChangeMap`, dự đoán `PredictLocal`), `Client/World/EntityAvatar.cs` (`PredictLocal`, `SetMapSize`, sắp lớp vẽ theo y), `Client/World/PlaceholderSprites.cs` (cách sinh sprite tạm bằng code, PPU 64), `Client/Data/ClientData.cs` + `ClientNpcRow.cs` (npc.csv), `Client/Skill/SkillVfx.cs` (Particle System bằng code), `tools/chep_du_lieu_client.py`.
Thiết kế: `docs/gdd/thiet_ke_map_lop1.md` §0 (M1–M9), §14; `docs/gdd/data/map_thong_so_lop1.csv` (`mau_chu_dao`, `lop_phu`, `khong_khi`), `thiet_ke_map_lop2.md` dòng `MAP_910`; `docs/gdd/22_style_vfx_am_thanh.md` §1.1–1.2 (chỉ dùng 40 màu + 6 màu môi trường); `docs/gdd/art_bible_lop1.md` (ánh sáng từ trên-trái, viền 1 px).
Luật Unity (CLAUDE.md Phần B): `GULogger`, không `using` thừa, không hàm lồng, `_camelCase`, một public type một file, không tạo `.meta` (Unity tự sinh), không sửa scene/prefab (dựng bằng code như các phần hiện có), không cấp phát trong `Update`.

Chưa có ảnh thật: **mọi hình là ảnh tạm sinh bằng code, đúng kích thước theo ô, tên đúng `asset_id`** để sau thay ảnh không sửa code (CLAUDE.md §7). Một chỗ tra ảnh: `Client/Map/MapSprites.cs` – `Sprite Get(string assetId, int wCells, int hCells, MapObjectKind kind, Color[] palette)`: trước hết thử `Resources.Load<Sprite>($"Art/Map/{assetId}")`, không có thì sinh ảnh tạm và cache theo khóa.

## 1. Dữ liệu client
- Thêm `map_thong_so_lop1.csv`, `map_gate.csv`, `material.csv`, `npc_dialogue.csv`, `quest.csv`, `quest_objective.csv`, `tan_hon_loi.csv`, `mob.csv`, `boss.csv`, `mob_skill.csv` vào `DANH_SACH` của `tools/chep_du_lieu_client.py` (Claude chạy). `map_thong_so_lop2.csv` cho `MAP_910` (nếu có dòng; không có thì dùng màu ghi trong thiết kế lớp 2 đặt sẵn trong code làm dự phòng có chú thích).
- `ClientData`: `MapTheme(mapId)` → `ClientMapTheme { Color[] Palette (parse `#RRGGBB` cách nhau dấu cách), string OverlayText, Color OverlayColor, float OverlayAlpha (lấy số % trong `lop_phu`, "Không" = 0), string Ambient }`; `GatesOf(mapId)` (cả chiều ngược khi `hai_chieu=1`); `ItemName` nhận cả `material.csv` (MAT_*) khi `item.csv` không có.

## 2. `Client/Map/MapView.cs` (MonoBehaviour, tạo trong `WorldView.Start`, thay `_ground` nền tạm)
- `Load(string mapId)`: đọc `Resources.Load<TextAsset>($"Maps/{mapId}")` → `MapLayout.Parse`. Không có file → giữ nền phẳng cũ (map lớp 2) và `GULogger.Warning`.
- `public CollisionGrid Grid` cho dự đoán di chuyển.
- Đổi trục: ô CSV (x, y) → ô thế giới (x, H−1−y); 1 ô = 1 unit, gốc dưới-trái (như server).
- **Tilemap** (`UnityEngine.Tilemaps`, một `Grid` + các `Tilemap` con, dựng bằng code, `Tile` tạo bằng `ScriptableObject.CreateInstance<Tile>()` với sprite tạm 64×64):
  1. Nền: theo loại ô + tầng. Mỗi loại có ≥ 4 biến thể (đốm, cỏ, sỏi khác nhau) chọn bằng hash (x, y) – không có khối trơn lặp lại (M4). Tầng cao hơn sáng hơn một bậc màu trong bảng (đỉnh vách sáng). Màu lấy từ `Palette` của map (màu 1–2 cho nền, 3 cho đường/đất, màu nước `#3FA9F5`/`#BFE3F2`, vực `#1B1B24`).
  2. Đường `=` / sân `:` / lối nối `/` (bậc đá có sọc ngang) / cầu `H` (ván gỗ `#8B5E34`).
  3. Vách `#`: mặt vách tối (2 sắc đá tối trong bảng), mép trên sáng 1 px, **bóng đổ** 1 ô xuống tầng dưới (Tilemap riêng, màu `#1B1B24` alpha 35%) (M1).
  4. Nước: 2 frame nhấp nháy (đổi sprite mỗi 0,5 giây bằng `AnimatedTile` tự viết hoặc đổi màu Tilemap – chọn cách nhẹ).
  - Thứ tự vẽ: nền < bóng < vật thấp < nhân vật/vật cao (sắp theo y như `EntityAvatar`) < tiền cảnh.
- **Vật thể** (`MapObjectPlacement`), SpriteRenderer pool theo map:
  - `LANDMARK`/`BIMAT`: ảnh tạm đúng `rong_o × cao_o` ô: khối có viền 1 px, mái / tán / thân đơn giản theo tên (chứa `NHA`, `DIEN`, `CONG`, `LAU`… → mái ngói `#2F4858` + cột `#7A2E2E`; `CO_THU`, `CAY` → tán tròn lá + thân; `CAU` → ván; khác → khối đá). Chữ tên asset nhỏ ở giữa (TextMesh tạm) để biết đang thiếu ảnh gì. Pivot giữa đáy; sắp lớp theo y chân.
  - `CAO` (tán cây / mái): đi sau thì mờ 50% (M4) – kiểm hộp chân nhân vật mình nằm trong vùng hình của vật và y nhân vật > y chân vật; lerp alpha 0,15 giây.
  - `THAP`: bụi / đá / hoa nhỏ 0,5–1 ô.
  - `NEN_XA`: nền xa parallax (M9): SpriteRenderer lớn phía sau mọi thứ, di chuyển theo camera với hệ số 0,2 (núi / khe nứt). Thêm một lớp trời gradient theo màu cuối của `Palette`.
  - `TIEN_CANH`: lá / cành mờ (alpha 60%) trước mọi thứ, parallax 1,15.
- **Không khí (M6):** lớp phủ toàn màn (SpriteRenderer theo camera) màu + % theo `lop_phu`. Hạt nền bằng Particle System code (như `SkillVfx`) theo từ khóa trong `khong_khi`: khói / sương → hạt to mờ trôi chậm; lá / bồ công anh / tro → hạt nhỏ rơi chéo; tuyết → hạt trắng rơi; đom đóm / mạch linh khí → hạt sáng nhấp nháy. Bám camera, tối đa 60 hạt.
- **Mê Vụ Lâm (`MAP_103`) sương nhìn 6 ô:** một sprite mặt nạ tối dần ngoài bán kính 6 ô quanh nhân vật (hình tròn mềm) – đơn giản.
- `Clear()` khi đổi map: trả pool, hủy Tilemap cũ.

## 3. Di chuyển dự đoán có va chạm
`EntityAvatar.PredictLocal` (chỉ nhân vật mình) dùng `MoveCollision.Slide(grid, …)` với `Grid` của `MapView` để không chạy xuyên vách rồi bị kéo lại. Camera kẹp trong biên map.

## 4. NPC trên map – `Client/World/NpcView.cs`
- Khi vào map: dựng mọi NPC của map trong `npc.csv` (trừ dòng có `hien_khi_quest` – ẩn cho tới khi G6 bật), dáng người tạm (dùng rig người như quái hiện tại nếu tiện, không thì khối người tạm 1×1,5 ô), quay theo `huong`, tên trên đầu màu vàng nhạt, chức năng nhỏ dưới tên (`Cửa hàng`, `Truyền tống`, `Nhiệm vụ`…). Đứng yên, thở nhẹ (scale y ±2%).
- Public: `IReadOnlyList<NpcView> Npcs`, `NpcView FindNearest(Vector2 pos, float range)`, `SetQuestMark(npcId, byte mark)` (0 không, 1 "!" vàng, 2 "?" vàng, 3 "?" xám) để G6 gắn dấu nhiệm vụ.
- Cổng: vẽ cổng tại ô `map_gate` phía map hiện tại: cột sáng nhạt + mũi tên hướng `huong_a` + tên map đích nhỏ; cổng thiếu cấp (`level_mo` > cấp mình) màu xám có "Cấp N".

## 5. Kiểm tay (Claude làm)
Vào 12 map bằng `/tp`: không lỗi console, thấy vách + bóng, đường, landmark, trang trí, không khí; chạy vào vách không xuyên; đi sau tán cây thì tán mờ.

Không sửa server. Không tạo `.meta`. Không chạy Unity (Claude biên dịch và chạy thử).
