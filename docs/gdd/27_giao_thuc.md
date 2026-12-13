# 27 – Đặc tả gói tin client ↔ server

> Phụ thuộc: 21. Mọi lệnh client gửi và sự kiện server đẩy. Bản offline truyền object trong bộ nhớ theo đúng cấu trúc này; bản online tuần tự hóa (MessagePack hoặc Protobuf).

## 1. Vỏ gói tin

| Trường | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `op` | string | Tên lệnh, ví dụ `CAST` |
| `seq` | int32 | Số thứ tự tăng dần do client đặt (lệnh C→S); server trả lại trong kết quả hoặc `ERROR` |
| `t` | int64 | Thời điểm gửi (ms, UTC) |
| `body` | object | Các trường của lệnh |

- Mỗi lệnh C→S nhận đúng một phản hồi: `<OP>_OK` hoặc `ERROR` (cùng `seq`). Lệnh không cần dữ liệu trả về thì `_OK` rỗng.
- Server bỏ qua lệnh trùng `seq` trong 30 giây (chống bấm trùng).
- Giới hạn tần suất mỗi lệnh (ví dụ `CAST` 10/giây, `CHAT_SEND` theo giãn cách kênh); vượt thì trả `ERROR{code: QUA_NHANH}`.
- Số tiền, tu vi: int64. Tỉ lệ: int32 đơn vị 1/100%. Tọa độ: float theo ô.

## 2. Kiểu dùng chung

| Kiểu | Trường |
| --- | --- |
| `CharBrief` | `id:int64, name:string, sect:string?, level:int8, outfit_tier:int8, last_login:int64` |
| `PlayerFull` | `id, name, gender, hair_color, sect, chantruyen, level, tu_vi, tich_tru, tuoi, potential{4}, skills:[{id,lv,slot}], equip:ItemView[], currencies:map, buffs:BuffView[], pk_mode, sat_khi, guild:GuildBrief?, title_id, display:DisplaySet` |
| `EntityView` | `id:int64, kind:enum(PLAYER,MOB,NPC,PET,SUMMON,GROUND_ITEM), template_id:string, name:string, x, y, dir, hp, hp_max, level, elem:int8, display:DisplaySet?, flags:int32` |
| `DisplaySet` | `outfit:string, weapon:string, weapon_glow:int8, aura_foot:string?, aura_body:string?, wing:string?, title:string?, name_frame:string?, name_fx:string?, trail:string?, mount:string?, pet:string?, sect_badge:int8, accessory:string?` |
| `ItemView` | `uid:int64, item_id:string, qty:int16, locked:bool, bound:bool, expire_at:int64?, enhance:int8, quality:int8, lines:[{stat,value,refine}], special:string?, sockets:string[]` |
| `MapEnter` | `map_id:string, channel:int8, x, y, day_night:enum?, weather:string?` |
| `ChannelInfo` | `channel:int8, load:enum(VANG,VUA,DONG,DAY), friends:int16, guild:int16` |
| `CardOffer` | `card_id:string, recommended:bool, effect_args:map` |
| `BuffView` | `buff_id, stack, remain_ms` |
| `MarketFilter` | `kind, quality_min, realm, sect, slot, enhance_min, line_stat?, text?` |
| `AfkSettings` | Các trường ở file 20, mục 3.1 |
| `Action` | `kind:enum(TELEPORT,OPEN_UI,AUTO_PATH), arg:string` |

## 3. Danh sách lệnh


### Kết nối

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `HELLO` | C→S | client_version:string, device_id:string, lang:string | Mở phiên. Server trả `HELLO_OK{server_time:int64, config_hash:string}` hoặc lỗi `PHIEN_BAN_CU` |
| `LOGIN` | C→S | account_token:string | Bản offline bỏ qua |
| `CHAR_LIST` | C→S | — | Trả `CHAR_LIST_OK{chars:CharBrief[]}` |
| `CHAR_CREATE` | C→S | name:string(2–12), gender:enum(M,F), hair_color:int8(0–5) | Lỗi `TEN_TRUNG`, `TEN_CAM`, `HET_SLOT` |
| `CHAR_ENTER` | C→S | char_id:int64 | Trả `ENTER_OK{player:PlayerFull, map:MapEnter}` |
| `PING` | C↔S | t:int64 | Đo độ trễ mỗi 5 giây |

