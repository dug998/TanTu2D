using System;
using System.Globalization;
using Game.Client.Data;
using Game.Shared.Net.Messages;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Skill
{
    /// <summary>
    /// Một thể hiện VFX chiêu thức / hiệu ứng tái sử dụng qua <see cref="GUPool"/>.
    /// Kết hợp decal mặt đất (MeshFilter/MeshRenderer dưới nhân vật) và 2 ParticleSystem hạt vuông pixel (chính + phụ).
    /// </summary>
    public sealed class SkillVfxInstance : MonoBehaviour, IPoolable
    {
        private const float PixelSize = 1f / 64f;
        private const int DecalSortingOrder = -10000;
        private const int ParticleSortingOffset = 30;
        private const float DecalBaseAlpha = 0.40f;
        private const float OtherPlayerAlpha = 0.45f;
        private const float DecalExpandSeconds = 0.15f;
        private const float DecalFadeSeconds = 0.36f;
        private const float MeleeMaxRangeTiles = 2f;
        private const float ProjectileMinSeconds = 0.15f;
        private const float ProjectileMaxSeconds = 0.25f;
        private const float ProjectileSpeedTilesPerSec = 22f;
        private const float BodyLiftY = 0.35f;
        private const int CircleSegments = 24;
        private const int ConeSegments = 16;

        private static readonly int ColorPropId = Shader.PropertyToID("_Color");
        private static readonly int BaseColorPropId = Shader.PropertyToID("_BaseColor");
        private static readonly Color IceMainColor = new Color(0.384f, 0.776f, 1f, 1f);
        private static readonly Color IceSubColor = new Color(0.902f, 0.984f, 1f, 1f);
        private static readonly Color MobDeathMainColor = new Color(1f, 0.98f, 0.86f, 1f);
        private static readonly Color MobDeathSubColor = new Color(1f, 0.86f, 0.36f, 1f);

        private enum ActiveMode
        {
            None,
            StaticBurst,
            Projectile,
            SectJoinGlow
        }

        private Transform _decalTransform;
        private MeshFilter _decalFilter;
        private MeshRenderer _decalRenderer;
        private Mesh _decalMesh;
        private MaterialPropertyBlock _decalMpb;
        private ParticleSystem _mainParticles;
        private ParticleSystem _subParticles;
        private ParticleSystemRenderer _mainRenderer;
        private ParticleSystemRenderer _subRenderer;

        private readonly Vector3[] _circleVerts = new Vector3[CircleSegments + 2];
        private readonly int[] _circleTris = new int[CircleSegments * 3];
        private readonly Vector3[] _coneVerts = new Vector3[ConeSegments + 2];
        private readonly int[] _coneTris = new int[ConeSegments * 3];
        private readonly Vector3[] _rectVerts = new Vector3[4];
        private readonly int[] _rectTris = { 0, 1, 2, 0, 2, 3 };

        private ActiveMode _mode;
        private bool _playing;
        private float _elapsed;
        private float _totalDuration;

        private bool _hasDecal;
        private bool _decalExpandLengthOnly;
        private float _decalTargetScale;
        private float _decalExpandDuration;
        private float _decalFadeDuration;
        private Color _decalBaseColor;

        private Vector3 _projStart;
        private Vector3 _projEnd;
        private float _projDuration;
        private bool _projImpacted;
        private float _projEmitAccum;
        private Color _mainColor;
        private Color _subColor;

        private Transform _followTarget;
        private float _glowEmitAccum;

        private Action<SkillVfxInstance> _onCompleted;

        /// <summary>Tạo bản mẫu ẩn một lần để làm khóa pool trong <see cref="GUPool"/>.</summary>
        public static SkillVfxInstance CreateTemplate(Transform parent)
        {
            var root = new GameObject("SkillVfxMau");
            root.transform.SetParent(parent, false);
            root.SetActive(false);

            var decalGo = new GameObject("Decal");
            decalGo.transform.SetParent(root.transform, false);
            decalGo.AddComponent<MeshFilter>();
            MeshRenderer decalMr = decalGo.AddComponent<MeshRenderer>();
            decalMr.sortingOrder = DecalSortingOrder;
            decalGo.SetActive(false);

            CreateParticleChild(root.transform, "HatChinh", 64);
            CreateParticleChild(root.transform, "HatPhu", 48);

            SkillVfxInstance inst = root.AddComponent<SkillVfxInstance>();
            inst.CacheChildren();
            return inst;
        }

        /// <summary>Phát VFX cho một gói CAST_START theo dòng vfx_spec.csv.</summary>
        public void PlaySkill(
            CastStart msg,
            VfxSpecRow spec,
            bool isSelf,
            bool useAdditive,
            int casterSortingOrder,
            Action<SkillVfxInstance> onCompleted)
        {
            EnsureSetup();
            ResetState();
            _onCompleted = onCompleted;

            float visibility = isSelf ? 1f : OtherPlayerAlpha;
            Color mainCol = SanitizePlayerColor(spec != null ? spec.MauChinh : Color.white);
            Color subCol = SanitizePlayerColor(spec != null ? spec.MauPhu : Color.white);
            mainCol.a = visibility;
            subCol.a = visibility;
            _mainColor = mainCol;
            _subColor = subCol;

            Material particleMat = useAdditive ? SkillVfxMaterials.GetAdditiveMaterial() : SkillVfxMaterials.GetAlphaMaterial();
            _mainRenderer.sharedMaterial = particleMat;
            _subRenderer.sharedMaterial = particleMat;

            int particleOrder = casterSortingOrder + ParticleSortingOffset;
            _mainRenderer.sortingOrder = particleOrder;
            _subRenderer.sortingOrder = particleOrder + 1;
            _decalRenderer.sortingOrder = DecalSortingOrder;

            ResetParticleGravity(0f);

            Vector2 from = new Vector2(msg.FromX, msg.FromY);
            Vector2 to = new Vector2(msg.ToX, msg.ToY);
            Vector2 dir = ResolveDirection(msg.DirX, msg.DirY, from, to);
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            string hinh = spec != null ? (spec.Hinh ?? "") : "";
            string kichThuoc = spec != null ? (spec.KichThuoc ?? "") : "";

            switch (hinh)
            {
                case "DAN_DON":
                    SetupSingleTarget(msg, kichThuoc, from, to, dir, angleDeg);
                    break;
                case "HINH_CHU_NHAT":
                    SetupRectangle(kichThuoc, from, dir, angleDeg, mainCol, visibility);
                    break;
                case "TRON_QUANH_NGUOI":
                    SetupCircle(kichThuoc, from, mainCol, visibility);
                    break;
                case "TRON_TAI_DIEM":
                    SetupCircle(kichThuoc, to, mainCol, visibility);
                    break;
                case "HINH_NON":
                    SetupCone(kichThuoc, from, dir, angleDeg, mainCol, visibility);
                    break;
                case "VET_LUOT":
                    SetupDashTrail(kichThuoc, from, to, dir);
                    break;
                default:
                    SetupCircle("r0.75", from, mainCol, visibility);
                    break;
            }

            _playing = true;
        }

        /// <summary>Phát hiệu ứng mảnh băng vỡ vụn khi gỡ BUFF_DONGBANG.</summary>
        public void PlayIceShatter(Vector2 worldPos, int sortingOrder, Action<SkillVfxInstance> onCompleted)
        {
            EnsureSetup();
            ResetState();
            _onCompleted = onCompleted;

            _mainColor = IceMainColor;
            _subColor = IceSubColor;
            Material alphaMat = SkillVfxMaterials.GetAlphaMaterial();
            _mainRenderer.sharedMaterial = alphaMat;
            _subRenderer.sharedMaterial = alphaMat;
            _mainRenderer.sortingOrder = sortingOrder + ParticleSortingOffset;
            _subRenderer.sortingOrder = sortingOrder + ParticleSortingOffset + 1;

            ResetParticleGravity(1.1f);
            transform.position = new Vector3(worldPos.x, worldPos.y + BodyLiftY, 0f);

            var ep = new ParticleSystem.EmitParams();
            for (int i = 0; i < 12; i++)
            {
                float rad = (i / 12f) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.2f, 0.2f);
                float speed = UnityEngine.Random.Range(1.2f, 2.4f);
                ep.position = new Vector3(worldPos.x, worldPos.y + BodyLiftY, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed + 0.8f, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = UnityEngine.Random.Range(0.24f, 0.36f);
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < 8; i++)
            {
                float rad = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float speed = UnityEngine.Random.Range(0.8f, 1.8f);
                ep.position = new Vector3(worldPos.x, worldPos.y + BodyLiftY, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed + 1.0f, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1.5f, 2.5f);
                ep.startLifetime = UnityEngine.Random.Range(0.20f, 0.32f);
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.42f;
            _playing = true;
        }

        /// <summary>Phát vòng sáng màu hệ nở ra + hạt bốc lên quanh chân khi bái nhập tông phái.</summary>
        public void PlaySectJoinGlow(Transform target, Color elementColor, int sortingOrder, Action<SkillVfxInstance> onCompleted)
        {
            EnsureSetup();
            ResetState();
            _onCompleted = onCompleted;

            _followTarget = target;
            _mainColor = SanitizePlayerColor(elementColor);
            _mainColor.a = 1f;
            _subColor = Color.Lerp(_mainColor, Color.white, 0.5f);
            _subColor.a = 1f;

            Material mat = SkillVfxMaterials.GetAdditiveMaterial();
            _mainRenderer.sharedMaterial = mat;
            _subRenderer.sharedMaterial = mat;
            _mainRenderer.sortingOrder = sortingOrder + ParticleSortingOffset;
            _subRenderer.sortingOrder = sortingOrder + ParticleSortingOffset + 1;
            _decalRenderer.sortingOrder = DecalSortingOrder;

            ResetParticleGravity(0f);

            Vector3 pos = target != null ? target.position : Vector3.zero;
            transform.position = new Vector3(pos.x, pos.y, 0f);

            BuildUnitCircleMesh();
            _hasDecal = true;
            _decalTargetScale = 1.4f;
            _decalExpandDuration = 0.6f;
            _decalFadeDuration = 1.2f;
            _decalBaseColor = _mainColor;
            _decalBaseColor.a = 0.45f;
            _decalTransform.localPosition = Vector3.zero;
            _decalTransform.localRotation = Quaternion.identity;
            _decalTransform.localScale = new Vector3(0.2f, 0.2f, 1f);
            _decalTransform.gameObject.SetActive(true);
            ApplyDecalColor(_decalBaseColor);

            EmitRingBurst(new Vector2(pos.x, pos.y), 0.7f, 16, 10, 0.55f);

            _mode = ActiveMode.SectJoinGlow;
            _totalDuration = 1.25f;
            _playing = true;
        }

        /// <summary>Phát chùm 16–24 hạt sáng trắng-vàng bay lên tản ra trong 0,6 giây khi quái chết (A7).</summary>
        public void PlayMobDeathBurst(Vector2 worldPos, int sortingOrder, Action<SkillVfxInstance> onCompleted)
        {
            EnsureSetup();
            ResetState();
            _onCompleted = onCompleted;

            _mainColor = MobDeathMainColor;
            _subColor = MobDeathSubColor;

            Material mat = SkillVfxMaterials.GetAdditiveMaterial();
            _mainRenderer.sharedMaterial = mat;
            _subRenderer.sharedMaterial = mat;
            _mainRenderer.sortingOrder = sortingOrder + ParticleSortingOffset;
            _subRenderer.sortingOrder = sortingOrder + ParticleSortingOffset + 1;

            ResetParticleGravity(-0.25f);
            transform.position = new Vector3(worldPos.x, worldPos.y + BodyLiftY, 0f);

            int totalCount = UnityEngine.Random.Range(16, 25);
            int mainCount = totalCount * 6 / 10;
            int subCount = totalCount - mainCount;
            var ep = new ParticleSystem.EmitParams();

            for (int i = 0; i < mainCount; i++)
            {
                float rad = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float spread = UnityEngine.Random.Range(0.25f, 1.15f);
                ep.position = new Vector3(
                    worldPos.x + UnityEngine.Random.Range(-0.22f, 0.22f),
                    worldPos.y + BodyLiftY + UnityEngine.Random.Range(-0.15f, 0.25f),
                    0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * spread, UnityEngine.Random.Range(0.65f, 1.55f), 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3.5f);
                ep.startLifetime = UnityEngine.Random.Range(0.42f, 0.60f);
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < subCount; i++)
            {
                float rad = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float spread = UnityEngine.Random.Range(0.35f, 1.35f);
                ep.position = new Vector3(
                    worldPos.x + UnityEngine.Random.Range(-0.20f, 0.20f),
                    worldPos.y + BodyLiftY + UnityEngine.Random.Range(-0.10f, 0.22f),
                    0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * spread, UnityEngine.Random.Range(0.55f, 1.40f), 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1.5f, 2.8f);
                ep.startLifetime = UnityEngine.Random.Range(0.38f, 0.58f);
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.62f;
            _playing = true;
        }

        public void OnSpawn()
        {
            EnsureSetup();
            ResetState();
        }

        public void OnDespawn()
        {
            ResetState();
        }

        private void OnDestroy()
        {
            if (_decalMesh != null)
            {
                Destroy(_decalMesh);
                _decalMesh = null;
            }
        }

        private void Update()
        {
            if (!_playing)
            {
                return;
            }

            float dt = Time.deltaTime;
            _elapsed += dt;

            if (_hasDecal)
            {
                UpdateDecal();
            }

            if (_mode == ActiveMode.Projectile)
            {
                UpdateProjectile(dt);
            }
            else if (_mode == ActiveMode.SectJoinGlow)
            {
                UpdateSectJoinGlow(dt);
            }

            if (_elapsed >= _totalDuration)
            {
                FinishAndDespawn();
            }
        }

        private void SetupSingleTarget(CastStart msg, string kichThuoc, Vector2 from, Vector2 to, Vector2 dir, float angleDeg)
        {
            float range = ParseLeadingFloat(kichThuoc, ClientData.SkillTamTiles(msg.SkillId));
            if (range <= 0f)
            {
                range = 1.5f;
            }

            if (range <= MeleeMaxRangeTiles)
            {
                Vector2 hitCenter = (to - from).sqrMagnitude > 0.01f
                    ? to
                    : from + dir * Mathf.Min(0.8f, range * 0.5f);
                transform.position = new Vector3(hitCenter.x, hitCenter.y, 0f);
                EmitMeleeSlashArc(hitCenter, angleDeg, Mathf.Min(0.7f, range * 0.45f));
                _mode = ActiveMode.StaticBurst;
                _totalDuration = 0.38f;
                return;
            }

            // Đạn bay từ caster tới điểm mục tiêu trong 0,15–0,25 giây rồi bung nhỏ.
            Vector2 targetPos = (to - from).sqrMagnitude > 0.04f ? to : from + dir * range;
            _projStart = new Vector3(from.x, from.y + BodyLiftY, 0f);
            _projEnd = new Vector3(targetPos.x, targetPos.y + BodyLiftY, 0f);
            float dist = Vector3.Distance(_projStart, _projEnd);
            _projDuration = Mathf.Clamp(dist / ProjectileSpeedTilesPerSec, ProjectileMinSeconds, ProjectileMaxSeconds);
            _projImpacted = false;
            _projEmitAccum = 0f;

            transform.position = _projStart;
            EmitProjectileHead(_projStart);

            _mode = ActiveMode.Projectile;
            _totalDuration = _projDuration + 0.30f;
        }

        private void SetupRectangle(string kichThuoc, Vector2 from, Vector2 dir, float angleDeg, Color mainCol, float visibility)
        {
            ParseRectSize(kichThuoc, out float length, out float width);
            transform.position = new Vector3(from.x, from.y, 0f);

            BuildRectMesh(length, width);
            _hasDecal = true;
            _decalExpandLengthOnly = true;
            _decalTargetScale = 1f;
            _decalExpandDuration = 0.08f;
            _decalFadeDuration = DecalFadeSeconds;
            _decalBaseColor = mainCol;
            _decalBaseColor.a = DecalBaseAlpha * visibility;
            _decalTransform.localPosition = Vector3.zero;
            _decalTransform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
            _decalTransform.localScale = new Vector3(0.25f, 1f, 1f);
            _decalTransform.gameObject.SetActive(true);
            ApplyDecalColor(_decalBaseColor);

            Vector2 perp = new Vector2(-dir.y, dir.x);
            float halfW = width * 0.42f;
            var ep = new ParticleSystem.EmitParams();

            for (int i = 0; i < 20; i++)
            {
                float along = UnityEngine.Random.Range(0.05f, length * 0.65f);
                float across = UnityEngine.Random.Range(-halfW, halfW);
                float life = UnityEngine.Random.Range(0.18f, 0.30f);
                float maxDist = Mathf.Max(0.1f, length - along);
                float speed = Mathf.Min(maxDist / life, UnityEngine.Random.Range(3.2f, 5.5f));
                Vector2 p = from + dir * along + perp * across;
                ep.position = new Vector3(p.x, p.y + BodyLiftY * 0.6f, 0f);
                ep.velocity = new Vector3(dir.x * speed, dir.y * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = life;
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < 12; i++)
            {
                float along = UnityEngine.Random.Range(0.05f, length * 0.75f);
                float across = UnityEngine.Random.Range(-halfW, halfW);
                float life = UnityEngine.Random.Range(0.14f, 0.24f);
                float maxDist = Mathf.Max(0.1f, length - along);
                float speed = Mathf.Min(maxDist / life, UnityEngine.Random.Range(4.0f, 6.5f));
                Vector2 p = from + dir * along + perp * across;
                ep.position = new Vector3(p.x, p.y + BodyLiftY * 0.6f, 0f);
                ep.velocity = new Vector3(dir.x * speed, dir.y * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1f, 2f);
                ep.startLifetime = life;
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.44f;
        }

        private void SetupCircle(string kichThuoc, Vector2 center, Color mainCol, float visibility)
        {
            float radius = ParseRadius(kichThuoc, 1.5f);
            transform.position = new Vector3(center.x, center.y, 0f);

            BuildUnitCircleMesh();
            _hasDecal = true;
            _decalTargetScale = radius;
            _decalExpandDuration = DecalExpandSeconds;
            _decalFadeDuration = DecalFadeSeconds;
            _decalBaseColor = mainCol;
            _decalBaseColor.a = DecalBaseAlpha * visibility;
            _decalTransform.localPosition = Vector3.zero;
            _decalTransform.localRotation = Quaternion.identity;
            _decalTransform.localScale = Vector3.zero;
            _decalTransform.gameObject.SetActive(true);
            ApplyDecalColor(_decalBaseColor);

            EmitRingBurst(center, radius, 22, 14, 0.30f);

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.46f;
        }

        private void SetupCone(string kichThuoc, Vector2 from, Vector2 dir, float angleDeg, Color mainCol, float visibility)
        {
            ParseConeSize(kichThuoc, out float radius, out float coneDeg);
            transform.position = new Vector3(from.x, from.y, 0f);

            BuildUnitConeMesh(coneDeg);
            _hasDecal = true;
            _decalTargetScale = radius;
            _decalExpandDuration = DecalExpandSeconds;
            _decalFadeDuration = DecalFadeSeconds;
            _decalBaseColor = mainCol;
            _decalBaseColor.a = DecalBaseAlpha * visibility;
            _decalTransform.localPosition = Vector3.zero;
            _decalTransform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
            _decalTransform.localScale = Vector3.zero;
            _decalTransform.gameObject.SetActive(true);
            ApplyDecalColor(_decalBaseColor);

            float halfRad = coneDeg * 0.5f * Mathf.Deg2Rad;
            float baseRad = angleDeg * Mathf.Deg2Rad;
            var ep = new ParticleSystem.EmitParams();

            for (int i = 0; i < 24; i++)
            {
                float rad = baseRad + UnityEngine.Random.Range(-halfRad, halfRad);
                float life = UnityEngine.Random.Range(0.20f, 0.32f);
                float targetDist = UnityEngine.Random.Range(radius * 0.45f, radius * 0.92f);
                float speed = targetDist / life;
                ep.position = new Vector3(from.x, from.y + BodyLiftY * 0.5f, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = life;
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < 14; i++)
            {
                float rad = baseRad + UnityEngine.Random.Range(-halfRad, halfRad);
                float life = UnityEngine.Random.Range(0.16f, 0.26f);
                float targetDist = UnityEngine.Random.Range(radius * 0.5f, radius * 0.95f);
                float speed = targetDist / life;
                ep.position = new Vector3(from.x, from.y + BodyLiftY * 0.5f, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1f, 2f);
                ep.startLifetime = life;
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.46f;
        }

        private void SetupDashTrail(string kichThuoc, Vector2 from, Vector2 to, Vector2 dir)
        {
            ParseRectSize(kichThuoc, out float length, out float width);
            Vector2 end = (to - from).sqrMagnitude > 0.04f ? to : from + dir * length;
            Vector2 delta = end - from;
            float dist = delta.magnitude;
            Vector2 stepDir = dist > 0.001f ? delta / dist : dir;
            Vector2 perp = new Vector2(-stepDir.y, stepDir.x);
            float halfW = width * 0.35f;

            transform.position = new Vector3(end.x, end.y, 0f);
            var ep = new ParticleSystem.EmitParams();

            const int trailCount = 24;
            for (int i = 0; i < trailCount; i++)
            {
                float t = i / (float)(trailCount - 1);
                float across = UnityEngine.Random.Range(-halfW, halfW);
                Vector2 p = Vector2.Lerp(from, end, t) + perp * across;
                ep.position = new Vector3(p.x, p.y + BodyLiftY, 0f);
                ep.velocity = new Vector3(-stepDir.x * 0.4f, UnityEngine.Random.Range(0.2f, 0.6f), 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = UnityEngine.Random.Range(0.22f, 0.36f);
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < 14; i++)
            {
                float t = UnityEngine.Random.Range(0f, 1f);
                float across = UnityEngine.Random.Range(-halfW, halfW);
                Vector2 p = Vector2.Lerp(from, end, t) + perp * across;
                ep.position = new Vector3(p.x, p.y + BodyLiftY, 0f);
                ep.velocity = new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(0.3f, 0.8f), 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1f, 2f);
                ep.startLifetime = UnityEngine.Random.Range(0.18f, 0.30f);
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }

            _mode = ActiveMode.StaticBurst;
            _totalDuration = 0.42f;
        }

        private void EmitMeleeSlashArc(Vector2 center, float angleDeg, float arcRadius)
        {
            const int mainCount = 14;
            const int subCount = 10;
            float startDeg = angleDeg - 45f;
            var ep = new ParticleSystem.EmitParams();

            for (int i = 0; i < mainCount; i++)
            {
                float t = i / (float)(mainCount - 1);
                float rad = (startDeg + 90f * t) * Mathf.Deg2Rad;
                float r = arcRadius * UnityEngine.Random.Range(0.75f, 1.0f);
                Vector3 pos = new Vector3(center.x + Mathf.Cos(rad) * r * 0.4f, center.y + BodyLiftY + Mathf.Sin(rad) * r * 0.4f, 0f);
                float speed = UnityEngine.Random.Range(0.9f, 1.8f);
                ep.position = pos;
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = UnityEngine.Random.Range(0.16f, 0.24f);
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < subCount; i++)
            {
                float t = i / (float)(subCount - 1);
                float rad = (startDeg + 90f * t) * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(center.x + Mathf.Cos(rad) * arcRadius * 0.55f, center.y + BodyLiftY + Mathf.Sin(rad) * arcRadius * 0.55f, 0f);
                float speed = UnityEngine.Random.Range(1.0f, 2.0f);
                ep.position = pos;
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1.5f, 2.5f);
                ep.startLifetime = UnityEngine.Random.Range(0.14f, 0.22f);
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }
        }

        private void EmitRingBurst(Vector2 center, float radius, int mainCount, int subCount, float maxLife)
        {
            var ep = new ParticleSystem.EmitParams();
            for (int i = 0; i < mainCount; i++)
            {
                float rad = (i / (float)mainCount) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.12f, 0.12f);
                float life = UnityEngine.Random.Range(maxLife * 0.7f, maxLife);
                float targetR = UnityEngine.Random.Range(radius * 0.55f, radius * 0.92f);
                float speed = targetR / life;
                ep.position = new Vector3(center.x, center.y + BodyLiftY * 0.4f, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(2f, 3f);
                ep.startLifetime = life;
                ep.startColor = _mainColor;
                _mainParticles.Emit(ep, 1);
            }

            for (int i = 0; i < subCount; i++)
            {
                float rad = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float life = UnityEngine.Random.Range(maxLife * 0.6f, maxLife * 0.9f);
                float targetR = UnityEngine.Random.Range(radius * 0.45f, radius * 0.95f);
                float speed = targetR / life;
                ep.position = new Vector3(center.x, center.y + BodyLiftY * 0.4f, 0f);
                ep.velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f);
                ep.startSize = PixelSize * UnityEngine.Random.Range(1f, 2f);
                ep.startLifetime = life;
                ep.startColor = _subColor;
                _subParticles.Emit(ep, 1);
            }
        }

        private void UpdateProjectile(float dt)
        {
            if (_projImpacted)
            {
                return;
            }

            float t = _projDuration > 0f ? Mathf.Clamp01(_elapsed / _projDuration) : 1f;
            Vector3 head = Vector3.Lerp(_projStart, _projEnd, t);
            transform.position = head;

            _projEmitAccum += dt;
            while (_projEmitAccum >= 0.015f)
            {
                _projEmitAccum -= 0.015f;
                EmitProjectileHead(head);
            }

            if (t >= 1f)
            {
                _projImpacted = true;
                EmitRingBurst(new Vector2(_projEnd.x, _projEnd.y - BodyLiftY * 0.4f), 0.42f, 12, 8, 0.22f);
            }
        }

        private void EmitProjectileHead(Vector3 pos)
        {
            var ep = new ParticleSystem.EmitParams
            {
                position = pos + new Vector3(UnityEngine.Random.Range(-0.04f, 0.04f), UnityEngine.Random.Range(-0.04f, 0.04f), 0f),
                velocity = new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), UnityEngine.Random.Range(-0.25f, 0.25f), 0f),
                startSize = PixelSize * UnityEngine.Random.Range(2f, 3f),
                startLifetime = 0.14f,
                startColor = _mainColor
            };
            _mainParticles.Emit(ep, 1);

            ep.startSize = PixelSize * UnityEngine.Random.Range(1f, 2f);
            ep.startLifetime = 0.10f;
            ep.startColor = _subColor;
            _subParticles.Emit(ep, 1);
        }

        private void UpdateSectJoinGlow(float dt)
        {
            Vector3 pos = _followTarget != null ? _followTarget.position : transform.position;
            transform.position = new Vector3(pos.x, pos.y, 0f);

            _glowEmitAccum += dt;
            while (_glowEmitAccum >= 0.04f && _elapsed < _totalDuration - 0.3f)
            {
                _glowEmitAccum -= 0.04f;
                float rad = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float r = UnityEngine.Random.Range(0.25f, 0.65f);
                var ep = new ParticleSystem.EmitParams
                {
                    position = new Vector3(pos.x + Mathf.Cos(rad) * r, pos.y + Mathf.Sin(rad) * r * 0.45f, 0f),
                    velocity = new Vector3(0f, UnityEngine.Random.Range(0.7f, 1.3f), 0f),
                    startSize = PixelSize * UnityEngine.Random.Range(2f, 3f),
                    startLifetime = UnityEngine.Random.Range(0.35f, 0.55f),
                    startColor = _mainColor
                };
                _mainParticles.Emit(ep, 1);
            }
        }

        private void UpdateDecal()
        {
            if (_decalExpandDuration > 0f)
            {
                float expandT = Mathf.Clamp01(_elapsed / _decalExpandDuration);
                if (_decalExpandLengthOnly)
                {
                    // Hình chữ nhật mở dài nhanh dọc trục X.
                    _decalTransform.localScale = new Vector3(Mathf.Lerp(0.25f, 1f, expandT), 1f, 1f);
                }
                else
                {
                    float s = Mathf.Lerp(0.05f, _decalTargetScale, expandT);
                    _decalTransform.localScale = new Vector3(s, s, 1f);
                }
            }

            float fadeT = _decalFadeDuration > 0f ? Mathf.Clamp01(_elapsed / _decalFadeDuration) : 1f;
            Color c = _decalBaseColor;
            c.a = _decalBaseColor.a * (1f - fadeT);
            ApplyDecalColor(c);

            if (fadeT >= 1f && _decalTransform.gameObject.activeSelf)
            {
                _decalTransform.gameObject.SetActive(false);
                _hasDecal = false;
            }
        }

        private void FinishAndDespawn()
        {
            _playing = false;
            Action<SkillVfxInstance> cb = _onCompleted;
            _onCompleted = null;
            cb?.Invoke(this);

            if (GUPoolers.IsInitialized)
            {
                GUPool.DeSpawn(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void ResetState()
        {
            _mode = ActiveMode.None;
            _playing = false;
            _elapsed = 0f;
            _totalDuration = 0f;
            _hasDecal = false;
            _decalExpandLengthOnly = false;
            _projImpacted = false;
            _projEmitAccum = 0f;
            _followTarget = null;
            _glowEmitAccum = 0f;
            _onCompleted = null;

            if (_decalTransform != null)
            {
                _decalTransform.gameObject.SetActive(false);
                _decalTransform.localScale = Vector3.one;
                _decalTransform.localRotation = Quaternion.identity;
            }

            if (_mainParticles != null)
            {
                _mainParticles.Clear(true);
            }

            if (_subParticles != null)
            {
                _subParticles.Clear(true);
            }
        }

        private void EnsureSetup()
        {
            CacheChildren();

            if (_decalMesh == null)
            {
                _decalMesh = new Mesh { name = "SkillVfxDecal" };
                _decalMesh.MarkDynamic();
                _decalFilter.sharedMesh = _decalMesh;
            }

            if (_decalMpb == null)
            {
                _decalMpb = new MaterialPropertyBlock();
            }

            if (_decalRenderer.sharedMaterial == null)
            {
                _decalRenderer.sharedMaterial = SkillVfxMaterials.GetAlphaMaterial();
            }
        }

        private void CacheChildren()
        {
            if (_decalTransform == null && transform.childCount > 0)
            {
                _decalTransform = transform.GetChild(0);
                _decalFilter = _decalTransform.GetComponent<MeshFilter>();
                _decalRenderer = _decalTransform.GetComponent<MeshRenderer>();
            }

            if (_mainParticles == null && transform.childCount > 1)
            {
                _mainParticles = transform.GetChild(1).GetComponent<ParticleSystem>();
                _mainRenderer = _mainParticles.GetComponent<ParticleSystemRenderer>();
            }

            if (_subParticles == null && transform.childCount > 2)
            {
                _subParticles = transform.GetChild(2).GetComponent<ParticleSystem>();
                _subRenderer = _subParticles.GetComponent<ParticleSystemRenderer>();
            }
        }

        private void ResetParticleGravity(float gravity)
        {
            ParticleSystem.MainModule mainMod = _mainParticles.main;
            mainMod.gravityModifier = gravity;
            ParticleSystem.MainModule subMod = _subParticles.main;
            subMod.gravityModifier = gravity;
        }

        private void ApplyDecalColor(Color color)
        {
            _decalMpb.SetColor(ColorPropId, color);
            _decalMpb.SetColor(BaseColorPropId, color);
            _decalRenderer.SetPropertyBlock(_decalMpb);
        }

        private void BuildUnitCircleMesh()
        {
            _circleVerts[0] = Vector3.zero;
            for (int i = 0; i <= CircleSegments; i++)
            {
                float rad = (i / (float)CircleSegments) * Mathf.PI * 2f;
                _circleVerts[i + 1] = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            }

            for (int i = 0; i < CircleSegments; i++)
            {
                int tri = i * 3;
                _circleTris[tri] = 0;
                _circleTris[tri + 1] = i + 2;
                _circleTris[tri + 2] = i + 1;
            }

            _decalMesh.Clear();
            _decalMesh.vertices = _circleVerts;
            _decalMesh.triangles = _circleTris;
            _decalMesh.RecalculateBounds();
        }

        private void BuildUnitConeMesh(float coneDeg)
        {
            float halfRad = Mathf.Clamp(coneDeg, 10f, 360f) * 0.5f * Mathf.Deg2Rad;
            _coneVerts[0] = Vector3.zero;
            for (int i = 0; i <= ConeSegments; i++)
            {
                float t = i / (float)ConeSegments;
                float rad = Mathf.Lerp(-halfRad, halfRad, t);
                _coneVerts[i + 1] = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            }

            for (int i = 0; i < ConeSegments; i++)
            {
                int tri = i * 3;
                _coneTris[tri] = 0;
                _coneTris[tri + 1] = i + 2;
                _coneTris[tri + 2] = i + 1;
            }

            _decalMesh.Clear();
            _decalMesh.vertices = _coneVerts;
            _decalMesh.triangles = _coneTris;
            _decalMesh.RecalculateBounds();
        }

        private void BuildRectMesh(float length, float width)
        {
            float halfW = width * 0.5f;
            _rectVerts[0] = new Vector3(0f, -halfW, 0f);
            _rectVerts[1] = new Vector3(0f, halfW, 0f);
            _rectVerts[2] = new Vector3(length, halfW, 0f);
            _rectVerts[3] = new Vector3(length, -halfW, 0f);

            _decalMesh.Clear();
            _decalMesh.vertices = _rectVerts;
            _decalMesh.triangles = _rectTris;
            _decalMesh.RecalculateBounds();
        }

        private static void CreateParticleChild(Transform parent, string name, int maxParticles)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = maxParticles;
            main.startLifetime = 0.3f;
            main.startSpeed = 0f;
            main.startSize = PixelSize * 2f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            ParticleSystem.ColorOverLifetimeModule colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.6f), new GradientAlphaKey(0f, 1f) });
            colOverLife.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        private static Vector2 ResolveDirection(float dirX, float dirY, Vector2 from, Vector2 to)
        {
            var dir = new Vector2(dirX, dirY);
            if (dir.sqrMagnitude > 0.0001f)
            {
                return dir.normalized;
            }

            Vector2 delta = to - from;
            if (delta.sqrMagnitude > 0.0001f)
            {
                return delta.normalized;
            }

            return Vector2.right;
        }

        private static Color SanitizePlayerColor(Color color)
        {
            // Luật 43 §4.2: không dùng đỏ cảnh báo #FF3B3B cho chiêu người chơi.
            if (color.r > 0.95f && color.g > 0.18f && color.g < 0.28f && color.b > 0.18f && color.b < 0.28f)
            {
                return new Color(1f, 0.416f, 0.165f, color.a);
            }

            return color;
        }

        private static float ParseLeadingFloat(string raw, float fallback)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallback;
            }

            return float.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;
        }

        private static float ParseRadius(string raw, float fallback)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallback;
            }

            string trimmed = raw.Trim();
            if (trimmed[0] == 'r' || trimmed[0] == 'R')
            {
                trimmed = trimmed.Substring(1);
            }

            return ParseLeadingFloat(trimmed, fallback);
        }

        private static void ParseRectSize(string raw, out float length, out float width)
        {
            length = 3f;
            width = 1f;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }

            string trimmed = raw.Trim();
            int sep = trimmed.IndexOf('x');
            if (sep < 0)
            {
                sep = trimmed.IndexOf('X');
            }

            if (sep < 0)
            {
                sep = trimmed.IndexOf('×');
            }

            if (sep > 0)
            {
                length = Mathf.Max(0.2f, ParseLeadingFloat(trimmed.Substring(0, sep), length));
                width = Mathf.Max(0.2f, ParseLeadingFloat(trimmed.Substring(sep + 1), width));
            }
            else
            {
                length = Mathf.Max(0.2f, ParseLeadingFloat(trimmed, length));
            }
        }

        private static void ParseConeSize(string raw, out float radius, out float coneDeg)
        {
            radius = 3f;
            coneDeg = 90f;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }

            string trimmed = raw.Trim();
            int sep = trimmed.IndexOf('@');
            if (sep > 0)
            {
                radius = Mathf.Max(0.2f, ParseLeadingFloat(trimmed.Substring(0, sep), radius));
                coneDeg = Mathf.Clamp(ParseLeadingFloat(trimmed.Substring(sep + 1), coneDeg), 15f, 360f);
            }
            else
            {
                radius = Mathf.Max(0.2f, ParseLeadingFloat(trimmed, radius));
            }
        }
    }
}
