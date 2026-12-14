using System;
using Game.Client.Data;
using Game.Client.World;
using Game.Shared.Item;
using Game.Shared.Net.Messages;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Item
{
    /// <summary>
    /// Một vật phẩm rơi trên mặt đất (A7), tái sử dụng qua <see cref="GUPool"/>:
    /// bay vòng cung + nảy 1 lần khi rơi từ quái, ô vuông màu phẩm có viền tối, lấp lánh (Pháp+),
    /// cột sáng dọc (Linh+, vàng dày hơn nếu Hoàn Mỹ), mờ 50% khi khóa quyền nhặt của người khác.
    /// </summary>
    public sealed class GroundItemView : MonoBehaviour, IPoolable
    {
        private const float ArcDuration = 0.35f;
        private const float FirstArcSplit = 0.72f;
        private const float FirstArcHeight = 0.78f;
        private const float BounceHeight = 0.22f;
        private const float DespawnDuration = 0.2f;
        private const float LockedAlpha = 0.5f;
        private const float PillarPulseSpeed = 2.6f;
        private const float SparklePulseSpeed = 5.2f;
        private const float MillisecondsPerSecond = 1000f;
        private const int SortingScale = 100;

        private enum ViewMode
        {
            None,
            ArcBounce,
            Idle,
            FlyToPicker,
            FadeOut
        }

        private SpriteRenderer _iconRenderer;
        private SpriteRenderer _pillarRenderer;
        private SpriteRenderer _sparkleRenderer;
        private TextMesh _label;
        private MeshRenderer _labelRenderer;

        private ViewMode _mode;
        private long _groundId;
        private long _ownerId;
        private long _localPlayerId;
        private float _ownerUnlockAt;
        private byte _pham;
        private byte _quality;
        private Color _baseColor;
        private Color _pillarColor;
        private bool _hasSparkle;
        private bool _hasPillar;
        private bool _isHoanMy;

        private Vector2 _fromPos;
        private Vector2 _targetPos;
        private Vector3 _despawnStartPos;
        private Transform _pickerTarget;
        private Vector3 _lastPickerPos;
        private float _elapsed;
        private float _phaseOffset;
        private Action<GroundItemView> _onDespawnDone;

        public long GroundId => _groundId;
        public Vector2 TargetPos => _targetPos;
        public bool IsPickable => _mode == ViewMode.ArcBounce || _mode == ViewMode.Idle;

        /// <summary>Dựng bản mẫu ẩn một lần để làm khóa pool trong <see cref="GUPool"/>.</summary>
        public static GroundItemView CreateTemplate(Transform parent)
        {
            var root = new GameObject("DoRoiMau");
            root.transform.SetParent(parent, false);
            root.SetActive(false);

            var pillarGo = new GameObject("CotSang");
            pillarGo.transform.SetParent(root.transform, false);
            pillarGo.transform.localPosition = new Vector3(0f, -0.05f, 0f);
            SpriteRenderer pillarSr = pillarGo.AddComponent<SpriteRenderer>();
            pillarSr.sprite = PlaceholderSprites.LightPillar;
            pillarGo.SetActive(false);

            var iconGo = new GameObject("BieuTuong");
            iconGo.transform.SetParent(root.transform, false);
            iconGo.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            SpriteRenderer iconSr = iconGo.AddComponent<SpriteRenderer>();
            iconSr.sprite = PlaceholderSprites.LootBox;

            var sparkleGo = new GameObject("LapLanh");
            sparkleGo.transform.SetParent(iconGo.transform, false);
            sparkleGo.transform.localPosition = new Vector3(0.14f, 0.14f, 0f);
            SpriteRenderer sparkleSr = sparkleGo.AddComponent<SpriteRenderer>();
            sparkleSr.sprite = PlaceholderSprites.Sparkle;
            sparkleGo.SetActive(false);

            var labelGo = new GameObject("TenDo");
            labelGo.transform.SetParent(root.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, -0.16f, 0f);
            TextMesh label = labelGo.AddComponent<TextMesh>();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.characterSize = 0.032f;
            label.fontSize = 36;
            label.fontStyle = FontStyle.Bold;

            GroundItemView view = root.AddComponent<GroundItemView>();
            view.CacheChildren();
            return view;
        }

        /// <summary>Khởi tạo trạng thái và hình ảnh cho một vật phẩm rơi mới.</summary>
        public void Setup(GroundItem item, bool hasSource, Vector2 fromPos, long localPlayerId)
        {
            CacheChildren();

            _groundId = item.GroundId;
            _ownerId = item.OwnerId;
            _localPlayerId = localPlayerId;
            _ownerUnlockAt = item.OwnerRemainMs > 0
                ? Time.unscaledTime + item.OwnerRemainMs / MillisecondsPerSecond
                : 0f;

            _pham = item.Pham;
            _quality = item.Quality;
            _isHoanMy = _quality == ItemQuality.HoanMy;
            _hasSparkle = _pham >= 1 || _isHoanMy;
            _hasPillar = _pham >= 2 || _isHoanMy;

            _baseColor = ItemColors.GetPhamColor(_pham);
            _pillarColor = _isHoanMy ? ItemColors.HoanMyGold : _baseColor;

            _fromPos = fromPos;
            _targetPos = new Vector2(item.X, item.Y);
            _elapsed = 0f;
            _phaseOffset = (_groundId & 15L) * 0.45f;
            _pickerTarget = null;
            _onDespawnDone = null;

            transform.localScale = Vector3.one;

            string displayName = ClientData.GetItemDisplayName(item.ItemId);
            if (_label != null)
            {
                _label.text = item.Qty > 1 ? $"{displayName} ×{item.Qty}" : displayName;
            }

            if (_pillarRenderer != null)
            {
                _pillarRenderer.gameObject.SetActive(_hasPillar);
                _pillarRenderer.transform.localScale = _isHoanMy
                    ? new Vector3(1.65f, 1.15f, 1f)
                    : new Vector3(1f, 1f, 1f);
            }

            if (_sparkleRenderer != null)
            {
                _sparkleRenderer.gameObject.SetActive(_hasSparkle);
            }

            if (hasSource)
            {
                _mode = ViewMode.ArcBounce;
                transform.position = new Vector3(fromPos.x, fromPos.y, 0f);
            }
            else
            {
                _mode = ViewMode.Idle;
                transform.position = new Vector3(_targetPos.x, _targetPos.y, 0f);
            }

            UpdateSorting(_targetPos.y);
            ApplyVisualColors(1f);
        }

        /// <summary>Kiểm tra người chơi hiện tại có được phép nhặt món này chưa.</summary>
        public bool CanBePickedBy(long playerId)
        {
            return _ownerId == 0L || _ownerId == playerId || Time.unscaledTime >= _ownerUnlockAt;
        }

        /// <summary>Bắt đầu hiệu ứng bay vào người nhặt trong 0,2 giây rồi trả về pool.</summary>
        public void BeginFlyToPicker(Transform pickerTransform, Action<GroundItemView> onDone)
        {
            _mode = ViewMode.FlyToPicker;
            _elapsed = 0f;
            _despawnStartPos = transform.position;
            _pickerTarget = pickerTransform;
            _lastPickerPos = pickerTransform != null ? pickerTransform.position : _despawnStartPos;
            _onDespawnDone = onDone;

            if (_pillarRenderer != null)
            {
                _pillarRenderer.gameObject.SetActive(false);
            }
        }

        /// <summary>Bắt đầu hiệu ứng mờ dần trong 0,2 giây rồi trả về pool.</summary>
        public void BeginFadeOut(Action<GroundItemView> onDone)
        {
            _mode = ViewMode.FadeOut;
            _elapsed = 0f;
            _pickerTarget = null;
            _onDespawnDone = onDone;
        }

        public void OnSpawn()
        {
            CacheChildren();
            _mode = ViewMode.None;
            _elapsed = 0f;
            _pickerTarget = null;
            _onDespawnDone = null;
            transform.localScale = Vector3.one;
        }

        public void OnDespawn()
        {
            _mode = ViewMode.None;
            _pickerTarget = null;
            _onDespawnDone = null;
            if (_pillarRenderer != null)
            {
                _pillarRenderer.gameObject.SetActive(false);
            }

            if (_sparkleRenderer != null)
            {
                _sparkleRenderer.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            switch (_mode)
            {
                case ViewMode.ArcBounce:
                    UpdateArcBounce();
                    break;
                case ViewMode.Idle:
                    ApplyVisualColors(1f);
                    break;
                case ViewMode.FlyToPicker:
                    UpdateFlyToPicker();
                    break;
                case ViewMode.FadeOut:
                    UpdateFadeOut();
                    break;
            }
        }

        private void UpdateArcBounce()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / ArcDuration);
            Vector2 flat = Vector2.Lerp(_fromPos, _targetPos, t);

            float arcY;
            if (t <= FirstArcSplit)
            {
                float p = t / FirstArcSplit;
                arcY = 4f * p * (1f - p) * FirstArcHeight;
            }
            else
            {
                float p = (t - FirstArcSplit) / (1f - FirstArcSplit);
                arcY = 4f * p * (1f - p) * BounceHeight;
            }

            transform.position = new Vector3(flat.x, flat.y + arcY, 0f);
            UpdateSorting(flat.y);
            ApplyVisualColors(1f);

            if (t >= 1f)
            {
                _mode = ViewMode.Idle;
                transform.position = new Vector3(_targetPos.x, _targetPos.y, 0f);
                UpdateSorting(_targetPos.y);
            }
        }

        private void UpdateFlyToPicker()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / DespawnDuration);
            if (_pickerTarget != null)
            {
                _lastPickerPos = _pickerTarget.position;
            }

            Vector3 dst = new Vector3(_lastPickerPos.x, _lastPickerPos.y + 0.45f, 0f);
            float eased = t * t;
            transform.position = Vector3.Lerp(_despawnStartPos, dst, eased);
            float scale = Mathf.Lerp(1f, 0.35f, t);
            transform.localScale = new Vector3(scale, scale, 1f);
            ApplyVisualColors(1f - t * 0.5f);

            if (t >= 1f)
            {
                CompleteDespawn();
            }
        }

        private void UpdateFadeOut()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / DespawnDuration);
            ApplyVisualColors(1f - t);

            if (t >= 1f)
            {
                CompleteDespawn();
            }
        }

        private void CompleteDespawn()
        {
            _mode = ViewMode.None;
            Action<GroundItemView> cb = _onDespawnDone;
            _onDespawnDone = null;
            cb?.Invoke(this);
        }

        private void ApplyVisualColors(float fadeAlpha)
        {
            float lockScale = CanBePickedBy(_localPlayerId) ? 1f : LockedAlpha;
            float finalAlpha = Mathf.Clamp01(fadeAlpha * lockScale);

            if (_iconRenderer != null)
            {
                Color c = _baseColor;
                c.a = finalAlpha;
                _iconRenderer.color = c;
            }

            if (_label != null)
            {
                Color c = _isHoanMy ? ItemColors.HoanMyGold : _baseColor;
                c.a = finalAlpha;
                _label.color = c;
            }

            if (_hasSparkle && _sparkleRenderer != null && _sparkleRenderer.gameObject.activeSelf)
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * SparklePulseSpeed + _phaseOffset);
                Color s = _isHoanMy ? ItemColors.HoanMyGold : Color.Lerp(_baseColor, Color.white, 0.65f);
                s.a = finalAlpha * Mathf.Lerp(0.25f, 1f, wave);
                _sparkleRenderer.color = s;
                float sc = Mathf.Lerp(0.75f, 1.25f, wave);
                _sparkleRenderer.transform.localScale = new Vector3(sc, sc, 1f);
            }

            if (_hasPillar && _pillarRenderer != null && _pillarRenderer.gameObject.activeSelf)
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * PillarPulseSpeed + _phaseOffset);
                Color p = _pillarColor;
                p.a = finalAlpha * Mathf.Lerp(0.45f, 0.88f, wave);
                _pillarRenderer.color = p;
            }
        }

        private void UpdateSorting(float groundY)
        {
            int baseOrder = -Mathf.RoundToInt(groundY * SortingScale) - 5;
            if (_pillarRenderer != null)
            {
                _pillarRenderer.sortingOrder = baseOrder;
            }

            if (_iconRenderer != null)
            {
                _iconRenderer.sortingOrder = baseOrder + 1;
            }

            if (_sparkleRenderer != null)
            {
                _sparkleRenderer.sortingOrder = baseOrder + 2;
            }

            if (_labelRenderer != null)
            {
                _labelRenderer.sortingOrder = baseOrder + 3;
            }
        }

        private void CacheChildren()
        {
            if (_pillarRenderer == null && transform.childCount > 0)
            {
                _pillarRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
            }

            if (_iconRenderer == null && transform.childCount > 1)
            {
                Transform iconTf = transform.GetChild(1);
                _iconRenderer = iconTf.GetComponent<SpriteRenderer>();
                if (iconTf.childCount > 0)
                {
                    _sparkleRenderer = iconTf.GetChild(0).GetComponent<SpriteRenderer>();
                }
            }

            if (_label == null && transform.childCount > 2)
            {
                _label = transform.GetChild(2).GetComponent<TextMesh>();
                if (_label != null)
                {
                    _labelRenderer = _label.GetComponent<MeshRenderer>();
                }
            }
        }
    }
}