### Di chuyển

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `MOVE_INPUT` | C→S | dir:int8(0–7, 255=dừng), seq:int32 | 8 hướng; gửi khi đổi hướng. Server tính vị trí |
| `MOVE_TO` | C→S | x:float, y:float | Chạm bản đồ; server tìm đường |
| `AUTO_PATH` | C→S | target_kind:enum(MAP,NPC,QUEST), target_id:string | Tự đi tới |
| `ENTITY_MOVE` | S→C | entity_id:int64, x:float, y:float, dir:int8, speed:float, t:int64 | Gửi cho người trong tầm nhìn, 10 lần/giây |
| `ENTITY_SPAWN` | S→C | entity:EntityView | Khi vào tầm nhìn |
| `ENTITY_DESPAWN` | S→C | entity_id:int64, reason:enum(OUT,DEAD,LEAVE) |  |
| `MAP_CHANGE` | S→C | map:MapEnter | Qua cổng, truyền tống |
| `CHANNEL_LIST` | C→S | — | Trả `CHANNEL_LIST_OK{channels:ChannelInfo[30]}` |
| `CHANNEL_SWITCH` | C→S | channel:int8(1–30) | Lỗi `DANG_CHIEN_DAU`, `KHU_DAY`, `HOI_CHIEU` |

### Chiến đấu

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `TARGET_SET` | C→S | entity_id:int64(0=bỏ) |  |
| `ATTACK` | C→S | target_id:int64 | Đánh thường |
| `CAST` | C→S | skill_id:string, target_id:int64?, x:float?, y:float?, seq:int32 | Lỗi `HOI_CHIEU`, `THIEU_LINH_LUC`, `NGOAI_TAM`, `BI_KHONG_CHE` |
| `CAST_START` | S→C | caster_id:int64, skill_id:string, target_id:int64?, x?, y?, cast_ms:int32 | Cho mọi người thấy vận chiêu |
| `DAMAGE` | S→C | src_id:int64, dst_id:int64, value:int64, kind:enum(THUONG,BAO,KHAC,BI_KHAC,DOT,NE,MIEN,CHAN,HOI), elem:int8, hp_after:int64, hit_index:int8 | Một gói cho mỗi lần trúng; client vẽ số bay theo `kind` (file 22, mục 2b) |
| `BUFF_UPDATE` | S→C | entity_id:int64, buff_id:string, stack:int8, remain_ms:int32, op:enum(ADD,REFRESH,REMOVE) |  |
| `DEATH` | S→C | entity_id:int64, killer_id:int64, revive_options:enum[] |  |
| `REVIVE` | C→S | mode:enum(DIEM_HOI_SINH,TAI_CHO) | Tại chỗ cần Hoàn Hồn Phù |
| `PK_SET_MODE` | C→S | mode:enum(HOA_BINH,TO_DOI,GIA_TOC,THIEN_AC,TU_DO) | Lỗi `HOI_CHIEU` |

### Tu luyện

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `CULTIVATION_UPDATE` | S→C | level:int8, tu_vi:int64, tich_tru:int64, tuoi:int32, block:enum(NONE,PHACHUONG,DOKIEP) | Gửi khi đổi |
| `PHACHUONG_PREVIEW` | C→S | — | Trả `{ti_le_goc_bp, cac_dong:[{ten,bp}], ti_le_cuoi_bp}` |
| `PHACHUONG_DO` | C→S | use_ngungkhi:bool | Trả `{thanh_cong:bool, level:int8, tich_luy_bp:int32}` |
| `KIEP_PREVIEW` | C→S | support_items:string[] | Trả `{du_dan:bool, kha_nang_bp:int32, ho_tro:[...]}` |
| `KIEP_START` | C→S | support_items:string[] | Lỗi `THIEU_DAN`, `SAI_NOI`, `TRUNG_VONG_TRAN` |
| `KIEP_WAVE` | S→C | wave:int8(1–6), hp:int64, hp_max:int64, dmg_min:int64, dmg_max:int64, danger:enum(AN_TOAN,NGUY_HIEM,RAT_NGUY_HIEM), cards:CardOffer[4], deadline_ms:int32, effects:string[] |  |
| `KIEP_PICK` | C→S | wave:int8, card_index:int8 |  |
| `KIEP_RESULT` | S→C | wave:int8, hits:int64[], hp_after:int64, log:string, finished:bool, success:bool? |  |
| `POTENTIAL_ADD` | C→S | luc:int16, than:int16, thanphap:int16, cancot:int16 | Lỗi `VUOT_60_PHAN_TRAM` |

### Kỹ năng

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `SKILL_LEARN` | C→S | skill_id:string | Cần bí tịch |
| `SKILL_UPGRADE` | C→S | skill_id:string | Lỗi `VUOT_CAP_CANH_GIOI`, `THIEU_SACH`, `THIEU_DIEM` |
| `SKILL_BIND` | C→S | slot:int8(0–7), skill_id:string |  |
| `CHANTRUYEN_CHOOSE` | C→S | branch:enum(A,B) |  |

