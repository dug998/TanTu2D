using System;
using System.Collections.Generic;
using System.Text;
using Game.Client.Data;
using Game.Client.Item;
using Game.Client.Rig;
using Game.Client.Skill;
using Game.Shared.Map;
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
        private const int BurnParticleSortingOffset = 22;
        private const int WeaponGlowSortingOffset = 16;
        private const int WeaponParticleSortingOffset = 17;
        private const float BurnPixelSize = 1f / PlaceholderSprites.PixelsPerUnit;
        private const float MillisecondsPerSecond = 1000f;
        private const float WeaponPulsePeriodSeconds = 1.5f;
        private const string WeaponSocketName = "O_VU_KHI";

        private const string BuffThieu = "BUFF_THIEU";
        private const string BuffCham = "BUFF_CHAM";
        private const string BuffDongBang = "BUFF_DONGBANG";
        private const string BuffPhaGiap = "BUFF_PHAGIAP";
        private const string BuffGiamHoi = "BUFF_GIAM_HOI";
        private const string BuffMienKc = "BUFF_MIEN_KC";

        private static readonly Color MobTint = new Color(0.68f, 0.32f, 0.24f, 1f);
        private static readonly Color SelfHpColor = new Color(0.24f, 0.82f, 0.36f, 1f);
        private static readonly Color MobHpColor = new Color(0.88f, 0.24f, 0.22f, 1f);
        private static readonly Color OtherHpColor = new Color(0.26f, 0.58f, 0.96f, 1f);
        private static readonly Color SlowTintMultiply = new Color(0.70f, 0.88f, 1f, 1f);
        private static readonly Color FreezeTintMultiply = new Color(0.36f, 0.70f, 1f, 1f);
        private static readonly Color BurnColorPrimary = new Color(1f, 0.416f, 0.165f, 1f);
        private static readonly Color BurnColorSecondary = new Color(1f, 0.824f, 0.247f, 1f);

        private struct ActiveBuff
        {
            public string Id;
            public float ExpireAt;
        }

        private readonly List<ActiveBuff> _buffs = new List<ActiveBuff>(6);
        private readonly StringBuilder _buffTextBuilder = new StringBuilder(32);

        private SpriteRenderer _shadow;
        private CharacterRig _rig;
        private RigAnimator _animator;
        private HealthBarView _healthBar;
        private ParticleSystem _burnParticles;
        private ParticleSystemRenderer _burnRenderer;
        private SpriteRenderer _weaponGlowRenderer;
        private ParticleSystem _weaponParticles;
        private ParticleSystemRenderer _weaponParticleRenderer;
        private byte _weaponEnhance;
        private Color _weaponGlowBaseColor = Color.white;
        private Color _baseTint = Color.white;
        private Vector2 _facingDir = Vector2.right;
        private bool _frozenPaused;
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
        public Vector2 FacingDirection => _facingDir;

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
            Vector2 delta = worldTarget - Position;
            if (delta.sqrMagnitude > 0.0001f)
            {
                _facingDir = delta.normalized;
            }

            float dx = delta.x;
            if (Mathf.Abs(dx) <= 0.001f || _rig == null)
            {
                return;
            }

            _rig.SetFacingRight(dx > 0f);
        }

        /// <summary>Quay mặt theo vector hướng cho trước.</summary>
        public void FaceDirection(Vector2 dir)
        {
            if (dir.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            _facingDir = dir.normalized;
            if (Mathf.Abs(_facingDir.x) > 0.001f && _rig != null)
            {
                _rig.SetFacingRight(_facingDir.x > 0f);
            }
        }

        /// <summary>Cập nhật hiệu ứng phát sáng vũ khí theo mức cường hóa và hệ phái (file 04 §3.5).</summary>
        public void UpdateWeaponVisual(byte weaponEnhance, byte weaponPham, byte elem)
        {
            if (Kind == EntityKind.Mob)
            {
                return;
            }

            _weaponEnhance = weaponEnhance;
            _weaponGlowBaseColor = elem != 0
                ? ItemColors.GetElementColor(elem)
                : (weaponPham > 0 ? ItemColors.GetPhamColor(weaponPham) : ItemColors.HoanMyGold);

            if (weaponEnhance >= 16)
            {
                _weaponGlowBaseColor = Color.Lerp(_weaponGlowBaseColor, Color.white, 0.25f);
            }

            if (weaponEnhance < 8)
            {
                if (_weaponGlowRenderer != null)
                {
                    _weaponGlowRenderer.gameObject.SetActive(false);
                }

                if (_weaponParticles != null && _weaponParticles.isPlaying)
                {
                    _weaponParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }

                return;
            }

            EnsureWeaponGlowRenderer();
            if (_weaponGlowRenderer != null)
            {
                _weaponGlowRenderer.gameObject.SetActive(true);
                if (weaponEnhance >= 16)
                {
                    _weaponGlowRenderer.transform.localScale = new Vector3(1.18f, 1.32f, 1f);
                }
                else if (weaponEnhance >= 12)
                {
                    _weaponGlowRenderer.transform.localScale = new Vector3(0.88f, 1.06f, 1f);
                }
                else
                {
                    _weaponGlowRenderer.transform.localScale = new Vector3(0.85f, 1.05f, 1f);
                }

                _weaponGlowRenderer.sortingOrder = _sortingOrder + WeaponGlowSortingOffset;
            }

            UpdateWeaponParticles(weaponEnhance >= 12, weaponEnhance >= 16);
        }

        /// <summary>Cập nhật trạng thái buff/debuff trên thực thể từ gói BUFF_UPDATE.</summary>
        public void ApplyBuffUpdate(BuffUpdate msg)
        {
            if (msg == null || string.IsNullOrEmpty(msg.BuffId))
            {
                return;
            }

            bool freezeRemoved = false;
            int existingIndex = FindBuffIndex(msg.BuffId);

            if (msg.Op == BuffOp.Remove)
            {
                if (existingIndex >= 0)
                {
                    freezeRemoved = string.Equals(msg.BuffId, BuffDongBang, StringComparison.Ordinal);
                    _buffs.RemoveAt(existingIndex);
                }
            }
            else
            {
                float expireAt = msg.RemainMs > 0
                    ? Time.time + msg.RemainMs / MillisecondsPerSecond
                    : float.PositiveInfinity;
                var entry = new ActiveBuff { Id = msg.BuffId, ExpireAt = expireAt };
                if (existingIndex >= 0)
                {
                    _buffs[existingIndex] = entry;
                }
                else
                {
                    _buffs.Add(entry);
                }
            }

            if (freezeRemoved)
            {
                SkillVfx.Current?.PlayIceShatter(Position, _sortingOrder);
            }

            RefreshBuffVisuals();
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

        /// <summary>Phát clip Hurt nếu thực thể không đang vung tay, không đóng băng và chưa chết.</summary>
        public void PlayHurtIfAllowed()
        {
            if (_animator == null || IsDead || IsDespawning || _frozenPaused)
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
            ClearBuffs();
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
            ClearBuffs();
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
        public void PredictLocal(byte dir, float speed, float dt, CollisionGrid grid)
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

            Vec2 result = MoveCollision.Slide(grid, Position.x, Position.y, next.x - Position.x, next.y - Position.y);
            SetPosition(new Vector2(result.X, result.Y));
        }

        private void Update()
        {
            UpdateFlash();
            UpdateKnockback();
            UpdateBuffs();
            UpdateWeaponGlowPulse();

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
                    bool hare = view.TemplateId == "MOB_001";
                    if (hare) _rig.SetSheet(PartSheet.Village("MOB_001", 0));
                    else _rig.transform.localScale = new Vector3(MobScale, MobScale, 1f);
                    _baseTint = hare ? Color.white : MobTint;
                    _rig.SetTint(_baseTint);
                }
                else
                {
                    _costume = view.TemplateId == "CHR_ALL_F_T0" ? "CHR_ALL_F_T0" : "CHR_ALL_M_T0";
                    _rig.SetSheet(PartSheet.Village(_costume, 0));
                    _baseTint = Color.white;
                    _rig.SetTint(_baseTint);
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
            UpdateWeaponVisual(view.WeaponEnhance, view.WeaponPham, view.Elem);
            Face(view.Dir);
            Snap(view.X, view.Y);
            _animLastPos = Position;

            if (view.HpMax > 0 && view.Hp <= 0)
            {
                MarkDead();
            }
        }

        internal static int SortOrder(float y) => -Mathf.RoundToInt(y * SortingScale);

        private void SetPosition(Vector2 pos)
        {
            pos.x = Mathf.Clamp(pos.x, 0f, _mapSize.x);
            pos.y = Mathf.Clamp(pos.y, 0f, _mapSize.y);
            Position = pos;
            transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            int order = SortOrder(pos.y);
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

            if (_burnRenderer != null)
            {
                _burnRenderer.sortingOrder = order + BurnParticleSortingOffset;
            }

            if (_weaponGlowRenderer != null)
            {
                _weaponGlowRenderer.sortingOrder = order + WeaponGlowSortingOffset;
            }

            if (_weaponParticleRenderer != null)
            {
                _weaponParticleRenderer.sortingOrder = order + WeaponParticleSortingOffset;
            }
        }

        private void Face(byte dir)
        {
            // Sprite nhìn sang phải (art bible); hướng 3, 4, 5 là bên trái thì lật.
            if (dir == MoveDir.Stop)
            {
                return;
            }

            Vec2 v = MoveDir.ToVector(dir);
            if (v.LengthSquared > 0.0001f)
            {
                _facingDir = new Vector2(v.X, v.Y);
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

            if (_weaponGlowRenderer != null && _weaponGlowRenderer.gameObject.activeSelf)
            {
                Color w = _weaponGlowBaseColor;
                w.a *= alpha;
                _weaponGlowRenderer.color = w;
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

        private void UpdateBuffs()
        {
            if (_buffs.Count == 0)
            {
                return;
            }

            float now = Time.time;
            bool changed = false;
            bool freezeExpired = false;

            for (int i = _buffs.Count - 1; i >= 0; i--)
            {
                if (now >= _buffs[i].ExpireAt)
                {
                    if (string.Equals(_buffs[i].Id, BuffDongBang, StringComparison.Ordinal))
                    {
                        freezeExpired = true;
                    }

                    _buffs.RemoveAt(i);
                    changed = true;
                }
            }

            if (changed)
            {
                if (freezeExpired)
                {
                    SkillVfx.Current?.PlayIceShatter(Position, _sortingOrder);
                }

                RefreshBuffVisuals();
            }
        }

        private void ClearBuffs()
        {
            if (_buffs.Count == 0 && !_frozenPaused)
            {
                return;
            }

            _buffs.Clear();
            RefreshBuffVisuals();
        }

        private int FindBuffIndex(string buffId)
        {
            for (int i = 0; i < _buffs.Count; i++)
            {
                if (string.Equals(_buffs[i].Id, buffId, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private void RefreshBuffVisuals()
        {
            bool hasBurn = false;
            bool hasSlow = false;
            bool hasFreeze = false;

            _buffTextBuilder.Clear();
            for (int i = 0; i < _buffs.Count; i++)
            {
                string id = _buffs[i].Id;
                if (string.Equals(id, BuffThieu, StringComparison.Ordinal))
                {
                    hasBurn = true;
                }
                else if (string.Equals(id, BuffCham, StringComparison.Ordinal))
                {
                    hasSlow = true;
                }
                else if (string.Equals(id, BuffDongBang, StringComparison.Ordinal))
                {
                    hasFreeze = true;
                }
                else if (IsLabelBuff(id))
                {
                    if (_buffTextBuilder.Length > 0)
                    {
                        _buffTextBuilder.Append(" · ");
                    }

                    _buffTextBuilder.Append(ClientData.BuffName(id));
                }
            }

            if (_rig != null)
            {
                if (hasFreeze)
                {
                    _rig.SetTint(_baseTint * FreezeTintMultiply);
                }
                else if (hasSlow)
                {
                    _rig.SetTint(_baseTint * SlowTintMultiply);
                }
                else
                {
                    _rig.SetTint(_baseTint);
                }
            }

            if (hasFreeze && !_frozenPaused)
            {
                _frozenPaused = true;
                _animator?.Pause();
            }
            else if (!hasFreeze && _frozenPaused)
            {
                _frozenPaused = false;
                _animator?.Resume();
            }

            UpdateBurnParticles(hasBurn);
            _healthBar?.SetBuffText(_buffTextBuilder.Length > 0 ? _buffTextBuilder.ToString() : "");
        }

        private void UpdateBurnParticles(bool active)
        {
            if (active)
            {
                if (_burnParticles == null)
                {
                    CreateBurnParticles();
                }

                if (_burnRenderer != null)
                {
                    _burnRenderer.sortingOrder = _sortingOrder + BurnParticleSortingOffset;
                }

                if (!_burnParticles.isPlaying)
                {
                    _burnParticles.Play();
                }
            }
            else if (_burnParticles != null && _burnParticles.isPlaying)
            {
                _burnParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        private void CreateBurnParticles()
        {
            var go = new GameObject("vfx_BUFF_THIEU");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0.42f, 0f);

            _burnParticles = go.AddComponent<ParticleSystem>();
            _burnParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = _burnParticles.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.58f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
            main.startSize = new ParticleSystem.MinMaxCurve(BurnPixelSize * 1.5f, BurnPixelSize * 2.5f);
            main.startColor = new ParticleSystem.MinMaxGradient(BurnColorPrimary, BurnColorSecondary);
            main.maxParticles = 20;

            ParticleSystem.EmissionModule emission = _burnParticles.emission;
            emission.rateOverTime = 14f;

            ParticleSystem.ShapeModule shape = _burnParticles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.45f, 0.45f, 0f);

            ParticleSystem.VelocityOverLifetimeModule velocity = _burnParticles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            _burnRenderer = _burnParticles.GetComponent<ParticleSystemRenderer>();
            _burnRenderer.sharedMaterial = SkillVfxMaterials.GetAdditiveMaterial();
            _burnRenderer.sortingOrder = _sortingOrder + BurnParticleSortingOffset;
        }

        private void UpdateWeaponGlowPulse()
        {
            if (_weaponEnhance < 8 || _weaponGlowRenderer == null || !_weaponGlowRenderer.gameObject.activeSelf || IsDespawning)
            {
                return;
            }

            float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * (Mathf.PI * 2f / WeaponPulsePeriodSeconds));
            float minAlpha;
            float maxAlpha;
            if (_weaponEnhance >= 16)
            {
                minAlpha = 0.72f;
                maxAlpha = 1.0f;
            }
            else if (_weaponEnhance >= 12)
            {
                minAlpha = 0.50f;
                maxAlpha = 0.90f;
            }
            else
            {
                minAlpha = 0.55f;
                maxAlpha = 0.95f;
            }

            Color c = _weaponGlowBaseColor;
            c.a = Mathf.Lerp(minAlpha, maxAlpha, wave);
            _weaponGlowRenderer.color = c;
        }

        private void EnsureWeaponGlowRenderer()
        {
            if (_weaponGlowRenderer != null)
            {
                return;
            }

            Transform socket = _rig != null ? _rig.GetSocket(WeaponSocketName) : null;
            Transform parent = socket != null ? socket : (_rig != null ? _rig.transform : transform);
            var go = new GameObject("SangVuKhi");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;

            _weaponGlowRenderer = go.AddComponent<SpriteRenderer>();
            _weaponGlowRenderer.sprite = PlaceholderSprites.WeaponGlow;
            _weaponGlowRenderer.sortingOrder = _sortingOrder + WeaponGlowSortingOffset;
        }

        private void UpdateWeaponParticles(bool active, bool strong)
        {
            if (!active)
            {
                if (_weaponParticles != null && _weaponParticles.isPlaying)
                {
                    _weaponParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }

                return;
            }

            if (_weaponParticles == null)
            {
                CreateWeaponParticles();
            }

            ParticleSystem.MainModule main = _weaponParticles.main;
            Color subCol = Color.Lerp(_weaponGlowBaseColor, Color.white, 0.55f);
            main.startColor = new ParticleSystem.MinMaxGradient(_weaponGlowBaseColor, subCol);
            main.startSize = strong
                ? new ParticleSystem.MinMaxCurve(BurnPixelSize * 1.8f, BurnPixelSize * 3.0f)
                : new ParticleSystem.MinMaxCurve(BurnPixelSize * 1.3f, BurnPixelSize * 2.2f);

            ParticleSystem.EmissionModule emission = _weaponParticles.emission;
            emission.rateOverTime = strong ? 20f : 10f;

            if (_weaponParticleRenderer != null)
            {
                _weaponParticleRenderer.sortingOrder = _sortingOrder + WeaponParticleSortingOffset;
            }

            if (!_weaponParticles.isPlaying)
            {
                _weaponParticles.Play();
            }
        }

        private void CreateWeaponParticles()
        {
            Transform socket = _rig != null ? _rig.GetSocket(WeaponSocketName) : null;
            Transform parent = socket != null ? socket : (_rig != null ? _rig.transform : transform);
            var go = new GameObject("HatVuKhi");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.14f, 0f);

            _weaponParticles = go.AddComponent<ParticleSystem>();
            _weaponParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = _weaponParticles.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.32f, 0.55f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.startSize = new ParticleSystem.MinMaxCurve(BurnPixelSize * 1.3f, BurnPixelSize * 2.2f);
            main.maxParticles = 24;

            ParticleSystem.EmissionModule emission = _weaponParticles.emission;
            emission.rateOverTime = 10f;

            ParticleSystem.ShapeModule shape = _weaponParticles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.14f;

            ParticleSystem.VelocityOverLifetimeModule vel = _weaponParticles.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.Local;
            vel.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
            vel.y = new ParticleSystem.MinMaxCurve(0.18f, 0.48f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            _weaponParticleRenderer = _weaponParticles.GetComponent<ParticleSystemRenderer>();
            _weaponParticleRenderer.sharedMaterial = SkillVfxMaterials.GetAdditiveMaterial();
            _weaponParticleRenderer.sortingOrder = _sortingOrder + WeaponParticleSortingOffset;
        }

        private static bool IsLabelBuff(string id)
        {
            return string.Equals(id, BuffPhaGiap, StringComparison.Ordinal)
                || string.Equals(id, BuffGiamHoi, StringComparison.Ordinal)
                || string.Equals(id, BuffMienKc, StringComparison.Ordinal);
        }

        private static bool IsActionClip(string clip)
        {
            return string.Equals(clip, RigClipNames.Attack, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Cast, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Hurt, StringComparison.Ordinal)
                || string.Equals(clip, RigClipNames.Die, StringComparison.Ordinal);
        }

        private string _costume;
        private int _gear;

        internal void Dress(ItemView[] equipped)
        {
            if (_rig == null || !IsLocal || _costume == null) return;
            int next = (equipped[Game.Shared.Item.EquipSlots.IndexOf("AO")] != null ? 1 : 0)
                | (equipped[Game.Shared.Item.EquipSlots.IndexOf("GI")] != null ? 2 : 0)
                | (equipped[Game.Shared.Item.EquipSlots.IndexOf("VK")] != null ? 4 : 0);
            if (_gear == next) return;
            _gear = next;
            _rig.SetSheet(PartSheet.Village(_costume, next));
        }
    }
}
