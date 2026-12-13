using System;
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
        private const float MobScale = 0.85f;
        private const int LabelSortingOrder = short.MaxValue - 2;

        private static readonly Color MobTint = new Color(0.68f, 0.32f, 0.24f, 1f);
        private static readonly Color SelfHpColor = new Color(0.24f, 0.82f, 0.36f, 1f);
        private static readonly Color MobHpColor = new Color(0.88f, 0.24f, 0.22f, 1f);
        private static readonly Color OtherHpColor = new Color(0.26f, 0.58f, 0.96f, 1f);

        private SpriteRenderer _shadow;
        private CharacterRig _rig;
        private RigAnimator _animator;
        private HealthBarView _healthBar;
        private Vector2 _animLastPos;
        private int _sortingOrder = int.MinValue;
        private TextMesh _label;
        private Color _labelBaseColor;
        private Color _shadowBaseColor;
        private Vector2 _serverPos;
        private byte _serverDir = MoveDir.Stop;
        private float _serverSpeed;
        private float _serverAt;
        private Vector2 _mapSize;
        private Vector2 _knockbackOffset;
        private float _knockbackDuration;
        private float _knockbackElapsed;
        private bool _flashing;
        private int _flashEndFrame;
        private float _fadeDuration;
        private float _fadeElapsed;

        public long Id { get; private set; }
        public EntityKind Kind { get; private set; }
        public bool IsLocal { get; private set; }
        public Vector2 Position { get; private set; }
        public long Hp { get; private set; }
        public long HpMax { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsDespawning { get; private set; }
        public int SortingOrder => _sortingOrder;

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
                if (!IsDead)
                {
                    Face(move.Dir);
                }
            }
            else if (IsDead || Vector2.Distance(Position, _serverPos) > MoveRules.SnapDistanceTiles)
            {
                SetPosition(_serverPos);
            }
        }

        public void SetMapSize(Vector2 mapSize)
        {
            _mapSize = mapSize;
        }

        /// <summary>Cập nhật cả HP hiện tại và HP tối đa (từ ENTITY_SPAWN).</summary>
        public void UpdateHealth(long hp, long hpMax)
        {
            Hp = hp;
            HpMax = hpMax;
            if (_healthBar != null)
            {
                _healthBar.SetHealth(Hp, HpMax);
            }
        }

        /// <summary>Cập nhật HP sau sát thương hoặc hồi máu (từ gói DAMAGE).</summary>
        public void SetHp(long hp)
        {
            Hp = hp < 0 ? 0 : hp;
            if (Hp > HpMax)
            {
                HpMax = Hp;
            }

            if (_healthBar != null)
            {
                _healthBar.SetHealth(Hp, HpMax);
            }
        }

        /// <summary>Quay mặt về phía vị trí mục tiêu.</summary>
        public void FaceToward(Vector2 worldTarget)
        {
            float dx = worldTarget.x - Position.x;
            if (Mathf.Abs(dx) <= 0.001f || _rig == null)
            {
                return;
            }

            _rig.SetFacingRight(dx > 0f);
        }

        /// <summary>Phát ngay clip Attack từ khung đầu (A1).</summary>
        public void PlayAttack()
        {
            if (_animator == null || IsDead || IsDespawning)
            {
                return;
            }

            _animator.Play(RigClipNames.Attack, true);
        }

        /// <summary>Phát clip Hurt nếu thực thể không đang vung tay hoặc đã chết.</summary>
        public void PlayHurtIfAllowed()
        {
            if (_animator == null || IsDead || IsDespawning)
            {
                return;
            }

            string current = _animator.Current;
            if (string.Equals(current, RigClipNames.Attack, StringComparison.Ordinal)
                || string.Equals(current, RigClipNames.Die, StringComparison.Ordinal))
            {
                return;
            }

            _animator.Play(RigClipNames.Hurt, true);
        }

        /// <summary>Khựng hình tạm dừng hoạt ảnh trong thời gian ngắn (A2, không dùng Time.timeScale).</summary>
        public void TriggerHitstop(float seconds)
        {
            if (_animator != null && !IsDespawning)
            {
                _animator.PauseFor(seconds);
            }
        }

        /// <summary>Đẩy hình thực thể ra xa nguồn sát thương rồi kéo về trong durationSeconds (A3).</summary>
        public void TriggerKnockback(Vector2 awayFrom, float distanceUnits, float durationSeconds)
        {
            if (_rig == null || distanceUnits <= 0f || durationSeconds <= 0f)
            {
                return;
            }

            Vector2 delta = Position - awayFrom;
            Vector2 dir = delta.sqrMagnitude > 0.0001f
                ? delta.normalized
                : (_rig.FacingRight ? Vector2.left : Vector2.right);

            _knockbackOffset = dir * distanceUnits;
            _knockbackDuration = durationSeconds;
            _knockbackElapsed = 0f;
            _rig.transform.localPosition = new Vector3(_knockbackOffset.x, _knockbackOffset.y, 0f);
        }

        /// <summary>Chớp trắng rig trong đúng số khung hình chỉ định (A3).</summary>
        public void TriggerFlash(int frames)
        {
            if (_rig == null || frames <= 0)
            {
                return;
            }

            _rig.SetFlash(1f);
            _flashing = true;
            _flashEndFrame = Time.frameCount + frames;
        }

        /// <summary>Đánh dấu thực thể đã chết và phát clip Die.</summary>
        public void MarkDead()
        {
            IsDead = true;
            SetHp(0);
            if (_animator != null)
            {
                _animator.Play(RigClipNames.Die, true);
            }
        }

        /// <summary>Hồi sinh thực thể đang chết khi nhận hồi máu có HpAfter > 0.</summary>
        public void Revive(long hpAfter)
        {
            IsDead = false;
            SetHp(hpAfter);
            ResetVisualFeedback();
            if (_animator != null)
            {
                _animator.Resume();
                _animator.Play(RigClipNames.Idle, true);
            }

            if (IsLocal)
            {
                SetPosition(_serverPos);
            }
        }

        /// <summary>Mờ dần toàn bộ hình thực thể rồi hủy GameObject (khi nhận ENTITY_DESPAWN lý do Dead).</summary>
        public void FadeOutAndDestroy(float durationSeconds)
        {
            IsDespawning = true;
            _fadeDuration = Mathf.Max(0.01f, durationSeconds);
            _fadeElapsed = 0f;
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
            if (IsDead || IsDespawning)
            {
                return;
            }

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
            UpdateFlash();
            UpdateKnockback();

            if (IsDespawning)
            {
                UpdateFadeOut();
                return;
            }

            if (!IsLocal && !IsDead)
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
            Kind = view.Kind;
            IsLocal = isLocal;
            _mapSize = mapSize;

            _shadow = new GameObject("bong").AddComponent<SpriteRenderer>();
            _shadow.transform.SetParent(transform, false);
            _shadow.sprite = PlaceholderSprites.Shadow;
            _shadowBaseColor = _shadow.color;

            _animator = RigBuilder.CreateCharacter(transform, "than", RigBuilder.RigHuman, RigBuilder.AnimHuman, RigBuilder.SheetGrayHuman);
            if (_animator != null)
            {
                _rig = _animator.GetComponent<CharacterRig>();
                if (view.Kind == EntityKind.Mob)
                {
                    // Quái tạm dùng rig người tô nâu đỏ và scale 0,85; đổi sang khuôn quái khi có tờ bộ phận.
                    _rig.transform.localScale = new Vector3(MobScale, MobScale, 1f);
                    _rig.SetTint(MobTint);
                }
                else
                {
                    _rig.SetTint(ColorFor(view.Id, isLocal));
                }
            }

            bool isMob = view.Kind == EntityKind.Mob;
            float barY = isMob ? 1.00f : 1.12f;
            float labelY = isMob ? 1.18f : 1.30f;
            Color hpColor = isLocal ? SelfHpColor : (isMob ? MobHpColor : OtherHpColor);
            _healthBar = HealthBarView.Create(transform, barY, hpColor);

            _label = new GameObject("ten").AddComponent<TextMesh>();
            _label.transform.SetParent(transform, false);
            _label.transform.localPosition = new Vector3(0f, labelY, 0f);
            _label.text = view.Name;
            _label.anchor = TextAnchor.MiddleCenter;
            _label.alignment = TextAlignment.Center;
            _label.characterSize = 0.06f;
            _label.fontSize = 48;
            _labelBaseColor = isLocal ? new Color(1f, 0.92f, 0.55f) : Color.white;
            _label.color = _labelBaseColor;
            _label.GetComponent<MeshRenderer>().sortingOrder = LabelSortingOrder;

            UpdateHealth(view.Hp, view.HpMax);
            Face(view.Dir);
            Snap(view.X, view.Y);
            _animLastPos = Position;

            if (view.HpMax > 0 && view.Hp <= 0)
            {
                MarkDead();
            }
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

            if (IsDead || _animator.IsPaused || IsActionClip(_animator.Current))
            {
                return;
            }

            _animator.Play(speed > RunThresholdTilesPerSec ? RigClipNames.Run : RigClipNames.Idle);
        }

        private void UpdateKnockback()
        {
            if (_knockbackDuration <= 0f || _rig == null)
            {
                return;
            }

            _knockbackElapsed += Time.deltaTime;
            if (_knockbackElapsed >= _knockbackDuration)
            {
                _knockbackDuration = 0f;
                _knockbackOffset = Vector2.zero;
                _rig.transform.localPosition = Vector3.zero;
                return;
            }

            float t = _knockbackElapsed / _knockbackDuration;
            Vector2 current = Vector2.Lerp(_knockbackOffset, Vector2.zero, t);
            _rig.transform.localPosition = new Vector3(current.x, current.y, 0f);
        }

        private void UpdateFlash()
        {
            if (!_flashing)
            {
                return;
            }

            if (Time.frameCount >= _flashEndFrame)
            {
                _flashing = false;
                if (_rig != null)
                {
                    _rig.SetFlash(0f);
                }
            }
        }

        private void UpdateFadeOut()
        {
            _fadeElapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(_fadeElapsed / _fadeDuration);

            if (_rig != null)
            {
                _rig.SetAlpha(alpha);
            }

            if (_shadow != null)
            {
                Color s = _shadowBaseColor;
                s.a *= alpha;
                _shadow.color = s;
            }

            if (_healthBar != null)
            {
                _healthBar.SetAlpha(alpha);
            }

            if (_label != null)
            {
                Color c = _labelBaseColor;
                c.a *= alpha;
                _label.color = c;
            }

            if (_fadeElapsed >= _fadeDuration)
            {
                Destroy(gameObject);
            }
        }

        private void ResetVisualFeedback()
        {
            _flashing = false;
            _knockbackDuration = 0f;
            _knockbackOffset = Vector2.zero;
            if (_rig != null)
            {
                _rig.SetFlash(0f);
                _rig.SetAlpha(1f);
                _rig.transform.localPosition = Vector3.zero;
            }

            if (_healthBar != null)
            {
                _healthBar.SetAlpha(1f);
            }

            if (_shadow != null)
            {
                _shadow.color = _shadowBaseColor;
            }

            if (_label != null)
            {
                _label.color = _labelBaseColor;
            }
        }

        private static bool IsActionClip(string clip)
        {
            return string.Equals(clip, RigClipNames.Attack, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Cast, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Hurt, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Die, StringComparison.Ordinal);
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
