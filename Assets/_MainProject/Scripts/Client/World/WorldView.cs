using System.Collections.Generic;
using Game.Client.Combat;
using Game.Client.Data;
using Game.Client.Input;
using Game.Client.Net;
using Game.Client.Rig;
using Game.Client.Session;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using GameUp.Core;
using UnityEngine;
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

        private static readonly Color GroundColor = new Color(0.42f, 0.56f, 0.31f);

        private readonly Dictionary<long, EntityAvatar> _entities = new Dictionary<long, EntityAvatar>();
        private Transform _entityRoot;
        private GameSession _session;
        private NetClient _net;
        private SpriteRenderer _ground;
        private EntityAvatar _self;
        private AttackInput _attackInput;
        private CombatFeedback _combatFeedback;
        private Vector2 _mapSize;
        private float _selfSpeed;
        private byte _sentDir = MoveDir.Stop;
        private bool _revivePending;
        private Camera _camera;

        public string MapId { get; private set; }
        public int EntityCount => _entities.Count;
        public bool IsSelfDead => _self != null && _self.IsDead;
        public bool RevivePending => _revivePending;

        /// <summary>Gói CULTIVATION_UPDATE mới nhất của nhân vật chính (null trước khi server gửi).</summary>
        public CultivationUpdate Cultivation { get; private set; }

        /// <summary>Trạng thái Thiên Kiếp phía client (cập nhật từ KIEP_WAVE / KIEP_RESULT).</summary>
        public KiepState Kiep { get; } = new KiepState();

        private void Start()
        {
            _entityRoot = new GameObject("ThucThe").transform;
            _entityRoot.SetParent(transform, false);

            _ground = new GameObject("NenMapTam").AddComponent<SpriteRenderer>();
            _ground.transform.SetParent(transform, false);
            _ground.sprite = PlaceholderSprites.Tile;
            _ground.drawMode = SpriteDrawMode.Tiled;
            _ground.color = GroundColor;
            _ground.sortingOrder = short.MinValue;
            _ground.gameObject.SetActive(false);

            var combatGo = new GameObject("ChienDau");
            combatGo.transform.SetParent(transform, false);
            _combatFeedback = combatGo.AddComponent<CombatFeedback>();
            _combatFeedback.Init();
            _attackInput = combatGo.AddComponent<AttackInput>();
            _attackInput.Init(_combatFeedback.Sfx);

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
                return;
            }

            if (_self.IsDead)
            {
                if (_sentDir != MoveDir.Stop)
                {
                    _sentDir = MoveDir.Stop;
                    NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = MoveDir.Stop }, null);
                }

                _attackInput.ClearTarget();
                return;
            }

            byte dir = KeyboardMoveInput.ReadDir();
            if (dir != _sentDir)
            {
                _sentDir = dir;
                NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = dir }, null);
            }

            _self.PredictLocal(dir, _selfSpeed, Time.deltaTime);
            _attackInput.Tick(_self, _entities);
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
            float x = _mapSize.x > halfW * 2f ? Mathf.Clamp(p.x, halfW, _mapSize.x - halfW) : _mapSize.x / 2f;
            float y = _mapSize.y > halfH * 2f ? Mathf.Clamp(p.y, halfH, _mapSize.y - halfH) : _mapSize.y / 2f;
            Vector2 shake = _combatFeedback != null ? _combatFeedback.EvaluateShakeOffset(Time.deltaTime) : Vector2.zero;
            _camera.transform.position = new Vector3(x + shake.x, y + shake.y, -10f);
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
            Cultivation = null;
            Kiep.Reset();
            _selfSpeed = enter.Player.SpeedTilesPerSec;
            var selfView = new EntityView { Id = enter.Player.Id, Kind = EntityKind.Player, Name = enter.Player.Name, X = enter.Map.X, Y = enter.Map.Y, Dir = MoveDir.Stop };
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
            _ground.size = new Vector2(size.x, size.y);
            _ground.gameObject.SetActive(true);
        }

        private void OnPacket(PacketHeader header, ByteBuffer body)
        {
            switch (header.Op)
            {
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
            }
        }

        private void Spawn(EntityView view)
        {
            if (_self != null && view.Id == _self.Id)
            {
                _self.UpdateHealth(view.Hp, view.HpMax);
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
        }
    }
}
