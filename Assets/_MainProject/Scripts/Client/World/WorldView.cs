using System;
using System.Collections.Generic;
using Game.Client.Combat;
using Game.Client.Data;
using Game.Client.Input;
using Game.Client.Item;
using Game.Client.Map;
using Game.Client.Net;
using Game.Client.Rig;
using Game.Client.Session;
using Game.Client.Skill;
using Game.Client.Ui;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using GameUp.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Game.Client.World
{
    /// <summary>
    /// Vẽ thế giới từ gói server: nền map, thực thể (ENTITY_SPAWN / MOVE / DESPAWN), đổi map, camera theo người chơi.
    /// Gửi MOVE_INPUT khi đổi hướng. Client không quyết định vị trí: server tính, client chỉ dự đoán cho mượt.
    /// </summary>
    public sealed class WorldView : MonoBehaviour
    {
        private const string Tag = "World";

        /// <summary>Khung 1280×720 (Q102) với PPU 64: nửa chiều cao = 720 / 2 / 64.</summary>
        private const int RefWidth = 1280;
        private const int RefHeight = 720;
        private const float CameraOrthoSize = RefHeight / 2f / PlaceholderSprites.PixelsPerUnit;
        private const float DeadDespawnFadeSeconds = 0.3f;
        private const int LevelUpFlashFrames = 6;
        private const float PreviewTargetDistanceTiles = 2f;
        private const string DashShapeName = "VET_LUOT";
        private const string HpPotionPrefix = "PIL_HP_";
        private const string MpPotionPrefix = "PIL_MP_";
        private const float ErrorThrottleSeconds = 1.5f;
        private const string OpCastOk = Op.Cast + Op.OkSuffix;
        private const string OpSectChooseOk = Op.SectChoose + Op.OkSuffix;
        private const string OpItemUseOk = Op.ItemUse + Op.OkSuffix;
        private const string OpItemEquipOk = Op.ItemEquip + Op.OkSuffix;
        private const string OpItemUnequipOk = Op.ItemUnequip + Op.OkSuffix;
        private const string OpEnhanceOk = Op.Enhance + Op.OkSuffix;
        private const string OpShopOpenOk = Op.ShopOpen + Op.OkSuffix;
        private const string OpShopBuyOk = Op.ShopBuy + Op.OkSuffix;
        private const string OpNpcSellOk = Op.NpcSell + Op.OkSuffix;
        private const string OpLootPickOk = Op.LootPick + Op.OkSuffix;

        private static readonly Color EnhanceFailTextColor = new Color(0.75f, 0.76f, 0.80f, 1f);

        private readonly Dictionary<long, EntityAvatar> _entities = new Dictionary<long, EntityAvatar>();
        private Transform _entityRoot;
        private GameSession _session;
        private NetClient _net;
        private byte _enterLevel;
        private readonly ItemView[] _worn = new ItemView[Game.Shared.Item.EquipSlots.All.Length];
        public MapView MapView { get; private set; }
        private EntityAvatar _self;
        private AttackInput _attackInput;
        private SkillInput _skillInput;
        private SkillVfx _skillVfx;
        private CombatFeedback _combatFeedback;
        private LootView _lootView;
        private Vector2 _mapSize;
        private float _selfSpeed;
        private byte _sentDir = MoveDir.Stop;
        private bool _revivePending;
        private bool _typingGm;
        private Camera _camera;
        private float _hpPotionReadyAt;
        private float _hpPotionCdTotal;
        private float _mpPotionReadyAt;
        private float _mpPotionCdTotal;
        private string _lastErrorNotice = "";
        private float _lastErrorNoticeAt;

        internal QuestInteraction Interaction { get; } = new QuestInteraction();
        internal int Level => Cultivation?.Level ?? _enterLevel;
        public string MapId { get; private set; }
        public int EntityCount => _entities.Count;
        public bool IsSelfDead => _self != null && _self.IsDead;
        public bool RevivePending => _revivePending;
        public bool HasSelf => _self != null;
        public Vector2 SelfPosition => _self != null ? _self.Position : Vector2.zero;
        public bool IsTypingGm => _typingGm;

        /// <summary>Gói CULTIVATION_UPDATE mới nhất của nhân vật chính (null trước khi server gửi).</summary>
        public CultivationUpdate Cultivation { get; private set; }

        /// <summary>Trạng thái Thiên Kiếp phía client (cập nhật từ KIEP_WAVE / KIEP_RESULT).</summary>
        public KiepState Kiep { get; } = new KiepState();

        /// <summary>Trạng thái tông phái, linh lực và 4 ô chiêu thức (A01–A04) phía client.</summary>
        public SkillState Skills { get; } = new SkillState();

        /// <summary>Trạng thái hành trang, trang bị đang mặc và linh thạch phía client.</summary>
        public InventoryState Inventory { get; } = new InventoryState();

        /// <summary>Hàng đợi dòng thông báo ngắn từ gói NOTICE (tối đa 3 dòng + băng Thế giới).</summary>
        public NoticeQueue Notices { get; } = new NoticeQueue();

        public event Action<ShopList> ShopOpened;
        public event Action<ShopBuyOk> ShopBought;
        public event Action<EnhanceOk> Enhanced;
        public event Action<string> ErrorReceived;

        private void Start()
        {
            _entityRoot = new GameObject("ThucThe").transform;
            _entityRoot.SetParent(transform, false);

            MapView = new GameObject("BanDo").AddComponent<MapView>();
            MapView.transform.SetParent(transform, false);

            var combatGo = new GameObject("ChienDau");
            combatGo.transform.SetParent(transform, false);
            _combatFeedback = combatGo.AddComponent<CombatFeedback>();
            _combatFeedback.Init();
            _attackInput = combatGo.AddComponent<AttackInput>();
            _attackInput.Init(_combatFeedback.Sfx);
            _skillInput = combatGo.AddComponent<SkillInput>();
            _skillInput.Init(Skills, _attackInput);

            var vfxGo = new GameObject("HieuUngChieu");
            vfxGo.transform.SetParent(transform, false);
            _skillVfx = vfxGo.AddComponent<SkillVfx>();
            _skillVfx.Init();

            var lootGo = new GameObject("DoRoi");
            lootGo.transform.SetParent(transform, false);
            _lootView = lootGo.AddComponent<LootView>();
            _lootView.Init();

            _session = GameSession.Instance;
            _net = NetClient.Instance;
            _session.Entered += OnEntered;
            _net.PacketReceived += OnPacket;
        }

        private void OnDestroy()
        {
            // Khi thoát ứng dụng Instance trả null; dùng tham chiếu giữ từ lúc đăng ký.
            if (_session != null)
            {
                _session.Entered -= OnEntered;
            }

            if (_net != null)
            {
                _net.PacketReceived -= OnPacket;
            }
        }

        private void Update()
        {
            if (_self == null)
            {
                return;
            }

            if (GameSession.Instance.Phase != SessionPhase.InWorld)
            {
                _sentDir = MoveDir.Stop;
                _attackInput.ClearTarget();
                _skillInput.Tick(_self, _entities, true);
                return;
            }

            if (_self.IsDead)
            {
                Interaction.Close();
                if (_sentDir != MoveDir.Stop)
                {
                    _sentDir = MoveDir.Stop;
                    NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = MoveDir.Stop }, null);
                }

                _attackInput.ClearTarget();
                _skillInput.Tick(_self, _entities, true);
                return;
            }

            byte dir = Interaction.Tick(KeyboardMoveInput.ReadDir());
            if (dir != _sentDir)
            {
                _sentDir = dir;
                NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = dir }, null);
            }

            _self.PredictLocal(dir, _selfSpeed, Time.deltaTime, MapView.Grid);
            bool inputBlocked = _typingGm || Kiep.Active || Interaction.Speaker != null;
            _attackInput.Tick(_self, _entities);
            _skillInput.Tick(_self, _entities, inputBlocked);
            _lootView?.Tick(_self, inputBlocked);

            if (!inputBlocked)
            {
                ReadPotionHotkeys();
            }
        }

        private void LateUpdate()
        {
            if (_self == null || _camera == null)
            {
                return;
            }

            float halfH = _camera.orthographicSize;
            float halfW = halfH * _camera.aspect;
            Vector2 p = _self.Position;
            Vector2 shake = _combatFeedback != null ? _combatFeedback.EvaluateShakeOffset(Time.deltaTime) : Vector2.zero;
            float x = _mapSize.x > halfW * 2f ? Mathf.Clamp(p.x + shake.x, halfW, _mapSize.x - halfW) : _mapSize.x / 2f;
            float y = _mapSize.y > halfH * 2f ? Mathf.Clamp(p.y + shake.y, halfH, _mapSize.y - halfH) : _mapSize.y / 2f;
            _camera.transform.position = new Vector3(x, y, -10f);
            MapView.Tick(_camera, p, Cultivation?.Level ?? _enterLevel, Time.deltaTime);
        }

        /// <summary>Gửi yêu cầu hồi sinh về điểm hồi sinh khi nhân vật chính đang tử vong.</summary>
        public void RequestRevive()
        {
            if (!IsSelfDead || _revivePending)
            {
                return;
            }

            _revivePending = true;
            NetClient.Instance.Request(Op.Revive, new ReviveReq { Mode = ReviveMode.DiemHoiSinh }, OnReviveReply);
        }

        /// <summary>Đánh dấu người chơi đang gõ trong ô GM để chặn phím tắt tung chiêu.</summary>
        public void SetTypingGm(bool typing)
        {
            _typingGm = typing;
        }

        /// <summary>Tung chiêu theo chỉ số ô 0..3 (A01..A04) khi người chơi bấm chuột trên HUD.</summary>
        public void TryCastSkillSlot(int slotIndex)
        {
            _skillInput?.TryCastSlot(slotIndex);
        }

        /// <summary>Dùng nhanh Hồi Huyết Đan (phím 5) hoặc Hồi Linh Đan (phím 6) cấp cao nhất đang có trong túi.</summary>
        public void TryUseQuickPotion(bool isHp)
        {
            if (_self == null || _self.IsDead || Kiep.Active)
            {
                return;
            }

            if (GetQuickPotionCooldown(isHp) > 0f)
            {
                return;
            }

            ItemView potion = Inventory.FindHighestTierItem(isHp ? HpPotionPrefix : MpPotionPrefix);
            if (potion == null)
            {
                Notices.Push(ClientData.Error(ErrorCode.ThieuDan));
                return;
            }

            NetClient.Instance.Request(Op.ItemUse, new ItemUseReq { Uid = potion.Uid, Qty = 1 }, null);
        }

        /// <summary>Thời gian hồi còn lại (giây) của nhóm Hồi Huyết Đan hoặc Hồi Linh Đan.</summary>
        public float GetQuickPotionCooldown(bool isHp)
        {
            float readyAt = isHp ? _hpPotionReadyAt : _mpPotionReadyAt;
            return Mathf.Max(0f, readyAt - Time.time);
        }

        /// <summary>Tỉ lệ hồi còn lại (0..1) để vẽ lớp phủ hồi chiêu trên ô phím 5/6.</summary>
        public float GetQuickPotionCooldownRatio(bool isHp)
        {
            float remain = GetQuickPotionCooldown(isHp);
            float total = isHp ? _hpPotionCdTotal : _mpPotionCdTotal;
            return remain > 0f && total > 0f ? Mathf.Clamp01(remain / total) : 0f;
        }

        /// <summary>Cập nhật phái và phát vòng sáng màu hệ quanh chân khi bái nhập thành công.</summary>
        public void ApplySectChosen(SectChooseOk ok, Color elementColor)
        {
            Skills.ApplySectChoose(ok);
            if (_self != null)
            {
                _skillVfx?.PlaySectJoinGlow(_self.transform, elementColor, _self.SortingOrder);
            }
        }

        /// <summary>Diễn chiêu mẫu phía client (không gửi server, mục tiêu cách 2 ô trước mặt).</summary>
        public void PlayPreviewSkill(string skillId)
        {
            if (_self == null || _skillVfx == null || string.IsNullOrEmpty(skillId))
            {
                return;
            }

            Vector2 from = _self.Position;
            Vector2 dir = _self.FacingDirection;
            if (dir.sqrMagnitude < 0.0001f)
            {
                dir = Vector2.right;
            }

            dir.Normalize();
            Vector2 to = from + dir * PreviewTargetDistanceTiles;
            var fake = new CastStart
            {
                CasterId = _self.Id,
                SkillId = skillId,
                TargetId = 0L,
                FromX = from.x,
                FromY = from.y,
                ToX = to.x,
                ToY = to.y,
                DirX = dir.x,
                DirY = dir.y,
                CastMs = 0,
                HitDelayMs = 0
            };

            _self.PlayAttack();
            _skillVfx.Play(fake, true, _self.SortingOrder);
        }

        private void HandleCultivation(CultivationUpdate update)
        {
            bool levelUp = Cultivation != null && update.Level > Cultivation.Level;
            Cultivation = update;
            if (levelUp && _self != null)
            {
                _self.TriggerFlash(LevelUpFlashFrames);
                LevelUpGlow.Play(_self.transform, _self.SortingOrder);
            }
        }

        private void OnEntered(EnterOk enter)
        {
            Interaction.Enter(this);
            Cultivation = null;
            Kiep.Reset();
            Skills.ApplyEnter(enter.Player);
            Inventory.Reset();
            Notices.Clear();
            _hpPotionReadyAt = 0f;
            _hpPotionCdTotal = 0f;
            _mpPotionReadyAt = 0f;
            _mpPotionCdTotal = 0f;
            _selfSpeed = enter.Player.SpeedTilesPerSec;
            _enterLevel = enter.Player.Level;
            var selfView = new EntityView { Id = enter.Player.Id, Kind = EntityKind.Player, TemplateId = enter.Player.Gender == Gender.F ? "CHR_ALL_F_T0" : "CHR_ALL_M_T0", Name = enter.Player.Name, X = enter.Map.X, Y = enter.Map.Y, Dir = MoveDir.Stop };
            LoadMap(enter.Map.MapId);
            _self = EntityAvatar.Create(_entityRoot, selfView, true, _mapSize);
            _entities[_self.Id] = _self;
        }

        private void LoadMap(string mapId)
        {
            ClearEntities();
            ApplyMap(mapId);
            SetupCamera();
        }

        /// <summary>Màn xem ghép xương A0 (3 nhân vật xám), mở từ màn đăng nhập tạm; camera đặt giữa nhóm nhân vật.</summary>
        public RigShowcase CreateRigShowcase()
        {
            SetupCamera();
            if (_camera != null)
            {
                _camera.transform.position = new Vector3(0f, 0.75f, -10f);
            }

            return RigShowcase.Create(transform);
        }

        private void SetupCamera()
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                return;
            }

            _camera.orthographic = true;
            _camera.orthographicSize = CameraOrthoSize;
            _camera.backgroundColor = new Color(0.1f, 0.12f, 0.1f);
            EnsurePixelPerfect(_camera);
        }

        /// <summary>Pixel Perfect Camera (TU_QUYET A0): ref 1280×720, PPU 64, Upscale Render Texture để xoay bộ phận không vỡ lưới pixel.</summary>
        private static void EnsurePixelPerfect(Camera camera)
        {
            if (camera.TryGetComponent(out PixelPerfectCamera pixelPerfect))
            {
                return;
            }

            pixelPerfect = camera.gameObject.AddComponent<PixelPerfectCamera>();
            pixelPerfect.assetsPPU = PlaceholderSprites.PixelsPerUnit;
            pixelPerfect.refResolutionX = RefWidth;
            pixelPerfect.refResolutionY = RefHeight;
            pixelPerfect.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        }

        private void ApplyMap(string mapId)
        {
            MapId = mapId;
            Vector2Int size = ClientData.MapSize(mapId);
            _mapSize = size;
            Interaction.MapChanged();
            MapView.Load(mapId);
        }

        private void RefreshOutfit()
        {
            Inventory.FillEquipped(_worn);
            _self?.Dress(_worn);
        }

        private void OnPacket(PacketHeader header, ByteBuffer body)
        {
            switch (header.Op)
            {
                case Op.QuestList:
                    Interaction.Journal.Replace(PacketCodec.ReadBody<QuestList>(body));
                    break;
                case Op.QuestUpdate:
                    Interaction.Journal.Apply(PacketCodec.ReadBody<QuestUpdate>(body));
                    break;
                case Op.EntitySpawn:
                    Spawn(PacketCodec.ReadBody<EntitySpawn>(body).Entity);
                    break;
                case Op.EntityMove:
                    EntityMove move = PacketCodec.ReadBody<EntityMove>(body);
                    if (_entities.TryGetValue(move.EntityId, out EntityAvatar avatar))
                    {
                        avatar.ApplyServerMove(move);
                    }

                    break;
                case Op.EntityDespawn:
                {
                    EntityDespawn despawn = PacketCodec.ReadBody<EntityDespawn>(body);
                    Despawn(despawn.EntityId, despawn.Reason);
                    break;
                }
                case Op.MapChange:
                    ChangeMap(PacketCodec.ReadBody<MapEnter>(body));
                    break;
                case Op.Damage:
                {
                    DamageMsg damage = PacketCodec.ReadBody<DamageMsg>(body);
                    if (_self != null && damage.DstId == _self.Id && damage.Kind == DamageKind.Hoi && damage.HpAfter > 0)
                    {
                        _revivePending = false;
                    }

                    _combatFeedback.HandleDamage(damage, _self, _entities);
                    break;
                }
                case Op.Death:
                    HandleDeath(PacketCodec.ReadBody<DeathMsg>(body));
                    break;
                case Op.CultivationUpdate:
                    HandleCultivation(PacketCodec.ReadBody<CultivationUpdate>(body));
                    break;
                case Op.KiepWave:
                    Kiep.ApplyWave(PacketCodec.ReadBody<KiepWave>(body));
                    break;
                case Op.KiepResult:
                {
                    KiepResult result = PacketCodec.ReadBody<KiepResult>(body);
                    Kiep.ApplyResult(result);
                    if (result.Hits.Length > result.Blocked)
                    {
                        _combatFeedback.ShakeStrong();
                    }

                    break;
                }
                case Op.CastStart:
                    HandleCastStart(PacketCodec.ReadBody<CastStart>(body));
                    break;
                case Op.BuffUpdate:
                    HandleBuffUpdate(PacketCodec.ReadBody<BuffUpdate>(body));
                    break;
                case Op.MpUpdate:
                    Skills.ApplyMpUpdate(PacketCodec.ReadBody<MpUpdate>(body));
                    break;
                case Op.Notice:
                    HandleNotice(PacketCodec.ReadBody<NoticeMsg>(body));
                    break;
                case OpSectChooseOk:
                    Skills.ApplySectChoose(PacketCodec.ReadBody<SectChooseOk>(body));
                    break;
                case OpCastOk:
                    Skills.ApplyCastOk(PacketCodec.ReadBody<CastOk>(body));
                    break;
                case Op.InvFull:
                    Inventory.ApplyFull(PacketCodec.ReadBody<InvFull>(body));
                    RefreshOutfit();
                    break;
                case Op.InvDelta:
                    Inventory.ApplyDelta(PacketCodec.ReadBody<InvDelta>(body), ShowSelfGainPopup);
                    RefreshOutfit();
                    break;
                case Op.CurrencyUpdate:
                    Inventory.ApplyCurrency(PacketCodec.ReadBody<CurrencyUpdate>(body), ShowSelfGainPopup);
                    break;
                case Op.LootSpawn:
                    _lootView?.HandleSpawn(PacketCodec.ReadBody<LootSpawn>(body), _self != null ? _self.Id : 0L);
                    break;
                case Op.LootDespawn:
                    _lootView?.HandleDespawn(PacketCodec.ReadBody<LootDespawn>(body), _self);
                    break;
                case OpItemUseOk:
                    HandleItemUseOk(PacketCodec.ReadBody<ItemUseOk>(body));
                    break;
                case OpEnhanceOk:
                    HandleEnhanceOk(PacketCodec.ReadBody<EnhanceOk>(body));
                    break;
                case OpShopOpenOk:
                    ShopOpened?.Invoke(PacketCodec.ReadBody<ShopList>(body));
                    break;
                case OpShopBuyOk:
                    ShopBought?.Invoke(PacketCodec.ReadBody<ShopBuyOk>(body));
                    break;
                case OpNpcSellOk:
                    HandleNpcSellOk(PacketCodec.ReadBody<NpcSellOk>(body));
                    break;
                case OpItemEquipOk:
                case OpItemUnequipOk:
                case OpLootPickOk:
                    break;
                case Op.Error:
                    HandleServerError(PacketCodec.ReadBody<ErrorMsg>(body));
                    break;
            }
        }

        private void HandleCastStart(CastStart msg)
        {
            _entities.TryGetValue(msg.CasterId, out EntityAvatar caster);
            bool isSelf = _self != null && msg.CasterId == _self.Id;
            int sortingOrder = caster != null ? caster.SortingOrder : -Mathf.RoundToInt(msg.FromY * 100f);

            if (caster != null && !caster.IsDead)
            {
                var dir = new Vector2(msg.DirX, msg.DirY);
                if (dir.sqrMagnitude > 0.0001f)
                {
                    caster.FaceDirection(dir);
                }
                else
                {
                    var to = new Vector2(msg.ToX, msg.ToY);
                    if ((to - caster.Position).sqrMagnitude > 0.01f)
                    {
                        caster.FaceToward(to);
                    }
                }

                caster.PlayAttack();
            }

            VfxSpecRow spec = _skillVfx != null ? _skillVfx.Play(msg, isSelf, sortingOrder) : null;
            if (spec != null && string.Equals(spec.Hinh, DashShapeName, StringComparison.Ordinal) && caster != null)
            {
                caster.Snap(msg.ToX, msg.ToY);
            }

            if (isSelf && spec != null && (spec.HitStopMs > 0 || spec.RungManPx > 0))
            {
                _combatFeedback?.QueueSkillFeedback(spec.HitStopMs, spec.RungManPx);
            }
        }

        private void HandleBuffUpdate(BuffUpdate msg)
        {
            if (_entities.TryGetValue(msg.EntityId, out EntityAvatar target))
            {
                target.ApplyBuffUpdate(msg);
            }
        }

        private void HandleNotice(NoticeMsg msg)
        {
            string text = ClientData.TextOrRaw(msg.TextId, msg.Args);
            if (msg.Kind == NoticeKind.TheGioi)
            {
                Notices.PushWorld(text);
            }
            else
            {
                Notices.Push(text);
            }
        }

        private void ReadPotionHotkeys()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.digit5Key.wasPressedThisFrame)
            {
                TryUseQuickPotion(true);
            }
            else if (keyboard.digit6Key.wasPressedThisFrame)
            {
                TryUseQuickPotion(false);
            }
        }

        private void ShowSelfGainPopup(string text, Color color)
        {
            if (_self == null || string.IsNullOrEmpty(text))
            {
                return;
            }

            _combatFeedback?.ShowFloatingText(_self.Position, text, color, 0.62f, 1.1f);
        }

        private void HandleItemUseOk(ItemUseOk ok)
        {
            if (ok == null)
            {
                return;
            }

            if (ok.CdMs > 0 && !string.IsNullOrEmpty(ok.ItemId))
            {
                float cdSec = ok.CdMs / 1000f;
                if (ok.ItemId.StartsWith(HpPotionPrefix, StringComparison.Ordinal))
                {
                    _hpPotionCdTotal = cdSec;
                    _hpPotionReadyAt = Time.time + cdSec;
                }
                else if (ok.ItemId.StartsWith(MpPotionPrefix, StringComparison.Ordinal))
                {
                    _mpPotionCdTotal = cdSec;
                    _mpPotionReadyAt = Time.time + cdSec;
                }
            }

            if (!string.IsNullOrEmpty(ok.Text))
            {
                Notices.Push(ok.Text);
            }
        }

        private void HandleNpcSellOk(NpcSellOk ok)
        {
            if (ok == null || ok.Count <= 0)
            {
                return;
            }

            Notices.Push($"Đã bán {ok.Count} món (+{ItemColors.FormatNumber(ok.Gained)} linh thạch)");
        }

        private void HandleEnhanceOk(EnhanceOk ok)
        {
            if (ok == null)
            {
                return;
            }

            Enhanced?.Invoke(ok);
            if (_self == null)
            {
                return;
            }

            if (ok.Success)
            {
                _combatFeedback?.ShowFloatingText(_self.Position, $"+{ok.Level} thành công", ItemColors.HoanMyGold, 1.25f, 1.3f);
                _self.TriggerFlash(LevelUpFlashFrames);
                _skillVfx?.PlaySectJoinGlow(_self.transform, ItemColors.HoanMyGold, _self.SortingOrder);
            }
            else
            {
                _combatFeedback?.ShowFloatingText(_self.Position, "Thất bại", EnhanceFailTextColor, 0.95f, 1.0f);
            }
        }

        private void HandleServerError(ErrorMsg error)
        {
            if (error == null || string.IsNullOrEmpty(error.Code))
            {
                return;
            }

            ErrorReceived?.Invoke(error.Code);
            if (string.Equals(error.Code, ErrorCode.KhongCoVatPham, StringComparison.Ordinal)
                || string.Equals(error.Code, ErrorCode.XaVatPham, StringComparison.Ordinal))
            {
                return;
            }

            float now = Time.unscaledTime;
            if (string.Equals(_lastErrorNotice, error.Code, StringComparison.Ordinal)
                && now - _lastErrorNoticeAt < ErrorThrottleSeconds)
            {
                return;
            }

            _lastErrorNotice = error.Code;
            _lastErrorNoticeAt = now;
            Notices.Push(ClientData.Error(error.Code));
        }

        private void Spawn(EntityView view)
        {
            if (_self != null && view.Id == _self.Id)
            {
                _self.UpdateHealth(view.Hp, view.HpMax);
                _self.UpdateWeaponVisual(view.WeaponEnhance, view.WeaponPham, view.Elem);
                if (view.HpMax > 0 && view.Hp <= 0 && !_self.IsDead)
                {
                    _self.MarkDead();
                }
                else if (view.Hp > 0 && _self.IsDead)
                {
                    _revivePending = false;
                    _self.Revive(view.Hp);
                }

                return;
            }

            if (_entities.TryGetValue(view.Id, out EntityAvatar existing)
                && existing != null
                && existing.Kind == EntityKind.Player
                && view.Kind == EntityKind.Player
                && !existing.IsDead
                && !existing.IsDespawning)
            {
                existing.UpdateHealth(view.Hp, view.HpMax);
                existing.UpdateWeaponVisual(view.WeaponEnhance, view.WeaponPham, view.Elem);
                return;
            }

            Despawn(view.Id, DespawnReason.Out);
            _entities[view.Id] = EntityAvatar.Create(_entityRoot, view, false, _mapSize);
        }

        private void Despawn(long id, DespawnReason reason)
        {
            if (_self != null && id == _self.Id)
            {
                return;
            }

            if (_entities.TryGetValue(id, out EntityAvatar avatar))
            {
                _entities.Remove(id);
                _attackInput.NotifyEntityRemoved(id);
                if (reason == DespawnReason.Dead)
                {
                    avatar.FadeOutAndDestroy(DeadDespawnFadeSeconds);
                }
                else
                {
                    Destroy(avatar.gameObject);
                }
            }
        }

        private void HandleDeath(DeathMsg death)
        {
            if (_self != null && death.EntityId == _self.Id)
            {
                _revivePending = false;
                if (_sentDir != MoveDir.Stop)
                {
                    _sentDir = MoveDir.Stop;
                    NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = MoveDir.Stop }, null);
                }
            }
            else if (_entities.TryGetValue(death.EntityId, out EntityAvatar victim) && victim.Kind == EntityKind.Mob)
            {
                _skillVfx?.PlayMobDeathBurst(victim.Position, victim.SortingOrder);
            }

            _combatFeedback.HandleDeath(death, _self, _entities);
            _attackInput.NotifyEntityRemoved(death.EntityId);
        }

        private void OnReviveReply(PacketHeader header, ByteBuffer body)
        {
            if (header.Op == Op.Error)
            {
                _revivePending = false;
                ErrorMsg error = PacketCodec.ReadBody<ErrorMsg>(body);
                GULogger.Warning(Tag, $"REVIVE lỗi: {error.Code}");
            }
        }

        private void ChangeMap(MapEnter map)
        {
            EntityAvatar self = _self;
            if (self != null)
            {
                _entities.Remove(self.Id);
            }

            ClearEntities(self);
            ApplyMap(map.MapId);
            if (self != null)
            {
                _self = self;
                _entities[self.Id] = self;
                self.SetMapSize(_mapSize);
                self.Snap(map.X, map.Y);
            }
        }

        private void ClearEntities(EntityAvatar keepSelf = null)
        {
            if (_entityRoot != null)
            {
                for (int i = _entityRoot.childCount - 1; i >= 0; i--)
                {
                    Transform child = _entityRoot.GetChild(i);
                    if (keepSelf != null && child == keepSelf.transform)
                    {
                        continue;
                    }

                    Destroy(child.gameObject);
                }
            }

            _entities.Clear();
            _self = null;
            _revivePending = false;
            _attackInput?.ClearTarget();
            _combatFeedback?.ResetForMapChange();
            _skillVfx?.ClearAll();
            _lootView?.ClearAll();
        }
    }
}
