using System;
using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Chạy hoạt ảnh keyframe bước 12 fps trên <see cref="CharacterRig"/> (docs/A0_KY_THUAT.md §6, §7).
    /// Tiền xử lý kênh thành mảng Transform một lần khi <see cref="Play"/> để không tra chuỗi hay cấp phát trong Update.
    /// </summary>
    public sealed class RigAnimator : MonoBehaviour
    {
        private const string Tag = "Rig";
        private const float DefaultFps = 12f;

        private enum ChannelKind
        {
            Rotate,
            OffsetX,
            OffsetY
        }

        private struct BoundChannel
        {
            public Transform Target;
            public Vector3 RestPosition;
            public ChannelKind Kind;
            public RigKeyDef[] Keys;
        }

        private struct AnimatedBone
        {
            public Transform Target;
            public Vector3 RestPosition;
        }

        private sealed class BoundClip
        {
            public RigClipDef Def;
            public BoundChannel[] Channels;
            public AnimatedBone[] AnimatedBones;
            public RigEventDef[] Events;
        }

        private readonly Dictionary<string, BoundClip> _boundClips = new Dictionary<string, BoundClip>();

        private CharacterRig _rig;
        private RigAnimDef _anim;
        private BoundClip _activeClip;
        private float _frameDuration = 1f / DefaultFps;
        private float _accumulator;
        private int _frame;
        private int _playVersion;
        private bool _finished;
        private bool _paused;
        private float _pauseRemaining;

        /// <summary>Tên clip đang phát; null nếu chưa phát clip nào.</summary>
        public string Current { get; private set; }

        /// <summary>Đang tạm dừng (ví dụ khựng hình khi trúng đòn).</summary>
        public bool IsPaused => _paused || _pauseRemaining > 0f;

        /// <summary>Bắn đúng một lần khi hoạt ảnh đi qua khung có sự kiện.</summary>
        public event Action<string> EventFired;

        /// <summary>Gắn bộ xương và dữ liệu hoạt ảnh cho bộ phát.</summary>
        public void Init(CharacterRig rig, RigAnimDef anim)
        {
            _rig = rig;
            _anim = anim;
            _boundClips.Clear();
            _activeClip = null;
            Current = null;
            _frame = 0;
            _accumulator = 0f;
            _finished = false;
            _paused = false;
            _pauseRemaining = 0f;
            _frameDuration = anim != null && anim.fps > 0 ? 1f / anim.fps : 1f / DefaultFps;
        }

        /// <summary>Tạm dừng bộ phát hoạt ảnh (không ảnh hưởng Time.timeScale).</summary>
        public void Pause()
        {
            _paused = true;
        }

        /// <summary>Tạm dừng bộ phát hoạt ảnh trong khoảng thời gian ngắn (khựng hình A2).</summary>
        public void PauseFor(float seconds)
        {
            if (seconds <= 0f)
            {
                return;
            }

            if (seconds > _pauseRemaining)
            {
                _pauseRemaining = seconds;
            }
        }

        /// <summary>Tiếp tục phát hoạt ảnh sau khi tạm dừng.</summary>
        public void Resume()
        {
            _paused = false;
            _pauseRemaining = 0f;
        }

        /// <summary>Phát một clip theo tên; nếu đang chạy cùng clip và restart=false thì giữ nguyên.</summary>
        public void Play(string clip, bool restart = false)
        {
            if (_rig == null || _anim == null || string.IsNullOrEmpty(clip))
            {
                return;
            }

            if (!restart && _activeClip != null && string.Equals(Current, clip, StringComparison.Ordinal))
            {
                return;
            }

            BoundClip bound = GetOrBindClip(clip);
            if (bound == null)
            {
                GULogger.Warning(Tag, $"Không tìm thấy clip '{clip}'");
                return;
            }

            ResetNonSpringBones();

            _playVersion++;
            _activeClip = bound;
            Current = bound.Def.ten;
            _frame = 0;
            _accumulator = 0f;
            _finished = false;

            ApplyFrame(0);
            FireEvents(0);
        }

        private void Update()
        {
            if (_activeClip == null || _finished)
            {
                return;
            }

            if (_paused)
            {
                return;
            }

            if (_pauseRemaining > 0f)
            {
                _pauseRemaining -= Time.deltaTime;
                if (_pauseRemaining > 0f)
                {
                    return;
                }

                _pauseRemaining = 0f;
            }

            _accumulator += Time.deltaTime;
            if (_accumulator < _frameDuration)
            {
                return;
            }

            int steps = (int)(_accumulator / _frameDuration);
            _accumulator -= steps * _frameDuration;

            int version = _playVersion;
            bool appliedLatest = false;

            for (int step = 0; step < steps; step++)
            {
                RigClipDef def = _activeClip.Def;
                int totalFrames = def.soKhung;

                if (totalFrames <= 0)
                {
                    if (!def.lap)
                    {
                        FinishOneShotClip(def);
                        return;
                    }

                    break;
                }

                _frame++;
                appliedLatest = false;

                if (def.lap)
                {
                    if (_frame >= totalFrames)
                    {
                        _frame = 0;
                    }
                }
                else if (_frame > totalFrames)
                {
                    FinishOneShotClip(def);
                    return;
                }

                if (HasEventsAt(_activeClip.Events, _frame))
                {
                    ApplyFrame(_frame);
                    appliedLatest = true;
                    FireEvents(_frame);
                    if (_playVersion != version)
                    {
                        return;
                    }
                }

                if (!def.lap && _frame >= totalFrames && string.Equals(def.ten, RigClipNames.Die, StringComparison.Ordinal))
                {
                    if (!appliedLatest)
                    {
                        ApplyFrame(_frame);
                        appliedLatest = true;
                    }

                    _finished = true;
                    break;
                }
            }

            if (!appliedLatest && _activeClip != null)
            {
                ApplyFrame(_frame);
            }
        }

        private void FinishOneShotClip(RigClipDef def)
        {
            if (!string.Equals(def.ten, RigClipNames.Die, StringComparison.Ordinal)
                && _anim.FindClip(RigClipNames.Idle) != null)
            {
                Play(RigClipNames.Idle, true);
                return;
            }

            _frame = Mathf.Max(0, def.soKhung);
            _finished = true;
        }

        private BoundClip GetOrBindClip(string clipName)
        {
            if (_boundClips.TryGetValue(clipName, out BoundClip cached))
            {
                return cached;
            }

            RigClipDef def = _anim.FindClip(clipName);
            if (def == null)
            {
                return null;
            }

            var channels = new List<BoundChannel>();
            var animatedBones = new List<AnimatedBone>();
            var seenTargets = new HashSet<Transform>();

            if (def.kenh != null)
            {
                for (int i = 0; i < def.kenh.Length; i++)
                {
                    RigChannelDef channel = def.kenh[i];
                    if (channel == null || channel.khoa == null || channel.khoa.Length == 0)
                    {
                        continue;
                    }

                    if (!TryParseChannelKind(channel.loai, out ChannelKind kind))
                    {
                        GULogger.Warning(Tag, $"Loại kênh không hợp lệ '{channel.loai}' trong clip '{def.ten}'");
                        continue;
                    }

                    Transform target = _rig.GetBone(channel.xuong);
                    if (target == null || !_rig.TryGetBoneRestPosition(channel.xuong, out Vector3 restPos))
                    {
                        GULogger.Warning(Tag, $"Không tìm thấy xương '{channel.xuong}' trong clip '{def.ten}'");
                        continue;
                    }

                    channels.Add(new BoundChannel
                    {
                        Target = target,
                        RestPosition = restPos,
                        Kind = kind,
                        Keys = channel.khoa
                    });

                    if (seenTargets.Add(target))
                    {
                        animatedBones.Add(new AnimatedBone
                        {
                            Target = target,
                            RestPosition = restPos
                        });
                    }
                }
            }

            var bound = new BoundClip
            {
                Def = def,
                Channels = channels.ToArray(),
                AnimatedBones = animatedBones.ToArray(),
                Events = def.suKien ?? Array.Empty<RigEventDef>()
            };

            _boundClips[clipName] = bound;
            return bound;
        }

        private void ResetNonSpringBones()
        {
            int count = _rig.BoneCount;
            for (int i = 0; i < count; i++)
            {
                Transform bone = _rig.GetBoneTransform(i);
                if (bone == null || bone.TryGetComponent<SpringBone>(out _))
                {
                    continue;
                }

                bone.localPosition = _rig.GetBoneRestPosition(i);
                bone.localRotation = Quaternion.identity;
            }
        }

        private void ApplyFrame(int frame)
        {
            AnimatedBone[] bones = _activeClip.AnimatedBones;
            for (int i = 0; i < bones.Length; i++)
            {
                Transform target = bones[i].Target;
                target.localPosition = bones[i].RestPosition;
                target.localRotation = Quaternion.identity;
            }

            BoundChannel[] channels = _activeClip.Channels;
            for (int i = 0; i < channels.Length; i++)
            {
                BoundChannel ch = channels[i];
                float value = EvaluateKeys(ch.Keys, frame);
                switch (ch.Kind)
                {
                    case ChannelKind.Rotate:
                        ch.Target.localEulerAngles = new Vector3(0f, 0f, value);
                        break;
                    case ChannelKind.OffsetX:
                    {
                        Vector3 pos = ch.Target.localPosition;
                        pos.x = ch.RestPosition.x + Mathf.Round(value) / CharacterRig.PixelsPerUnit;
                        ch.Target.localPosition = pos;
                        break;
                    }
                    case ChannelKind.OffsetY:
                    {
                        Vector3 pos = ch.Target.localPosition;
                        pos.y = ch.RestPosition.y + Mathf.Round(value) / CharacterRig.PixelsPerUnit;
                        ch.Target.localPosition = pos;
                        break;
                    }
                }
            }
        }

        private void FireEvents(int frame)
        {
            RigEventDef[] events = _activeClip.Events;
            if (events == null || events.Length == 0 || EventFired == null)
            {
                return;
            }

            int version = _playVersion;
            for (int i = 0; i < events.Length; i++)
            {
                RigEventDef ev = events[i];
                if (ev != null && ev.k == frame && !string.IsNullOrEmpty(ev.ten))
                {
                    EventFired?.Invoke(ev.ten);
                    if (_playVersion != version)
                    {
                        return;
                    }
                }
            }
        }

        private static bool HasEventsAt(RigEventDef[] events, int frame)
        {
            if (events == null || events.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < events.Length; i++)
            {
                RigEventDef ev = events[i];
                if (ev != null && ev.k == frame && !string.IsNullOrEmpty(ev.ten))
                {
                    return true;
                }
            }

            return false;
        }

        private static float EvaluateKeys(RigKeyDef[] keys, int frame)
        {
            int last = keys.Length - 1;
            if (last == 0 || frame <= keys[0].k)
            {
                return keys[0].v;
            }

            if (frame >= keys[last].k)
            {
                return keys[last].v;
            }

            for (int i = 0; i < last; i++)
            {
                RigKeyDef a = keys[i];
                RigKeyDef b = keys[i + 1];
                if (frame <= b.k)
                {
                    if (b.k == a.k)
                    {
                        return b.v;
                    }

                    float t = (float)(frame - a.k) / (b.k - a.k);
                    return Mathf.Lerp(a.v, b.v, t);
                }
            }

            return keys[last].v;
        }

        private static bool TryParseChannelKind(string loai, out ChannelKind kind)
        {
            switch (loai)
            {
                case "xoay":
                    kind = ChannelKind.Rotate;
                    return true;
                case "x":
                    kind = ChannelKind.OffsetX;
                    return true;
                case "y":
                    kind = ChannelKind.OffsetY;
                    return true;
                default:
                    kind = ChannelKind.Rotate;
                    return false;
            }
        }
    }
}
