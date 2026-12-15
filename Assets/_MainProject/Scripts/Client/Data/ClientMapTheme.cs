using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Client.Data
{
    public sealed class ClientMapTheme
    {
        public Color[] Palette;
        public string OverlayText;
        public Color OverlayColor;
        public float OverlayAlpha;
        public string Ambient;

        internal static ClientMapTheme Parse(string id, string colors, string overlay, string ambient)
        {
            var palette = new List<Color>();
            foreach (string token in colors.Split(' '))
            {
                if (ColorUtility.TryParseHtmlString(token, out Color color))
                    palette.Add(color);
            }

            // Ba phái dùng chung một dòng, phần trăm riêng chỉ ghi cho Hỏa và Thủy.
            string tint = "#9AB8CC";
            if (id == "MAP_003") { overlay = "Kim lá vàng"; ambient = "Gió lá vàng"; }
            if (id == "MAP_005") { overlay = "Hỏa đỏ 15%"; ambient = "Tro bay"; tint = "#C8372D"; }
            if (id == "MAP_006") { overlay = "Thủy lam 15%"; ambient = "Tuyết rơi"; tint = "#3FA9F5"; }
            if (overlay.Contains("vàng")) tint = "#FFE08A";
            if (overlay.Contains("trắng")) tint = "#D8DEE6";
            if (overlay.Contains("tím")) tint = "#6B4C9A";
            if (overlay.Contains("Tối")) tint = "#1B1B24";
            if (overlay.Contains("lạnh")) tint = "#5A6B7A";
            ColorUtility.TryParseHtmlString(tint, out Color overlayColor);
            int.TryParse(Regex.Match(overlay, "[0-9]+(?=%)").Value, out int percent);
            return new ClientMapTheme
            {
                Palette = palette.ToArray(), OverlayText = overlay, OverlayColor = overlayColor,
                OverlayAlpha = Mathf.Clamp01(percent / 100f), Ambient = ambient
            };
        }
    }
}