### Vật phẩm

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `INV_FULL` | S→C | bag:ItemView[], capacity:int16 | Khi vào game |
| `INV_DELTA` | S→C | changes:[{uid:int64, item:ItemView?, removed:bool}] | Mọi thay đổi túi |
| `ITEM_USE` | C→S | uid:int64, qty:int16 |  |
| `ITEM_EQUIP` | C→S | uid:int64 |  |
| `ITEM_UNEQUIP` | C→S | slot:string |  |
| `ITEM_SPLIT` | C→S | uid:int64, qty:int16 |  |
| `ITEM_LOCK` | C→S | uid:int64, locked:bool | Khóa chống bán nhầm |
| `ITEM_DROP` | C→S | uid:int64, qty:int16 |  |
| `BAG_SORT` | C→S | — |  |
| `ENHANCE` | C→S | uid:int64, charms:string[] | Trả `{muc_moi:int8, thanh_cong:bool, tich_luy_bp:int32}` |
| `SOCKET` | C→S | uid:int64, rune_uid:int64, hole:int8 |  |
| `MERGE_STONE` | C→S | level:int8, times:int16 |  |
| `DISMANTLE` | C→S | uids:int64[] |  |
| `RIDE` | C→S | on:bool |  |
| `LOOT_PICK` | C→S | ground_id:int64 | Lỗi `CHUA_DUOC_NHAT`, `TUI_DAY` |

### Shop, chợ

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `SHOP_OPEN` | C→S | shop_id:string |  |
| `SHOP_BUY` | C→S | shop_id:string, item_id:string, qty:int16, expected_price:int64 | `expected_price` để phát hiện giá đổi |
| `NPC_SELL` | C→S | uids:int64[] |  |
| `MARKET_SEARCH` | C→S | filter:MarketFilter, sort:enum, page:int16 |  |
| `MARKET_LIST_ITEM` | C→S | uid:int64, qty:int16, price:int64, currency:enum(LT,LN) |  |
| `MARKET_BUY` | C→S | listing_id:int64, expected_price:int64 | Lỗi `DA_BAN` |
| `TRADE_INVITE / ACCEPT / PUT / LOCK / CONFIRM / CANCEL` | C→S | target_id hoặc trade_id, items:[uid,qty], money:int64 | Theo file 05, mục 4 |

### Nhiệm vụ

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `QUEST_ACCEPT` | C→S | quest_id:string |  |
| `QUEST_SUBMIT` | C→S | quest_id:string |  |
| `QUEST_UPDATE` | S→C | quest_id:string, step:int8, progress:int32, target:int32, state:enum |  |
| `NPC_TALK` | C→S | npc_id:string | Trả `{dialogue:text_id, options:[...]}` |

### Hoạt động

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `ACT_LIST` | C→S | — |  |
| `ACT_JOIN` | C→S | act_id:string |  |
| `ACT_STATE` | S→C | act_id:string, data:map<string,any> | Điểm, thời gian, xếp hạng |
| `MATCH_JOIN / MATCH_CANCEL` | C→S | act_id:string |  |

### Xã hội

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `PARTY_*` | C→S | Theo file 19, mục 6 |  |
| `PARTY_STATE` | S→C | members:[{id,name,hp,mp,sect,map,online}], formation:int8(1–5), loot_mode:enum |  |
| `CHAT_SEND` | C→S | channel:enum(THEGIOI,KHU,TONG,GIATOC,DOI,RIENG), to:int64?, text:string(≤60), item_link:int64? |  |
| `CHAT_MSG` | S→C | channel, from:{id,name,vip,title}, text, item:ItemView?, t:int64 |  |
| `FRIEND_*, MENTOR_*, COUPLE_*` | C→S | Theo file 19 |  |

### Gia tộc

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `GUILD_*` | C→S | Theo file 09, mục 4 |  |

### Hệ thống

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `MAIL_LIST / MAIL_READ / MAIL_CLAIM / MAIL_CLAIM_ALL` | C→S | mail_id:int64 |  |
| `NOTICE` | S→C | kind:enum(CHAY,TOAST,POPUP,HETHONG), text_id:string, args:map, action:Action? |  |
| `CURRENCY_UPDATE` | S→C | currency:enum, value:int64, delta:int64, source:string |  |
| `RED_DOT` | S→C | keys:string[] | Chấm đỏ |
| `AFK_SETTINGS` | C→S | settings:AfkSettings | Cài đặt treo (file 20) |
| `AFK_TOGGLE` | C→S | on:bool |  |
| `AFK_STATS` | S→C | minutes:int32, tu_vi:int64, lt:int64, kills:int32, rare_items:int16, deaths:int16 |  |
| `ERROR` | S→C | request_seq:int32, code:string, args:map | Mã lỗi ở `error_code.csv` |

### GM

| Lệnh | Chiều | Trường | Ghi chú |
| --- | --- | --- | --- |
| `GM_COMMAND` | C→S | line:string | Chỉ tài khoản GM |

## 4. Tiêu chí hoàn thành

- [ ] Lớp `Game.Shared` định nghĩa đủ các kiểu và lệnh trên.
- [ ] Mỗi lệnh có kiểm tra đầu vào ở server (kiểu, khoảng giá trị, quyền).
- [ ] Test: mọi lệnh có ít nhất 1 ca thành công và 1 ca lỗi.
