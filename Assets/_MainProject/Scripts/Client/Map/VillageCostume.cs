using Game.Client.Rig;
using UnityEngine;

namespace Game.Client.Map
{
    internal sealed partial class MapPixels
    {
        // Tờ tạm cùng điểm khớp với khuôn A0. Không đổi hoạt ảnh hay hình va chạm.
        internal Color32[] Costume(RigDef rig, string role, int gear, bool composite)
        {
            for (int z = 0; z < rig.boPhan.Length; z++)
            {
                foreach (RigPartDef part in rig.boPhan)
                {
                    if (part.z != z) continue;
                    int x = part.oX + (int)part.khopX;
                    int y = _h - part.oY - (int)part.khopY;
                    if (composite)
                    {
                        foreach (var bone in rig.xuong)
                        {
                            if (bone.ten != part.xuong) continue;
                            x = (int)bone.x;
                            y = _h - (int)bone.y;
                            break;
                        }
                    }
                    if (role == "MOB_001") Hare(part.ten, x, y);
                    else Garment(part.ten, x, y, role, gear);
                }
            }
            return _pixels;
        }

        private void Hare(string part, int x, int y)
        {
            if (part == "than_duoi")
            {
                Oval(x - 17, y - 3, 6, 6, Ink);
                Oval(x - 18, y - 2, 5, 5, Light);
                Oval(x - 2, y - 3, 19, 13, Ink);
                Oval(x - 2, y - 3, 18, 12, Wood);
                Oval(x - 5, y, 14, 8, Clay);
                Oval(x - 9, y + 3, 7, 4, Gold);
                Oval(x + 6, y - 8, 9, 6, Light);
            }
            if (part == "than_tren")
            {
                for (int j = 0; j < 21; j++)
                {
                    int span = j > 17 ? 2 : 4;
                    for (int s = 0; s < 2; s++)
                    {
                        int u = x + 4 + 10 * s - j * (s == 0 ? 2 : 1) / 3;
                        Box(u - span, y + 4 + j, 2 * span + 1, 1, Ink);
                        Box(u - span + 1, y + 4 + j, 2 * span - 1, 1, Gold);
                        if (j < 17) Box(u, y + 4 + j, 2, 1, Rgb(0xC98E6B));
                    }
                }
                Oval(x + 10, y - 2, 13, 11, Ink);
                Oval(x + 10, y - 2, 12, 10, Clay);
                Oval(x + 10, y + 1, 10, 6, Gold);
                Oval(x + 16, y - 6, 6, 4, Light);
                Oval(x + 12, y, 3, 4, Ink);
                Box(x + 11, y + 1, 2, 2, Light);
                Box(x + 20, y - 4, 3, 2, Wood);
            }
            if (part == "chan_T" || part == "chan_P")
            {
                x += part == "chan_T" ? -5 : 7;
                Oval(x, y - 9, 8, 7, Ink);
                Oval(x, y - 8, 7, 6, Clay);
                Oval(x + 2, y - 12, 5, 2, Light);
            }
        }

