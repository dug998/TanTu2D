using UnityEngine;

namespace Game.Client.Skill
{
    /// <summary>
    /// Vật liệu và ảnh vuông pixel 2×2 dùng chung cho ParticleSystem và decal mặt đất của VFX chiêu thức / buff.
    /// Tạo lười một lần và tự xóa bộ đệm khi tải lại miền Play Mode (không cấp phát vật liệu cho từng lần tung chiêu).
    /// </summary>
    public static class SkillVfxMaterials
    {
        private static Texture2D _pixelTexture;
        private static Material _alphaMaterial;
        private static Material _additiveMaterial;

        /// <summary>Vật liệu hòa trộn alpha chuẩn (dùng cho decal và hạt thường).</summary>
        public static Material GetAlphaMaterial()
        {
            if (_alphaMaterial != null && _pixelTexture != null)
            {
                return _alphaMaterial;
            }

            Texture2D tex = GetPixelTexture();
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            }

            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            }

            _alphaMaterial = new Material(shader)
            {
                name = "TanTu_SkillVfx_Alpha",
                mainTexture = tex
            };

            return _alphaMaterial;
        }

        /// <summary>Vật liệu cộng sáng (additive) cho hệ Hỏa và lửa; rơi về alpha nếu thiếu shader additive.</summary>
        public static Material GetAdditiveMaterial()
        {
            if (_additiveMaterial != null && _pixelTexture != null)
            {
                return _additiveMaterial;
            }

            Texture2D tex = GetPixelTexture();
            Shader shader = Shader.Find("Legacy Shaders/Particles/Additive");
            if (shader == null)
            {
                shader = Shader.Find("Mobile/Particles/Additive");
            }

            if (shader == null)
            {
                _additiveMaterial = GetAlphaMaterial();
                return _additiveMaterial;
            }

            _additiveMaterial = new Material(shader)
            {
                name = "TanTu_SkillVfx_Additive",
                mainTexture = tex
            };

            return _additiveMaterial;
        }

        private static Texture2D GetPixelTexture()
        {
            if (_pixelTexture != null)
            {
                return _pixelTexture;
            }

            _pixelTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var white = new Color32(255, 255, 255, 255);
            _pixelTexture.SetPixels32(new[] { white, white, white, white });
            _pixelTexture.Apply();
            return _pixelTexture;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSharedAssets()
        {
            _pixelTexture = null;
            _alphaMaterial = null;
            _additiveMaterial = null;
        }
    }
}
