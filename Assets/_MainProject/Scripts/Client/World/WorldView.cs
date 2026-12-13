using System.Collections.Generic;
using Game.Client.Data;
using Game.Client.Input;
using Game.Client.Net;
using Game.Client.Rig;
using Game.Client.Session;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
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
        /// <summary>Khung 1280×720 (Q102) với PPU 64: nửa chiều cao = 720 / 2 / 64.</summary>
        private const int RefWidth = 1280;
        private const int RefHeight = 720;
        private const float CameraOrthoSize = RefHeight / 2f / PlaceholderSprites.PixelsPerUnit;

        private static readonly Color GroundColor = new Color(0.42f, 0.56f, 0.31f);

        private readonly Dictionary<long, EntityAvatar> _entities = new Dictionary<long, EntityAvatar>();
        private Transform _entityRoot;
        private GameSession _session;
        private NetClient _net;
        private SpriteRenderer _ground;
        private EntityAvatar _self;
        private Vector2 _mapSize;
        private float _selfSpeed;
        private byte _sentDir = MoveDir.Stop;
        private Camera _camera;

        public string MapId { get; private set; }
        public int EntityCount => _entities.Count;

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
                return;
            }

            byte dir = KeyboardMoveInput.ReadDir();
            if (dir != _sentDir)
            {
                _sentDir = dir;
                NetClient.Instance.Request(Op.MoveInput, new MoveInputReq { Dir = dir }, null);
            }

            _self.PredictLocal(dir, _selfSpeed, Time.deltaTime);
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
            _camera.transform.position = new Vector3(x, y, -10f);
        }

        private void OnEntered(EnterOk enter)
        {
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
                    Despawn(PacketCodec.ReadBody<EntityDespawn>(body).EntityId);
                    break;
                case Op.MapChange:
                    ChangeMap(PacketCodec.ReadBody<MapEnter>(body));
                    break;
            }
        }

        private void Spawn(EntityView view)
        {
            if (_self != null && view.Id == _self.Id)
            {
                return;
            }

            Despawn(view.Id);
            _entities[view.Id] = EntityAvatar.Create(_entityRoot, view, false, _mapSize);
        }

        private void Despawn(long id)
        {
            if (_self != null && id == _self.Id)
            {
                return;
            }

            if (_entities.TryGetValue(id, out EntityAvatar avatar))
            {
                _entities.Remove(id);
                Destroy(avatar.gameObject);
            }
        }

        private void ChangeMap(MapEnter map)
        {
            EntityAvatar self = _self;
            if (self != null)
            {
                _entities.Remove(self.Id);
            }

            ClearEntities();
            ApplyMap(map.MapId);
            if (self != null)
            {
                _self = self;
                _entities[self.Id] = self;
                self.SetMapSize(_mapSize);
                self.Snap(map.X, map.Y);
            }
        }

        private void ClearEntities()
        {
            foreach (EntityAvatar avatar in _entities.Values)
            {
                Destroy(avatar.gameObject);
            }

            _entities.Clear();
            _self = null;
        }
    }
}
