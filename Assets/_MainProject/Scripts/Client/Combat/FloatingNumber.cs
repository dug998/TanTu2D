using System;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Combat
{
    /// <summary>
    /// Một số sát thương / né / hồi máu bay lên rồi mờ dần (A4), tái sử dụng qua <see cref="GUPool"/>.
    /// Dùng TextMesh (font mặc định) như nhãn tên thực thể, sortingOrder trên cùng.
    /// </summary>
    public sealed class FloatingNumber : MonoBehaviour, IPoolable
    {
        private const float Duration = 0.7f;
        private const float RiseTiles = 0.6f;
        private const float FadeStartNormalized = 0.55f;
        private const float CritScale = 1.5f;
        private const float CritBouncePeakScale = 1.85f;
        private const float CritBounceDuration = 0.14f;
        private const float MainCharacterSize = 0.068f;
        private const float CritLabelCharacterSize = 0.030f;
        private const int DefaultFontSize = 48;
        private const float CritLabelOffsetY = 0.25f;
        private const string CritTitleText = "BẠO KÍCH";

        private TextMesh _mainText;
        private TextMesh _critText;
        private Vector3 _startPos;
        private Color _baseColor;
        private float _elapsed;
        private float _duration = Duration;
        private float _baseScale = 1f;
        private bool _isCrit;
        private bool _playing;
        private Action<FloatingNumber> _onCompleted;

        /// <summary>Dựng bản mẫu ẩn một lần để truyền vào <see cref="GUPool"/>.</summary>
        public static FloatingNumber CreateTemplate(Transform parent)
        {
            var go = new GameObject("SoBayMau");
            go.transform.SetParent(parent, false);
            go.SetActive(false);

            TextMesh main = go.AddComponent<TextMesh>();
            ConfigureTextMesh(main, MainCharacterSize);

            var critGo = new GameObject("BaoKich");
            critGo.transform.SetParent(go.transform, false);
            critGo.transform.localPosition = new Vector3(0f, CritLabelOffsetY, 0f);
            TextMesh crit = critGo.AddComponent<TextMesh>();
            ConfigureTextMesh(crit, CritLabelCharacterSize);
            crit.text = CritTitleText;
            critGo.SetActive(false);

            FloatingNumber number = go.AddComponent<FloatingNumber>();
            number.CacheComponents();
            return number;
        }

        /// <summary>Bắt đầu hiệu ứng bay lên và mờ dần tại vị trí cho trước.</summary>
        public void Play(
            Vector3 startPos,
            string text,
            Color color,
            bool isCrit,
            Action<FloatingNumber> onCompleted,
            float scaleMultiplier = 1f,
            float durationOverride = 0f)
        {
            CacheComponents();

            _startPos = startPos;
            _baseColor = color;
            _isCrit = isCrit;
            _baseScale = scaleMultiplier > 0f ? scaleMultiplier : 1f;
            _duration = durationOverride > 0f ? durationOverride : Duration;
            _elapsed = 0f;
            _playing = true;
            _onCompleted = onCompleted;

            transform.position = startPos;
            transform.localScale = Vector3.one * (isCrit ? CritBouncePeakScale : _baseScale);

            _mainText.text = text;
            _mainText.color = color;

            if (_critText != null)
            {
                _critText.gameObject.SetActive(isCrit);
                if (isCrit)
                {
                    _critText.text = CritTitleText;
                    _critText.color = color;
                }
            }
        }

        public void OnSpawn()
        {
            CacheComponents();
            _elapsed = 0f;
            _duration = Duration;
            _baseScale = 1f;
            _playing = false;
            _isCrit = false;
            _onCompleted = null;
            transform.localScale = Vector3.one;
            if (_critText != null)
            {
                _critText.gameObject.SetActive(false);
            }
        }

        public void OnDespawn()
        {
            _playing = false;
            _onCompleted = null;
            if (_critText != null)
            {
                _critText.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_playing)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(_elapsed / _duration);

            // Ease-out nhẹ để số bật lên nhanh rồi chậm dần trước khi tan.
            float eased = 1f - (1f - progress) * (1f - progress);
            transform.position = new Vector3(_startPos.x, _startPos.y + RiseTiles * eased, _startPos.z);

            if (_isCrit)
            {
                float bounceT = Mathf.Clamp01(_elapsed / CritBounceDuration);
                float scale = Mathf.Lerp(CritBouncePeakScale, CritScale, bounceT);
                transform.localScale = Vector3.one * scale;
            }

            float alpha = progress <= FadeStartNormalized
                ? 1f
                : 1f - (progress - FadeStartNormalized) / (1f - FadeStartNormalized);
            ApplyAlpha(alpha);

            if (_elapsed >= _duration)
            {
                _playing = false;
                Action<FloatingNumber> callback = _onCompleted;
                _onCompleted = null;
                callback?.Invoke(this);
                if (GUPoolers.IsInitialized)
                {
                    GUPool.DeSpawn(this);
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }

        private void CacheComponents()
        {
            if (_mainText == null)
            {
                _mainText = GetComponent<TextMesh>();
            }

            if (_critText == null && transform.childCount > 0)
            {
                _critText = transform.GetChild(0).GetComponent<TextMesh>();
            }
        }

        private void ApplyAlpha(float alpha)
        {
            Color c = _baseColor;
            c.a = _baseColor.a * Mathf.Clamp01(alpha);
            if (_mainText != null)
            {
                _mainText.color = c;
            }

            if (_isCrit && _critText != null)
            {
                _critText.color = c;
            }
        }

        private static void ConfigureTextMesh(TextMesh mesh, float characterSize)
        {
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = characterSize;
            mesh.fontSize = DefaultFontSize;
            mesh.fontStyle = FontStyle.Bold;
            MeshRenderer renderer = mesh.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = short.MaxValue;
            }
        }
    }
}