        private void Garment(string part, int x, int y, string role, int gear)
        {
            bool elder = role == "NPC_001";
            bool child = role == "NPC_004";
            bool smith = role == "NPC_002";
            bool healer = role == "NPC_003";
            Color32 skin = Rgb(0xF6D3B3);
            Color32 hair = elder ? Rgb(0xD8DEE6) : Rgb(0x3A3A4A);
            Color32 robe = elder ? Clay : child ? Rgb(0xF28C28) : smith ? Wood :
                healer ? Moss : role == "NPC_006" ? Rgb(0x6B4C9A) :
                (gear & 1) != 0 ? Rgb(0x1F6FB2) : Rgb(0xE6E6E6);
            Color32 shade = elder || smith ? Rgb(0x2B2523) : child ? Rgb(0xC8372D) :
                healer ? Pine : (gear & 1) != 0 ? Slate : Rgb(0x9AB8CC);
            switch (part)
            {
                case "dau":
                    Oval(x, y + 13, 13, 14, Ink);
                    Oval(x + 2, y + 11, 11, 10, Rgb(0xC98E6B));
                    Oval(x + 2, y + 12, 11, 10, skin);
                    Oval(x - 9, y + 10, 3, 4, skin);
                    for (int i = 0; i < 2; i++)
                    {
                        int u = x - 3 + i * 11;
                        Box(u, y + 8, 3, 5, Ink);
                        Box(u, y + 11, 1, 1, Light);
                        Box(u - 1, y + 14, 5, 1, Ink);
                    }
                    Box(x + 2, y + 5, 4, 1, Wood);
                    if (elder)
                    {
                        Oval(x + 2, y + 2, 7, 5, hair);
                        Box(x + 1, y - 4, 4, 8, Light);
                    }
                    break;
                case "toc_truoc":
                    Oval(x - 2, y + 21, 13, 8, Ink);
                    Oval(x - 2, y + 22, 12, 6, hair);
                    Oval(x - 4, y + 29, 6, 5, Ink);
                    Oval(x - 5, y + 30, 4, 3, hair);
                    Box(x - 10, y + 26, 13, 2, Gold);
                    Box(x - 11, y + 10, 4, 11, Ink);
                    for (int j = 0; j < 10; j++)
                        Box(x + 5 - j, y + 15 + j, 4, 1, hair);
                    Box(x - 10, y + 23, 6, 1, Rgb(0x9A948A));
                    if (healer || role == "CHR_ALL_F_T0") Oval(x - 10, y + 23, 3, 3, Rgb(0xF0533A));
                    break;
                case "toc_sau":
                    Oval(x - 4, y - 9, 6, 13, Ink);
                    Oval(x - 5, y - 8, 4, 11, hair);
                    if (role == "CHR_ALL_F_T0") Box(x - 8, y - 24, 6, 18, hair);
                    break;
                case "than_tren":
                    Box(x - 8, y - 7, 16, 18, Ink);
                    Box(x - 7, y - 6, 14, 16, robe);
                    Box(x + 4, y - 6, 3, 16, shade);
                    for (int j = 0; j < 11; j++)
                    {
                        Box(x - 6 + j, y + 9 - j, 2, 1, shade);
                        Box(x + 5 - j, y + 9 - j, 3, 1, Gold);
                    }
                    break;
                case "than_duoi":
                    Box(x - 9, y - 6, 18, 11, Ink);
                    Box(x - 8, y - 5, 16, 10, shade);
                    break;
                case "dai":
                    Box(x - 8, y, 16, 4, Wood);
                    Box(x, y, 5, 4, Gold);
                    Box(x + 1, y + 1, 2, 2, Rgb(0x488B8F));
                    break;
                case "chan_P":
                case "chan_T":
                    Box(x - 4, y - 16, 8, 19, Ink);
                    Box(x - 3, y - 11, 6, 13, shade);
                    Box(x - 3, y - 17, 10, 5, Ink);
                    Box(x - 3, y - 14, 7, 3, (gear & 2) == 0 ? Wood : Rgb(0xB8902A));
                    if ((gear & 2) != 0) Box(x - 3, y - 11, 6, 4, Slate);
                    break;
                case "vat_ao_truoc":
                case "vat_ao_sau":
                    for (int j = 0; j < 13; j++)
                    {
                        int u = x - 4 + (part == "vat_ao_truoc" ? j / 4 : -j / 3);
                        Box(u, y - j, 9, 1, Ink);
                        Box(u + 1, y - j, 7, 1, j == 11 ? Gold : robe);
                    }
                    break;
                case "ban_tay_P":
                case "ban_tay_T":
                    if (part == "ban_tay_P" && ((gear & 4) != 0 || elder || child))
                    {
                        for (int j = -12; j <= 19; j++)
                        {
                            int u = x + (elder ? 2 : j / 3);
                            Box(u - 2, y + j, 5, 1, Ink);
                            Box(u - 1, y + j, 3, 1, elder ? Clay : Gold);
                            if (j == 6 && !elder) Box(u - 6, y + j, 12, 2, Wood);
                        }
                        if (child)
                        {
                            Oval(x + 6, y + 16, 5, 5, Rgb(0xF0533A));
                            Box(x + 5, y + 15, 3, 3, Light);
                        }
                    }
                    Oval(x, y, 3, 4, Ink);
                    Oval(x, y, 2, 3, skin);
                    break;
                default:
                    for (int j = -3; j < 10; j++)
                    {
                        int u = x + (part.EndsWith("_P") ? j / 2 : -j / 2);
                        Box(u - 5, y - j, 10, 1, Ink);
                        Box(u - 4, y - j, 8, 1, j == 7 ? Gold : robe);
                        Box(u + 2, y - j, 2, 1, shade);
                    }
                    break;
            }
        }
    }
}
