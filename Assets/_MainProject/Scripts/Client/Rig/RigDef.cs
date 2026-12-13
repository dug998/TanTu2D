using System;
using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>Định nghĩa bộ xương, ổ gắn và bộ phận đọc từ Resources/Rig (docs/A0_KY_THUAT.md §3).</summary>
    [Serializable]
    public sealed class RigDef
    {
        private const string Tag = "Rig";

        public string ma;
        public int khungW;
        public int khungH;
        public int oW;
        public int oH;
        public int cot;
        public int hang;
        public RigBoneDef[] xuong;
        public RigSocketDef[] oGan;
        public RigPartDef[] boPhan;

        [NonSerialized]
        private Dictionary<string, RigBoneDef> _boneMap;

        /// <summary>Đọc định nghĩa bộ xương từ Resources/Rig/&lt;tenFile&gt;.</summary>
        public static RigDef Load(string tenFile)
        {
            if (string.IsNullOrEmpty(tenFile))
            {
                GULogger.Error(Tag, "Tên file bộ xương bị rỗng");
                return null;
            }

            string path = $"Rig/{tenFile}";
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                GULogger.Error(Tag, $"Không tìm thấy Resources/{path}");
                return null;
            }

            try
            {
                RigDef rig = JsonUtility.FromJson<RigDef>(asset.text);
                if (rig == null || rig.xuong == null)
                {
                    GULogger.Error(Tag, $"Dữ liệu bộ xương không hợp lệ trong Resources/{path}");
                    return null;
                }

                return rig;
            }
            catch (Exception ex)
            {
                GULogger.Error(Tag, $"Lỗi đọc JSON Resources/{path}: {ex.Message}");
                return null;
            }
        }

        /// <summary>Tra xương theo tên (dựng bảng tra một lần).</summary>
        public RigBoneDef FindBone(string ten)
        {
            if (string.IsNullOrEmpty(ten))
            {
                return null;
            }

            if (_boneMap == null)
            {
                BuildBoneIndex();
            }

            return _boneMap.TryGetValue(ten, out RigBoneDef bone) ? bone : null;
        }

        private void BuildBoneIndex()
        {
            int count = xuong != null ? xuong.Length : 0;
            _boneMap = new Dictionary<string, RigBoneDef>(count);
            if (xuong == null)
            {
                return;
            }

            for (int i = 0; i < xuong.Length; i++)
            {
                RigBoneDef bone = xuong[i];
                if (bone != null && !string.IsNullOrEmpty(bone.ten))
                {
                    _boneMap[bone.ten] = bone;
                }
            }
        }
    }
}
