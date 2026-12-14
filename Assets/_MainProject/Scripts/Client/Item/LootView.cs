using System.Collections.Generic;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using GameUp.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Client.Item
{
    /// <summary>
    /// Quản lý các vật phẩm rơi trên mặt đất qua <see cref="GUPool"/>:
    /// xử lý LOOT_SPAWN / LOOT_DESPAWN, tự nhặt trong 1,2 ô (giãn cách 0,5 giây mỗi món) và phím F nhặt gần nhất trong 2 ô.
    /// </summary>
    public sealed class LootView : MonoBehaviour
    {
        private const int PrewarmCount = 16;
        private const float AutoPickRangeTiles = 1.2f;
        private const float ManualPickRangeTiles = 2.0f;
        private const float AutoPickCooldownSeconds = 0.5f;

        private readonly Dictionary<long, GroundItemView> _byId = new Dictionary<long, GroundItemView>(32);
        private readonly List<GroundItemView> _active = new List<GroundItemView>(32);
        private readonly Dictionary<long, float> _pickCooldowns = new Dictionary<long, float>(32);

        private GroundItemView _template;
        private bool _quitting;

        /// <summary>Khởi tạo bản mẫu và làm ấm bể <see cref="GUPool"/> một lần.</summary>
        public void Init()
        {
            if (_template != null)
            {
                return;
            }

            _template = GroundItemView.CreateTemplate(transform);
            GUPool.Prewarm(_template, PrewarmCount);
        }

        /// <summary>Tạo vật phẩm rơi từ gói LOOT_SPAWN.</summary>
        public void HandleSpawn(LootSpawn msg, long localPlayerId)
        {
            if (msg == null || msg.Items == null || msg.Items.Length == 0)
            {
                return;
            }

            if (_template == null)
            {
                Init();
            }

            bool hasSource = msg.SourceId != 0L;
            var fromPos = new Vector2(msg.FromX, msg.FromY);

            for (int i = 0; i < msg.Items.Length; i++)
            {
                GroundItem item = msg.Items[i];
                if (item.GroundId == 0L)
                {
                    continue;
                }

                if (_byId.TryGetValue(item.GroundId, out GroundItemView existing))
                {
                    RemoveFromTracking(existing);
                    ReleaseView(existing);
                }

                GroundItemView view = GUPool.Spawn(_template, Vector3.zero, Quaternion.identity, transform);
                if (view == null)
                {
                    continue;
                }

                view.Setup(item, hasSource, fromPos, localPlayerId);
                _byId[item.GroundId] = view;
                _active.Add(view);
            }
        }

        /// <summary>Gỡ vật phẩm rơi từ gói LOOT_DESPAWN (bay vào mình hoặc mờ dần rồi trả pool).</summary>
        public void HandleDespawn(LootDespawn msg, EntityAvatar self)
        {
            if (msg == null || msg.GroundIds == null || msg.GroundIds.Length == 0)
            {
                return;
            }

            bool pickedBySelf = self != null && msg.PickerId == self.Id;
            for (int i = 0; i < msg.GroundIds.Length; i++)
            {
                long groundId = msg.GroundIds[i];
                _pickCooldowns.Remove(groundId);

                if (!_byId.TryGetValue(groundId, out GroundItemView view))
                {
                    continue;
                }

                RemoveFromTracking(view);
                if (pickedBySelf)
                {
                    view.BeginFlyToPicker(self.transform, ReleaseView);
                }
                else
                {
                    view.BeginFadeOut(ReleaseView);
                }
            }
        }

        /// <summary>Kiểm tra tự nhặt trong 1,2 ô và phím F nhặt món gần nhất trong 2 ô.</summary>
        public void Tick(EntityAvatar self, bool blocked)
        {
            if (self == null || self.IsDead || blocked || _active.Count == 0)
            {
                return;
            }

            Vector2 selfPos = self.Position;
            long selfId = self.Id;
            float now = Time.unscaledTime;
            float autoRangeSqr = AutoPickRangeTiles * AutoPickRangeTiles;

            for (int i = 0; i < _active.Count; i++)
            {
                GroundItemView view = _active[i];
                if (view == null || !view.IsPickable || !view.CanBePickedBy(selfId))
                {
                    continue;
                }

                if ((view.TargetPos - selfPos).sqrMagnitude > autoRangeSqr)
                {
                    continue;
                }

                if (_pickCooldowns.TryGetValue(view.GroundId, out float nextAllowed) && now < nextAllowed)
                {
                    continue;
                }

                _pickCooldowns[view.GroundId] = now + AutoPickCooldownSeconds;
                NetClient.Instance.Request(Op.LootPick, new LootPickReq { GroundId = view.GroundId }, null);
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                TryManualPickNearest(selfPos, selfId, now);
            }
        }

        /// <summary>Trả toàn bộ đồ rơi về pool khi đổi bản đồ hoặc rời thế giới.</summary>
        public void ClearAll()
        {
            _byId.Clear();
            _active.Clear();
            _pickCooldowns.Clear();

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
            if (!_quitting)
            {
                ClearAll();
            }
        }

        private void TryManualPickNearest(Vector2 selfPos, long selfId, float now)
        {
            float maxSqr = ManualPickRangeTiles * ManualPickRangeTiles;
            GroundItemView bestUnlocked = null;
            float bestUnlockedSqr = maxSqr;
            GroundItemView bestAny = null;
            float bestAnySqr = maxSqr;

            for (int i = 0; i < _active.Count; i++)
            {
                GroundItemView view = _active[i];
                if (view == null || !view.IsPickable)
                {
                    continue;
                }

                float sqr = (view.TargetPos - selfPos).sqrMagnitude;
                if (sqr > maxSqr)
                {
                    continue;
                }

                if (view.CanBePickedBy(selfId) && sqr <= bestUnlockedSqr)
                {
                    bestUnlockedSqr = sqr;
                    bestUnlocked = view;
                }

                if (sqr <= bestAnySqr)
                {
                    bestAnySqr = sqr;
                    bestAny = view;
                }
            }

            GroundItemView chosen = bestUnlocked != null ? bestUnlocked : bestAny;
            if (chosen == null)
            {
                return;
            }

            _pickCooldowns[chosen.GroundId] = now + AutoPickCooldownSeconds;
            NetClient.Instance.Request(Op.LootPick, new LootPickReq { GroundId = chosen.GroundId }, null);
        }

        private void RemoveFromTracking(GroundItemView view)
        {
            _byId.Remove(view.GroundId);
            _active.Remove(view);
        }

        private static void ReleaseView(GroundItemView view)
        {
            if (view == null)
            {
                return;
            }

            if (GUPoolers.IsInitialized)
            {
                GUPool.DeSpawn(view);
            }
            else
            {
                view.gameObject.SetActive(false);
            }
        }
    }
}
