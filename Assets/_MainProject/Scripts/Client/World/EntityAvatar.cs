using Game.Client.Rig;
using Game.Shared.Model;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.World
{
    /// <summary>
    /// Hình một thực thể. Người khác: đi tới vị trí server, ngoại suy theo hướng tối đa 0,2 giây để mượt giữa 2 gói ENTITY_MOVE.
    /// Chính mình: tự chạy theo phím (dự đoán), server lệch quá xa thì kéo về.
    /// Hình là nhân vật ghép xương (A0): đứng yên phát idle, di chuyển phát run, quay mặt bằng scale.x.
    /// </summary>
    public sealed class EntityAvatar : MonoBehaviour
    {
        private const float MaxExtrapolateSeconds = 0.2f;
        private const float CorrectionPerSecond = 6f;
        private const int SortingScale = 100;
        private const float RunThresholdTilesPerSec = 0.3f;

        private SpriteRenderer _shadow;
        private CharacterRig _rig;
        private RigAnimator _animator;
        private Vector2 _animLastPos;
        private int _sortingOrder = int.MinValue;
        private TextMesh _label;
        private Vector2 _serverPos;
        private byte _serverDir = MoveDir.Stop;
        private float _serverSpeed;
        private float _serverAt;
        private Vector2 _mapSize;

        public long Id { get; private set; }
        public bool IsLocal { get; private set; }
        public Vector2 Position { get; private set; }

        public static EntityAvatar Create(Transform parent, EntityView view, bool isLocal, Vector2 mapSize)
        {
            var root = new GameObject($"{view.Name} #{view.Id}");
            root.transform.SetParent(parent, false);
            var avatar = root.AddComponent<EntityAvatar>();
            avatar.Build(view, isLocal, mapSize);
            return avatar;
        }

        public void ApplyServerMove(EntityMove move)
        {
            _serverPos = new Vector2(move.X, move.Y);
            _serverDir = move.Dir;
            _serverSpeed = move.Speed;
            _serverAt = Time.time;
            if (!IsLocal)
            {
                Face(move.Dir);
            }
            else if (Vector2.Distance(Position, _serverPos) > MoveRules.SnapDistanceTiles)
            {
                SetPosition(_serverPos);
            }
        }

        public void SetMapSize(Vector2 mapSize)
        {
            _mapSize = mapSize;
        }

        /// <summary>Kéo về ngay (vào map, dịch chuyển).</summary>
        public void Snap(float x, float y)
        {
            _serverPos = new Vector2(x, y);
            _serverAt = Time.time;
            SetPosition(_serverPos);
        }

        /// <summary>Chính mình chạy theo phím; cùng công thức với server (MoveDir × tốc × dt, kẹp biên map).</summary>
        public void PredictLocal(byte dir, float speed, float dt)
        {
            Face(dir);
            Vec2 step = MoveDir.ToVector(dir) * (speed * dt);
            Vector2 next = Position + new Vector2(step.X, step.Y);
            if (dir == MoveDir.Stop)
            {
                // Đứng yên thì nhích dần về vị trí server cho khớp hẳn.
                next = Vector2.MoveTowards(Position, _serverPos, CorrectionPerSecond * dt * 0.25f);
            }

            SetPosition(next);
        }

        private void Update()
        {
            if (!IsLocal)
            {
                FollowServer();
            }

            UpdateAnimation();
        }

        private void FollowServer()
        {
            Vector2 target = _serverPos;
            if (_serverDir != MoveDir.Stop)
            {
                float ahead = Mathf.Min(Time.time - _serverAt, MaxExtrapolateSeconds);
                Vec2 dir = MoveDir.ToVector(_serverDir);
                target += new Vector2(dir.X, dir.Y) * (_serverSpeed * ahead);
            }

            float maxStep = Mathf.Max(_serverSpeed, 1f) * 1.5f * Time.deltaTime;
            Vector2 next = Vector2.Distance(Position, target) > MoveRules.SnapDistanceTiles * 2f
                ? target
                : Vector2.MoveTowards(Position, target, maxStep);
            SetPosition(next);
        }

        private void Build(EntityView view, bool isLocal, Vector2 mapSize)
        {
            Id = view.Id;
            IsLocal = isLocal;
            _mapSize = mapSize;

            _shadow = new GameObject("bong").AddComponent<SpriteRenderer>();
            _shadow.transform.SetParent(transform, false);
            _shadow.sprite = PlaceholderSprites.Shadow;

            _animator = RigBuilder.CreateCharacter(transform, "than", RigBuilder.RigHuman, RigBuilder.AnimHuman, RigBuilder.SheetGrayHuman);
            if (_animator != null)
            {
                _rig = _animator.GetComponent<CharacterRig>();
                _rig.SetTint(ColorFor(view.Id, isLocal));
            }

            _label = new GameObject("ten").AddComponent<TextMesh>();
            _label.transform.SetParent(transform, false);
            _label.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            _label.text = view.Name;
            _label.anchor = TextAnchor.MiddleCenter;
            _label.alignment = TextAlignment.Center;
            _label.characterSize = 0.06f;
            _label.fontSize = 48;
            _label.color = isLocal ? new Color(1f, 0.92f, 0.55f) : Color.white;
            _label.GetComponent<MeshRenderer>().sortingOrder = short.MaxValue;

            Face(view.Dir);
            Snap(view.X, view.Y);
            _animLastPos = Position;
        }

        private void SetPosition(Vector2 pos)
        {
            pos.x = Mathf.Clamp(pos.x, 0f, _mapSize.x);
            pos.y = Mathf.Clamp(pos.y, 0f, _mapSize.y);
            Position = pos;
            transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            int order = -Mathf.RoundToInt(pos.y * SortingScale);
            if (order == _sortingOrder)
            {
                return;
            }

            // Bóng dưới mọi bộ phận (bộ phận = order + z, z ≥ 0).
            _sortingOrder = order;
            _shadow.sortingOrder = order - 1;
            if (_rig != null)
            {
                _rig.SetSortingBase(order);
            }
        }

        private void Face(byte dir)
        {
            // Sprite nhìn sang phải (art bible); hướng 3, 4, 5 là bên trái thì lật.
            if (dir == MoveDir.Stop)
            {
                return;
            }

            if (_rig != null)
            {
                _rig.SetFacingRight(dir < 3 || dir > 5);
            }
        }

        private void UpdateAnimation()
        {
            if (_animator == null || Time.deltaTime <= 0f)
            {
                return;
            }

            float speed = Vector2.Distance(Position, _animLastPos) / Time.deltaTime;
            _animLastPos = Position;
            _animator.Play(speed > RunThresholdTilesPerSec ? RigClipNames.Run : RigClipNames.Idle);
        }

        private static Color ColorFor(long id, bool isLocal)
        {
            if (isLocal)
            {
                return new Color(0.85f, 0.7f, 0.45f);
            }

            float hue = (id * 0.618034f) % 1f;
            return Color.HSVToRGB(hue, 0.45f, 0.85f);
        }
    }
}
