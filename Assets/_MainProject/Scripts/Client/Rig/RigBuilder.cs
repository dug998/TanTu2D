using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Dựng một nhân vật ghép xương hoàn chỉnh (xương + tờ bộ phận + xương lò xo + RigAnimator).
    /// Dùng chung cho thế giới (EntityAvatar) và màn trình diễn (RigShowcase). Định nghĩa khuôn / hoạt ảnh nạp một lần rồi giữ lại.
    /// </summary>
    public static class RigBuilder
    {
        public const string RigHuman = "khuon_nv";
        public const string AnimHuman = "anim_nv";
        public const string SheetGrayHuman = "XAM_nv";

        private const string Tag = "Rig";

        private static readonly string[] SpringBoneNames = { "toc_sau_1", "vat_truoc_1", "vat_sau_1" };
        private static readonly Dictionary<string, RigDef> _rigCache = new Dictionary<string, RigDef>();
        private static readonly Dictionary<string, RigAnimDef> _animCache = new Dictionary<string, RigAnimDef>();

        /// <summary>Tạo GameObject con chứa CharacterRig + RigAnimator; trả null nếu thiếu dữ liệu.</summary>
        public static RigAnimator CreateCharacter(Transform parent, string objectName, string rigFile, string animFile, string sheetCode)
        {
            RigDef rigDef = GetRigDef(rigFile);
            RigAnimDef animDef = GetAnimDef(animFile);
            PartSheet sheet = rigDef != null ? PartSheet.Get(sheetCode, rigDef) : null;
            if (rigDef == null || animDef == null || sheet == null)
            {
                GULogger.Error(Tag, $"Không dựng được nhân vật '{objectName}' ({rigFile}, {animFile}, {sheetCode})");
                return null;
            }

            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);

            CharacterRig rig = go.AddComponent<CharacterRig>();
            rig.Build(rigDef);
            rig.SetSheet(sheet);
            AttachSpringBones(rig);

            RigAnimator animator = go.AddComponent<RigAnimator>();
            animator.Init(rig, animDef);
            animator.Play(RigClipNames.Idle);
            return animator;
        }

        internal static RigDef GetRigDef(string file)
        {
            if (!_rigCache.TryGetValue(file, out RigDef def))
            {
                def = RigDef.Load(file);
                if (def != null)
                {
                    _rigCache[file] = def;
                }
            }

            return def;
        }

        private static RigAnimDef GetAnimDef(string file)
        {
            if (!_animCache.TryGetValue(file, out RigAnimDef def))
            {
                def = RigAnimDef.Load(file);
                if (def != null)
                {
                    _animCache[file] = def;
                }
            }

            return def;
        }

        private static void AttachSpringBones(CharacterRig rig)
        {
            for (int i = 0; i < SpringBoneNames.Length; i++)
            {
                Transform bone = rig.GetBone(SpringBoneNames[i]);
                if (bone != null)
                {
                    bone.gameObject.AddComponent<SpringBone>().Init(rig.transform);
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            _rigCache.Clear();
            _animCache.Clear();
        }
    }
}
