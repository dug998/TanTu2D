using System;
using System.Collections.Generic;
using GameUp.Core;
using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>Bộ hoạt ảnh của một bộ xương đọc từ Resources/Rig (docs/A0_KY_THUAT.md §6).</summary>
    [Serializable]
    public sealed class RigAnimDef
    {
        private const string Tag = "Rig";

        public int fps;
        public RigClipDef[] clip;

        [NonSerialized]
        private Dictionary<string, RigClipDef> _clipMap;

        /// <summary>Đọc bộ hoạt ảnh từ Resources/Rig/&lt;tenFile&gt;.</summary>
        public static RigAnimDef Load(string tenFile)
        {
            if (string.IsNullOrEmpty(tenFile))
            {
                GULogger.Error(Tag, "Tên file hoạt ảnh bị rỗng");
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
                RigAnimDef anim = JsonUtility.FromJson<RigAnimDef>(asset.text);
                if (anim == null || anim.clip == null)
                {
                    GULogger.Error(Tag, $"Dữ liệu hoạt ảnh không hợp lệ trong Resources/{path}");
                    return null;
                }

                return anim;
            }
            catch (Exception ex)
            {
                GULogger.Error(Tag, $"Lỗi đọc JSON Resources/{path}: {ex.Message}");
                return null;
            }
        }

        /// <summary>Tra clip theo tên (dựng bảng tra một lần).</summary>
        public RigClipDef FindClip(string ten)
        {
            if (string.IsNullOrEmpty(ten))
            {
                return null;
            }

            if (_clipMap == null)
            {
                BuildClipIndex();
            }

            return _clipMap.TryGetValue(ten, out RigClipDef found) ? found : null;
        }

        private void BuildClipIndex()
        {
            int count = clip != null ? clip.Length : 0;
            _clipMap = new Dictionary<string, RigClipDef>(count);
            if (clip == null)
            {
                return;
            }

            for (int i = 0; i < clip.Length; i++)
            {
                RigClipDef item = clip[i];
                if (item != null && !string.IsNullOrEmpty(item.ten))
                {
                    _clipMap[item.ten] = item;
                }
            }
        }
    }
}
