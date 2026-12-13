using System;
using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Quản lý hiệu ứng ngoại hình gắn trên các ổ của <see cref="CharacterRig"/> (tối đa 3 hiệu ứng theo ưu tiên).
    /// Bảng thông số lớp 1 lấy từ docs/gdd/data/hieu_ung_ngoai_hinh.csv.
    /// Hiệu ứng hạt tạo bằng code là tạm, thay bằng VFX_HAT_* ở M2.
    /// </summary>
    public sealed class AppearanceEffects : MonoBehaviour
    {
        public const string HuVk8 = "HU_VK_8";
        public const string HuDuBo = "HU_DU_BO";
        public const string HuDotPha = "HU_DOT_PHA";

        private const string Tag = "Rig";
        private const int MaxActiveEffects = 3;
        private const float PixelSize = 1f / CharacterRig.PixelsPerUnit;

        private struct EffectSpec
        {
            public string Id;
            public string SocketName;
            public int Priority;
        }

        // Bảng nội bộ cho 3 hiệu ứng lớp 1 – nguồn: docs/gdd/data/hieu_ung_ngoai_hinh.csv (cột o_gan, uu_tien).
        private static readonly EffectSpec[] Layer1Specs =
        {
            new EffectSpec { Id = HuVk8, SocketName = SocketNames.Weapon, Priority = 5 },
            new EffectSpec { Id = HuDuBo, SocketName = SocketNames.Feet, Priority = 7 },
            new EffectSpec { Id = HuDotPha, SocketName = SocketNames.Body, Priority = 8 }
        };

        private static Texture2D _pixelTexture;
        private static Material _pixelMaterial;

        private readonly Dictionary<string, ParticleSystem> _active = new Dictionary<string, ParticleSystem>();
        private readonly List<EffectSpec> _selectedBuffer = new List<EffectSpec>(MaxActiveEffects);
        private readonly List<string> _removeBuffer = new List<string>(MaxActiveEffects);

        private CharacterRig _rig;

        /// <summary>Gắn bộ xương nguồn để tra ổ gắn hiệu ứng.</summary>
        public void Init(CharacterRig rig)
        {
            _rig = rig;
        }

        /// <summary>Cập nhật danh sách mã hiệu ứng đang bật; sắp theo ưu tiên tăng và giữ tối đa 3 hiệu ứng.</summary>
        public void SetEffects(IReadOnlyList<string> huIds)
        {
            if (_rig == null)
            {
                GULogger.Warning(Tag, "Chưa gọi Init(CharacterRig) trước khi SetEffects");
                return;
            }

            _selectedBuffer.Clear();
            if (huIds != null)
            {
                for (int i = 0; i < huIds.Count; i++)
                {
                    string id = huIds[i];
                    if (TryFindSpec(id, out EffectSpec spec) && !ContainsSpec(_selectedBuffer, spec.Id))
                    {
                        _selectedBuffer.Add(spec);
                    }
                }
            }

            SortSpecsByPriority(_selectedBuffer);

            int keepCount = Mathf.Min(_selectedBuffer.Count, MaxActiveEffects);

            _removeBuffer.Clear();
            foreach (KeyValuePair<string, ParticleSystem> pair in _active)
            {
                if (!ContainsSpecInRange(_selectedBuffer, keepCount, pair.Key))
                {
                    _removeBuffer.Add(pair.Key);
                }
            }

            for (int i = 0; i < _removeBuffer.Count; i++)
            {
                string id = _removeBuffer[i];
                if (_active.TryGetValue(id, out ParticleSystem oldPs))
                {
                    _active.Remove(id);
                    if (oldPs != null)
                    {
                        Destroy(oldPs.gameObject);
                    }
                }
            }

            for (int i = 0; i < keepCount; i++)
            {
                EffectSpec spec = _selectedBuffer[i];
                if (_active.ContainsKey(spec.Id))
                {
                    continue;
                }

                ParticleSystem created = SpawnTempEffect(spec);
                if (created != null)
                {
                    _active[spec.Id] = created;
                }
            }
        }

        private ParticleSystem SpawnTempEffect(EffectSpec spec)
        {
            Transform socket = _rig.GetSocket(spec.SocketName);
            if (socket == null)
            {
                GULogger.Warning(Tag, $"Không tìm thấy ổ '{spec.SocketName}' cho hiệu ứng '{spec.Id}'");
                return null;
            }

            // Tạm, thay bằng VFX_HAT_* ở M2.
            var go = new GameObject($"vfx_{spec.Id}");
            go.transform.SetParent(socket, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            int sortingOrder = _rig.SortingBase + 18;
            switch (spec.Id)
            {
                case HuVk8:
                    ConfigureWeaponGlow(ps);
                    sortingOrder = _rig.SortingBase + 20;
                    break;
                case HuDuBo:
                    ConfigureFeetRing(ps);
                    sortingOrder = _rig.SortingBase + 7;
                    break;
                case HuDotPha:
                    ConfigureBreakthroughQi(ps);
                    sortingOrder = _rig.SortingBase + 18;
                    break;
            }

            ParticleSystemRenderer psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            psRenderer.sharedMaterial = GetPixelMaterial();
            psRenderer.sortingOrder = sortingOrder;

            ps.Play();
            return ps;
        }

        // Tạm, thay bằng VFX_HAT_* ở M2: hạt vuông 1–2 px sáng vàng nhạt bám ổ vũ khí.
        private static void ConfigureWeaponGlow(ParticleSystem ps)
        {
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
            main.startSize = new ParticleSystem.MinMaxCurve(PixelSize, PixelSize * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.96f, 0.68f, 1f),
                new Color(1f, 0.84f, 0.36f, 1f));
            main.maxParticles = 24;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 12f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = PixelSize * 4f;
            shape.radiusThickness = 1f;
        }

        // Tạm, thay bằng VFX_HAT_* ở M2: vòng hạt vuông 1–2 px xoay quanh chân.
        private static void ConfigureFeetRing(ParticleSystem ps)
        {
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.85f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
            main.startSize = new ParticleSystem.MinMaxCurve(PixelSize, PixelSize * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.58f, 0.94f, 1f, 1f),
                new Color(0.88f, 0.98f, 0.65f, 1f));
            main.maxParticles = 32;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 20f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = PixelSize * 15f;
            shape.radiusThickness = 0.08f;
            shape.scale = new Vector3(1f, 0.42f, 1f);

            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        }

        // Tạm, thay bằng VFX_HAT_* ở M2: khí trắng bốc lên quanh thân sau đột phá.
        private static void ConfigureBreakthroughQi(ParticleSystem ps)
        {
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.08f);
            main.startSize = new ParticleSystem.MinMaxCurve(PixelSize, PixelSize * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.95f, 0.98f, 1f, 0.95f),
                new Color(0.82f, 0.92f, 1f, 0.75f));
            main.maxParticles = 32;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 16f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(PixelSize * 18f, PixelSize * 10f, 0f);

            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.04f, 0.04f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        }

        private static bool TryFindSpec(string id, out EffectSpec found)
        {
            if (!string.IsNullOrEmpty(id))
            {
                for (int i = 0; i < Layer1Specs.Length; i++)
                {
                    if (string.Equals(Layer1Specs[i].Id, id, StringComparison.Ordinal))
                    {
                        found = Layer1Specs[i];
                        return true;
                    }
                }
            }

            found = default;
            return false;
        }

        private static bool ContainsSpec(List<EffectSpec> list, string id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].Id, id, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsSpecInRange(List<EffectSpec> list, int count, string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (string.Equals(list[i].Id, id, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static void SortSpecsByPriority(List<EffectSpec> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                EffectSpec current = list[i];
                int j = i - 1;
                while (j >= 0 && list[j].Priority > current.Priority)
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = current;
            }
        }

        private static Material GetPixelMaterial()
        {
            if (_pixelMaterial != null && _pixelTexture != null)
            {
                return _pixelMaterial;
            }

            _pixelTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var white = new Color32(255, 255, 255, 255);
            _pixelTexture.SetPixels32(new[] { white, white, white, white });
            _pixelTexture.Apply();

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            }

            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            }

            _pixelMaterial = new Material(shader)
            {
                mainTexture = _pixelTexture
            };

            return _pixelMaterial;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSharedAssets()
        {
            _pixelMaterial = null;
            _pixelTexture = null;
        }
    }
}
