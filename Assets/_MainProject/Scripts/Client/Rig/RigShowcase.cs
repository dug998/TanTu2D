using System;
using GameUp.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Client.Rig
{
    /// <summary>
    /// Màn trình diễn bộ xương A0: dựng 3 nhân vật xám XAM_nv cạnh nhau với 3 màu phủ, kiếm tạm,
    /// xương lò xo, 3 hiệu ứng ngoại hình trên nhân vật giữa, chạy vòng hoạt ảnh và phím 1–8 thử 8 clip.
    /// </summary>
    public sealed class RigShowcase : MonoBehaviour
    {
        private const string Tag = "Rig";
        private const string RigFile = "nv";
        private const string AnimFile = "anim_nv";
        private const string GraySheetCode = "XAM_nv";
        private const int CharacterCount = 3;
        private const float Spacing = 1.5f;
        private const float RunDuration = 3f;
        private const float RunSpeed = 2.4f;
        private const float IdleDuration = 2f;

        private enum DemoStage
        {
            Run,
            Attack1,
            Attack2,
            Cast,
            Idle
        }

        private static readonly Color[] CharacterTints =
        {
            new Color(0.80f, 0.91f, 1.00f, 1f),
            new Color(1.00f, 0.95f, 0.82f, 1f),
            new Color(1.00f, 0.82f, 0.87f, 1f)
        };

        private static readonly string[] SpringBoneNames =
        {
            "toc_sau_1",
            "vat_truoc_1",
            "vat_sau_1"
        };

        private static readonly string[] CenterEffectIds =
        {
            AppearanceEffects.HuVk8,
            AppearanceEffects.HuDuBo,
            AppearanceEffects.HuDotPha
        };

        private CharacterRig[] _rigs = Array.Empty<CharacterRig>();
        private RigAnimator[] _animators = Array.Empty<RigAnimator>();
        private float[] _baseX = Array.Empty<float>();
        private Sprite _tempSwordSprite;

        private bool _built;
        private bool _manualMode;
        private DemoStage _stage = DemoStage.Run;
        private float _stageTimer;

        /// <summary>Tạo mới một RigShowcase dưới parent và dựng sẵn 3 nhân vật trình diễn.</summary>
        public static RigShowcase Create(Transform parent)
        {
            var go = new GameObject("RigShowcase");
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            RigShowcase showcase = go.AddComponent<RigShowcase>();
            showcase.Build();
            return showcase;
        }

        private void Start()
        {
            if (!_built)
            {
                Build();
            }
        }

        private void Update()
        {
            if (_animators.Length == 0)
            {
                return;
            }

            if (HandleKeyboardInput())
            {
                return;
            }

            if (_manualMode)
            {
                return;
            }

            UpdateDemoCycle(Time.deltaTime);
        }

        private void Build()
        {
            _built = true;

            RigDef rigDef = RigDef.Load(RigFile);
            RigAnimDef animDef = RigAnimDef.Load(AnimFile);
            if (rigDef == null || animDef == null)
            {
                GULogger.Error(Tag, "Không thể khởi chạy RigShowcase do thiếu file khuôn hoặc hoạt ảnh");
                return;
            }

            PartSheet sheet = PartSheet.Get(GraySheetCode, rigDef);
            if (sheet == null)
            {
                GULogger.Error(Tag, $"Không thể nạp tờ bộ phận xám '{GraySheetCode}'");
                return;
            }

            _tempSwordSprite = CreateSwordSprite();
            _rigs = new CharacterRig[CharacterCount];
            _animators = new RigAnimator[CharacterCount];
            _baseX = new float[CharacterCount];

            for (int i = 0; i < CharacterCount; i++)
            {
                float x = (i - 1) * Spacing;
                _baseX[i] = x;

                var charGo = new GameObject($"NhanVat_{i + 1}");
                charGo.transform.SetParent(transform, false);
                charGo.transform.localPosition = new Vector3(x, 0f, 0f);

                CharacterRig rig = charGo.AddComponent<CharacterRig>();
                rig.Build(rigDef);
                rig.SetSheet(sheet);
                rig.SetTint(CharacterTints[i]);
                rig.SetSortingBase(i * 30);

                AttachSpringBones(rig);
                AttachTempSword(rig);

                RigAnimator animator = charGo.AddComponent<RigAnimator>();
                animator.Init(rig, animDef);

                if (i == 1)
                {
                    AppearanceEffects effects = charGo.AddComponent<AppearanceEffects>();
                    effects.Init(rig);
                    effects.SetEffects(CenterEffectIds);
                }

                _rigs[i] = rig;
                _animators[i] = animator;
            }

            StartStage(DemoStage.Run);
        }

        private bool HandleKeyboardInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            int clipIndex = ReadClipKeyIndex(keyboard);
            if (clipIndex >= 0 && clipIndex < RigClipNames.All.Length)
            {
                _manualMode = true;
                SetAllPositionsOffset(0f, true);
                PlayAll(RigClipNames.All[clipIndex], true);
                return true;
            }

            if (_manualMode && (keyboard.digit0Key.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            {
                _manualMode = false;
                StartStage(DemoStage.Run);
                return true;
            }

            return false;
        }

        private void UpdateDemoCycle(float dt)
        {
            _stageTimer += dt;

            switch (_stage)
            {
                case DemoStage.Run:
                    UpdateRunMotion(_stageTimer);
                    if (_stageTimer >= RunDuration)
                    {
                        SetAllPositionsOffset(0f, true);
                        StartStage(DemoStage.Attack1);
                    }

                    break;
                case DemoStage.Attack1:
                    if (IsFinishedToIdle())
                    {
                        StartStage(DemoStage.Attack2);
                    }

                    break;
                case DemoStage.Attack2:
                    if (IsFinishedToIdle())
                    {
                        StartStage(DemoStage.Cast);
                    }

                    break;
                case DemoStage.Cast:
                    if (IsFinishedToIdle())
                    {
                        StartStage(DemoStage.Idle);
                    }

                    break;
                case DemoStage.Idle:
                    if (_stageTimer >= IdleDuration)
                    {
                        StartStage(DemoStage.Run);
                    }

                    break;
            }
        }

        private void StartStage(DemoStage stage)
        {
            _stage = stage;
            _stageTimer = 0f;

            switch (stage)
            {
                case DemoStage.Run:
                    SetAllPositionsOffset(0f, true);
                    PlayAll(RigClipNames.Run, true);
                    break;
                case DemoStage.Attack1:
                case DemoStage.Attack2:
                    PlayAll(RigClipNames.Attack, true);
                    break;
                case DemoStage.Cast:
                    PlayAll(RigClipNames.Cast, true);
                    break;
                case DemoStage.Idle:
                    PlayAll(RigClipNames.Idle, true);
                    break;
            }
        }

        private void UpdateRunMotion(float elapsed)
        {
            // Quãng đường 3 giây: 0,75s chạy phải → 1,5s chạy trái → 0,75s chạy phải về tâm (vận tốc đều để lò xo thấy rõ).
            float quarter = RunDuration * 0.25f;
            float threeQuarters = RunDuration * 0.75f;
            float maxOffset = RunSpeed * quarter;

            float offset;
            bool facingRight;

            if (elapsed < quarter)
            {
                offset = RunSpeed * elapsed;
                facingRight = true;
            }
            else if (elapsed < threeQuarters)
            {
                offset = maxOffset - RunSpeed * (elapsed - quarter);
                facingRight = false;
            }
            else
            {
                offset = -maxOffset + RunSpeed * (elapsed - threeQuarters);
                facingRight = true;
            }

            SetAllPositionsOffset(offset, facingRight);
        }

        private void SetAllPositionsOffset(float offsetX, bool facingRight)
        {
            for (int i = 0; i < _rigs.Length; i++)
            {
                CharacterRig rig = _rigs[i];
                if (rig == null)
                {
                    continue;
                }

                Vector3 pos = rig.transform.localPosition;
                pos.x = _baseX[i] + offsetX;
                rig.transform.localPosition = pos;
                rig.SetFacingRight(facingRight);
            }
        }

        private void PlayAll(string clip, bool restart)
        {
            for (int i = 0; i < _animators.Length; i++)
            {
                if (_animators[i] != null)
                {
                    _animators[i].Play(clip, restart);
                }
            }
        }

        private bool IsFinishedToIdle()
        {
            RigAnimator first = _animators[0];
            return first == null || string.Equals(first.Current, RigClipNames.Idle, StringComparison.Ordinal);
        }

        private void AttachSpringBones(CharacterRig rig)
        {
            for (int i = 0; i < SpringBoneNames.Length; i++)
            {
                Transform bone = rig.GetBone(SpringBoneNames[i]);
                if (bone == null)
                {
                    continue;
                }

                SpringBone spring = bone.gameObject.AddComponent<SpringBone>();
                spring.Init(rig.transform);
            }
        }

        private void AttachTempSword(CharacterRig rig)
        {
            Transform socket = rig.GetSocket(SocketNames.Weapon);
            if (socket == null || _tempSwordSprite == null)
            {
                return;
            }

            // Vũ khí tạm 3×18 px gắn ổ vũ khí để kiểm tra góc vung tay.
            var swordGo = new GameObject("KiemTam");
            swordGo.transform.SetParent(socket, false);
            swordGo.transform.localPosition = Vector3.zero;
            swordGo.transform.localRotation = Quaternion.identity;
            swordGo.transform.localScale = Vector3.one;

            SpriteRenderer sr = swordGo.AddComponent<SpriteRenderer>();
            sr.sprite = _tempSwordSprite;
            sr.sortingOrder = rig.SortingBase + 16;
        }

        private static int ReadClipKeyIndex(Keyboard keyboard)
        {
            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame) return 0;
            if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame) return 1;
            if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame) return 2;
            if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame) return 3;
            if (keyboard.digit5Key.wasPressedThisFrame || keyboard.numpad5Key.wasPressedThisFrame) return 4;
            if (keyboard.digit6Key.wasPressedThisFrame || keyboard.numpad6Key.wasPressedThisFrame) return 5;
            if (keyboard.digit7Key.wasPressedThisFrame || keyboard.numpad7Key.wasPressedThisFrame) return 6;
            if (keyboard.digit8Key.wasPressedThisFrame || keyboard.numpad8Key.wasPressedThisFrame) return 7;
            return -1;
        }

        private static Sprite CreateSwordSprite()
        {
            const int width = 3;
            const int height = 18;

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var clear = new Color32(0, 0, 0, 0);
            var pommel = new Color32(184, 144, 42, 255);
            var grip = new Color32(94, 64, 42, 255);
            var guard = new Color32(214, 174, 68, 255);
            var edge = new Color32(170, 184, 198, 255);
            var core = new Color32(238, 245, 252, 255);

            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = clear;
            }

            // Chuôi kiếm (y = 0..3), chắn tay (y = 4), lưỡi kiếm (y = 5..16), mũi nhọn (y = 17).
            pixels[0 * width + 1] = pommel;
            for (int y = 1; y <= 3; y++)
            {
                pixels[y * width + 1] = grip;
            }

            pixels[4 * width + 0] = guard;
            pixels[4 * width + 1] = guard;
            pixels[4 * width + 2] = guard;

            for (int y = 5; y <= 16; y++)
            {
                pixels[y * width + 0] = edge;
                pixels[y * width + 1] = core;
                pixels[y * width + 2] = edge;
            }

            pixels[17 * width + 1] = core;

            texture.SetPixels32(pixels);
            texture.Apply();

            var pivot = new Vector2(0.5f, 3f / height);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), pivot, CharacterRig.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = "KiemTam_3x18";
            return sprite;
        }
    }
}
