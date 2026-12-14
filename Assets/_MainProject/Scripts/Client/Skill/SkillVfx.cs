using System;
using System.Collections.Generic;
using Game.Client.Data;
using Game.Shared.Net.Messages;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Skill
{
    /// <summary>
    /// Quản lý và phát VFX chiêu thức / hiệu ứng bằng ParticleSystem + decal mặt đất qua <see cref="GUPool"/>.
    /// Không Instantiate/Destroy mỗi lần tung chiêu; giới hạn số thể hiện đồng thời để giữ 60 FPS.
    /// </summary>
    public sealed class SkillVfx : MonoBehaviour
    {
        private const int PrewarmCount = 12;
        private const int MaxActiveInstances = 32;
        private const string FireElement = "HOA";

        private static SkillVfx _current;

        private readonly List<SkillVfxInstance> _active = new List<SkillVfxInstance>(MaxActiveInstances);
        private SkillVfxInstance _template;
        private bool _quitting;

        /// <summary>Thể hiện đang hoạt động trong thế giới (dùng cho hiệu ứng vỡ băng từ EntityAvatar).</summary>
        public static SkillVfx Current => _current;

        /// <summary>Khởi tạo bản mẫu và làm ấm bể <see cref="GUPool"/> một lần.</summary>
        public void Init()
        {
            _current = this;
            if (_template != null)
            {
                return;
            }

            _template = SkillVfxInstance.CreateTemplate(transform);
            GUPool.Prewarm(_template, PrewarmCount);
        }

        /// <summary>Phát VFX từ gói CAST_START (thật từ server hoặc giả từ bàn tuyển đệ tử).</summary>
        public VfxSpecRow Play(CastStart msg, bool isSelf, int casterSortingOrder)
        {
            if (msg == null || string.IsNullOrEmpty(msg.SkillId))
            {
                return null;
            }

            string vfxId = ClientData.SkillVfx(msg.SkillId);
            VfxSpecRow spec = ClientData.VfxRow(vfxId);
            if (spec == null)
            {
                return null;
            }

            SkillVfxInstance instance = AcquireInstance();
            if (instance == null)
            {
                return spec;
            }

            string sectId = ClientData.SkillSect(msg.SkillId);
            bool useAdditive = string.Equals(ClientData.SectElement(sectId), FireElement, StringComparison.Ordinal);

            instance.PlaySkill(msg, spec, isSelf, useAdditive, casterSortingOrder, HandleInstanceCompleted);
            return spec;
        }

        /// <summary>Phát hạt băng vỡ vụn tại vị trí thực thể khi gỡ BUFF_DONGBANG.</summary>
        public void PlayIceShatter(Vector2 worldPos, int sortingOrder)
        {
            SkillVfxInstance instance = AcquireInstance();
            if (instance == null)
            {
                return;
            }

            instance.PlayIceShatter(worldPos, sortingOrder, HandleInstanceCompleted);
        }

        /// <summary>Phát vòng sáng màu hệ quanh chân khi bái nhập tông phái thành công.</summary>
        public void PlaySectJoinGlow(Transform target, Color elementColor, int sortingOrder)
        {
            SkillVfxInstance instance = AcquireInstance();
            if (instance == null)
            {
                return;
            }

            instance.PlaySectJoinGlow(target, elementColor, sortingOrder, HandleInstanceCompleted);
        }

        /// <summary>Phát chùm 16–24 hạt sáng trắng-vàng tan lên trời khi quái chết (A7).</summary>
        public void PlayMobDeathBurst(Vector2 worldPos, int sortingOrder)
        {
            SkillVfxInstance instance = AcquireInstance();
            if (instance == null)
            {
                return;
            }

            instance.PlayMobDeathBurst(worldPos, sortingOrder, HandleInstanceCompleted);
        }

        /// <summary>Trả toàn bộ VFX đang chạy về pool khi đổi map hoặc rời thế giới.</summary>
        public void ClearAll()
        {
            _active.Clear();
            if (_template != null && GUPoolers.IsInitialized)
            {
                GUPool.DeSpawnAll(_template);
            }
        }

        private void OnApplicationQuit()
        {
            _quitting = true;
        }

        private void OnDestroy()
        {
            if (_current == this)
            {
                _current = null;
            }

            if (!_quitting)
            {
                ClearAll();
            }
        }

        private SkillVfxInstance AcquireInstance()
        {
            if (_template == null)
            {
                Init();
            }

            if (_active.Count >= MaxActiveInstances)
            {
                RecycleOldest();
            }

            SkillVfxInstance instance = GUPool.Spawn(_template, Vector3.zero, Quaternion.identity, transform);
            if (instance != null)
            {
                _active.Add(instance);
            }

            return instance;
        }

        private void HandleInstanceCompleted(SkillVfxInstance instance)
        {
            _active.Remove(instance);
        }

        private void RecycleOldest()
        {
            SkillVfxInstance oldest = _active[0];
            _active.RemoveAt(0);
            if (oldest != null && GUPoolers.IsInitialized)
            {
                GUPool.DeSpawn(oldest);
            }
        }
    }
}
