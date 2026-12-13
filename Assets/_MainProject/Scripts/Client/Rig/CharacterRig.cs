using System;
using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Cây xương 2D dựng lúc chạy từ <see cref="RigDef"/>: mỗi xương là một Transform, mỗi bộ phận là SpriteRenderer
    /// gắn vào xương với điểm khớp làm pivot, cùng các ổ gắn trang bị/hiệu ứng (docs/A0_KY_THUAT.md §1, §3, §7).
    /// </summary>
    public sealed class CharacterRig : MonoBehaviour
    {
        public const float PixelsPerUnit = PartSheet.PixelsPerUnit;

        private const string Tag = "Rig";
        private const string FlashShaderName = "TanTu/SpriteFlash";
        private static readonly int FlashPropertyId = Shader.PropertyToID("_Flash");

        private static Material _sharedFlashMaterial;
        private static bool _flashShaderLookedUp;

        private struct BoneSlot
        {
            public Transform Transform;
            public Vector3 RestLocalPosition;
        }

        private struct PartSlot
        {
            public string Name;
            public int Z;
            public SpriteRenderer Renderer;
        }

        private readonly Dictionary<string, Transform> _bones = new Dictionary<string, Transform>();
        private readonly Dictionary<string, Vector3> _restPositions = new Dictionary<string, Vector3>();
        private readonly Dictionary<string, Transform> _sockets = new Dictionary<string, Transform>();

        private BoneSlot[] _boneSlots = Array.Empty<BoneSlot>();
        private PartSlot[] _partSlots = Array.Empty<PartSlot>();
        private PartSheet _currentSheet;
        private MaterialPropertyBlock _propertyBlock;
        private Color _tint = Color.white;
        private float _alpha = 1f;
        private float _flashAmount;
        private int _sortingBase;
        private bool _facingRight = true;

        public int SortingBase => _sortingBase;
        public int BoneCount => _boneSlots.Length;
        public bool FacingRight => _facingRight;

        /// <summary>Dựng toàn bộ cây xương, bộ phận sprite và ổ gắn từ định nghĩa khuôn.</summary>
        public void Build(RigDef rig)
        {
            ClearBuiltObjects();

            if (rig == null || rig.xuong == null || rig.xuong.Length == 0)
            {
                GULogger.Error(Tag, "Không thể dựng CharacterRig vì thiếu dữ liệu xương");
                return;
            }

            BuildBones(rig);
            BuildParts(rig);
            BuildSockets(rig);

            if (_currentSheet != null)
            {
                SetSheet(_currentSheet);
            }
        }

        /// <summary>Đổi toàn bộ sprite bộ phận sang tờ mới (Sprite Swap).</summary>
        public void SetSheet(PartSheet sheet)
        {
            _currentSheet = sheet;
            for (int i = 0; i < _partSlots.Length; i++)
            {
                PartSlot slot = _partSlots[i];
                if (slot.Renderer != null)
                {
                    slot.Renderer.sprite = sheet != null ? sheet.GetSprite(slot.Name) : null;
                }
            }
        }

        /// <summary>Đặt màu phủ lên tất cả bộ phận sprite của nhân vật.</summary>
        public void SetTint(Color color)
        {
            _tint = color;
            ApplyRendererColors();
        }

        /// <summary>Đặt độ mờ tổng cho mọi bộ phận (dùng khi quái chết mờ dần).</summary>
        public void SetAlpha(float alpha)
        {
            _alpha = Mathf.Clamp01(alpha);
            ApplyRendererColors();
        }

        /// <summary>Đặt mức chớp trắng (0–1) qua MaterialPropertyBlock, không tạo material mới.</summary>
        public void SetFlash(float amount)
        {
            float clamped = Mathf.Clamp01(amount);
            if (Mathf.Approximately(clamped, _flashAmount))
            {
                return;
            }

            _flashAmount = clamped;

            if (_sharedFlashMaterial != null)
            {
                if (_propertyBlock == null)
                {
                    _propertyBlock = new MaterialPropertyBlock();
                }

                _propertyBlock.SetFloat(FlashPropertyId, _flashAmount);
                for (int i = 0; i < _partSlots.Length; i++)
                {
                    SpriteRenderer sr = _partSlots[i].Renderer;
                    if (sr != null)
                    {
                        sr.SetPropertyBlock(_propertyBlock);
                    }
                }
            }
            else
            {
                // Dự phòng nếu chưa tìm thấy shader TanTu/SpriteFlash: trộn trực tiếp màu phủ sang trắng.
                ApplyRendererColors();
            }
        }

        /// <summary>Quay mặt sang phải (scale.x dương) hoặc trái (scale.x âm) ở gốc nhân vật.</summary>
        public void SetFacingRight(bool facingRight)
        {
            _facingRight = facingRight;
            Vector3 scale = transform.localScale;
            float absX = Mathf.Abs(scale.x);
            if (absX < 0.0001f)
            {
                absX = 1f;
            }

            scale.x = facingRight ? absX : -absX;
            transform.localScale = scale;
        }

        /// <summary>Đặt thứ tự vẽ nền; từng bộ phận có sortingOrder = sortingBase + z.</summary>
        public void SetSortingBase(int sortingBase)
        {
            _sortingBase = sortingBase;
            for (int i = 0; i < _partSlots.Length; i++)
            {
                PartSlot slot = _partSlots[i];
                if (slot.Renderer != null)
                {
                    slot.Renderer.sortingOrder = sortingBase + slot.Z;
                }
            }
        }

        /// <summary>Lấy Transform của một xương theo tên; trả null nếu không có.</summary>
        public Transform GetBone(string ten)
        {
            if (string.IsNullOrEmpty(ten))
            {
                return null;
            }

            return _bones.TryGetValue(ten, out Transform bone) ? bone : null;
        }

        /// <summary>Lấy Transform của một ổ gắn theo tên; trả null nếu không có.</summary>
        public Transform GetSocket(string ten)
        {
            if (string.IsNullOrEmpty(ten))
            {
                return null;
            }

            return _sockets.TryGetValue(ten, out Transform socket) ? socket : null;
        }

        /// <summary>Đưa toàn bộ xương về đúng vị trí và góc dựng ban đầu.</summary>
        public void ResetPose()
        {
            for (int i = 0; i < _boneSlots.Length; i++)
            {
                BoneSlot slot = _boneSlots[i];
                if (slot.Transform != null)
                {
                    slot.Transform.localPosition = slot.RestLocalPosition;
                    slot.Transform.localRotation = Quaternion.identity;
                }
            }
        }

        /// <summary>Lấy Transform của xương theo chỉ số (dùng cho RigAnimator không cấp phát).</summary>
        public Transform GetBoneTransform(int index)
        {
            return _boneSlots[index].Transform;
        }

        /// <summary>Lấy vị trí dựng gốc của xương theo chỉ số (dùng cho RigAnimator không cấp phát).</summary>
        public Vector3 GetBoneRestPosition(int index)
        {
            return _boneSlots[index].RestLocalPosition;
        }

        /// <summary>Tra vị trí dựng gốc của xương theo tên để hoạt ảnh cộng độ dời.</summary>
        public bool TryGetBoneRestPosition(string ten, out Vector3 restPosition)
        {
            if (string.IsNullOrEmpty(ten))
            {
                restPosition = Vector3.zero;
                return false;
            }

            return _restPositions.TryGetValue(ten, out restPosition);
        }

        private void BuildBones(RigDef rig)
        {
            RigBoneDef[] defs = rig.xuong;
            _boneSlots = new BoneSlot[defs.Length];

            float rootX = 0f;
            float rootY = 0f;
            bool hasRoot = false;

            // Lượt 1: tạo GameObject cho mọi xương để chịu được cả thứ tự cha/con bất kỳ.
            for (int i = 0; i < defs.Length; i++)
            {
                RigBoneDef def = defs[i];
                if (def == null || string.IsNullOrEmpty(def.ten))
                {
                    continue;
                }

                if (!hasRoot && string.IsNullOrEmpty(def.cha))
                {
                    rootX = def.x;
                    rootY = def.y;
                    hasRoot = true;
                }

                var boneGo = new GameObject(def.ten);
                Transform boneTf = boneGo.transform;
                _bones[def.ten] = boneTf;
                _boneSlots[i].Transform = boneTf;
            }

            // Lượt 2: gắn cha và tính localPosition tương đối theo §1: ((x - xCha)/64, (yCha - y)/64).
            for (int i = 0; i < defs.Length; i++)
            {
                RigBoneDef def = defs[i];
                Transform boneTf = _boneSlots[i].Transform;
                if (def == null || boneTf == null)
                {
                    continue;
                }

                Transform parentTf = transform;
                Vector3 localPos;

                if (string.IsNullOrEmpty(def.cha))
                {
                    localPos = hasRoot
                        ? new Vector3((def.x - rootX) / PixelsPerUnit, (rootY - def.y) / PixelsPerUnit, 0f)
                        : Vector3.zero;
                }
                else
                {
                    RigBoneDef parentDef = rig.FindBone(def.cha);
                    if (parentDef != null && _bones.TryGetValue(def.cha, out Transform foundParent))
                    {
                        parentTf = foundParent;
                        localPos = new Vector3((def.x - parentDef.x) / PixelsPerUnit, (parentDef.y - def.y) / PixelsPerUnit, 0f);
                    }
                    else
                    {
                        GULogger.Warning(Tag, $"Không tìm thấy xương cha '{def.cha}' của '{def.ten}', gắn vào gốc");
                        localPos = hasRoot
                            ? new Vector3((def.x - rootX) / PixelsPerUnit, (rootY - def.y) / PixelsPerUnit, 0f)
                            : Vector3.zero;
                    }
                }

                boneTf.SetParent(parentTf, false);
                boneTf.localPosition = localPos;
                boneTf.localRotation = Quaternion.identity;
                boneTf.localScale = Vector3.one;

                _boneSlots[i].RestLocalPosition = localPos;
                _restPositions[def.ten] = localPos;
            }
        }

        private void BuildParts(RigDef rig)
        {
            RigPartDef[] defs = rig.boPhan;
            if (defs == null || defs.Length == 0)
            {
                _partSlots = Array.Empty<PartSlot>();
                return;
            }

            _partSlots = new PartSlot[defs.Length];
            for (int i = 0; i < defs.Length; i++)
            {
                RigPartDef def = defs[i];
                if (def == null || string.IsNullOrEmpty(def.ten))
                {
                    continue;
                }

                Transform boneTf = GetBone(def.xuong);
                if (boneTf == null)
                {
                    GULogger.Warning(Tag, $"Không tìm thấy xương '{def.xuong}' cho bộ phận '{def.ten}', gắn vào gốc");
                    boneTf = transform;
                }

                var partGo = new GameObject($"bp_{def.ten}");
                Transform partTf = partGo.transform;
                partTf.SetParent(boneTf, false);
                partTf.localPosition = Vector3.zero;
                partTf.localRotation = Quaternion.identity;
                partTf.localScale = Vector3.one;

                SpriteRenderer sr = partGo.AddComponent<SpriteRenderer>();
                Material flashMaterial = GetSharedFlashMaterial();
                if (flashMaterial != null)
                {
                    sr.sharedMaterial = flashMaterial;
                }

                sr.color = ComputeEffectiveColor();
                sr.sortingOrder = _sortingBase + def.z;

                _partSlots[i] = new PartSlot
                {
                    Name = def.ten,
                    Z = def.z,
                    Renderer = sr
                };
            }
        }

        private void BuildSockets(RigDef rig)
        {
            RigSocketDef[] defs = rig.oGan;
            if (defs == null)
            {
                return;
            }

            for (int i = 0; i < defs.Length; i++)
            {
                RigSocketDef def = defs[i];
                if (def == null || string.IsNullOrEmpty(def.ten))
                {
                    continue;
                }

                Transform boneTf = GetBone(def.xuong);
                RigBoneDef boneDef = rig.FindBone(def.xuong);
                if (boneTf == null || boneDef == null)
                {
                    GULogger.Warning(Tag, $"Không tìm thấy xương '{def.xuong}' cho ổ gắn '{def.ten}'");
                    continue;
                }

                var socketGo = new GameObject(def.ten);
                Transform socketTf = socketGo.transform;
                socketTf.SetParent(boneTf, false);
                socketTf.localPosition = new Vector3((def.x - boneDef.x) / PixelsPerUnit, (boneDef.y - def.y) / PixelsPerUnit, 0f);
                socketTf.localRotation = Quaternion.identity;
                socketTf.localScale = Vector3.one;

                _sockets[def.ten] = socketTf;
            }
        }

        private void ClearBuiltObjects()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            _bones.Clear();
            _restPositions.Clear();
            _sockets.Clear();
            _boneSlots = Array.Empty<BoneSlot>();
            _partSlots = Array.Empty<PartSlot>();
        }

        private void ApplyRendererColors()
        {
            Color color = ComputeEffectiveColor();
            for (int i = 0; i < _partSlots.Length; i++)
            {
                if (_partSlots[i].Renderer != null)
                {
                    _partSlots[i].Renderer.color = color;
                }
            }
        }

        private Color ComputeEffectiveColor()
        {
            Color color = _tint;
            if (_sharedFlashMaterial == null && _flashAmount > 0f)
            {
                color = Color.Lerp(color, Color.white, _flashAmount);
            }

            color.a = _tint.a * _alpha;
            return color;
        }

        private static Material GetSharedFlashMaterial()
        {
            if (_sharedFlashMaterial != null)
            {
                return _sharedFlashMaterial;
            }

            if (_flashShaderLookedUp)
            {
                return null;
            }

            _flashShaderLookedUp = true;
            Shader shader = Shader.Find(FlashShaderName);
            if (shader == null)
            {
                GULogger.Warning(Tag, $"Không tìm thấy shader '{FlashShaderName}', dùng màu phủ tạm khi chớp trắng");
                return null;
            }

            _sharedFlashMaterial = new Material(shader) { name = "TanTu_SpriteFlash_Shared" };
            return _sharedFlashMaterial;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticCache()
        {
            _sharedFlashMaterial = null;
            _flashShaderLookedUp = false;
        }
    }
}
