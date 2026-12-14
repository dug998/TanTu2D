using Game.Client.Data;
using Game.Client.Net;
using Game.Client.World;
using Game.Shared.Cultivation;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Khung tu vi TẠM (IMGUI) của M1d: cảnh giới, thanh tu vi, kho tích trữ, báo tràn, nút phá bình cảnh + popup tỉ lệ.
    /// Thay bằng HUD v3 và popup UI_PHACHUONG ở M5. Chữ chưa qua text ID vì màn này sẽ bỏ.
    /// </summary>
    public sealed class CultivationGui
    {
        private const float OverflowShowSeconds = 3f;
        private const float BarHeight = 14f;
        private static readonly Color BarBack = new Color(0f, 0f, 0f, 0.6f);
        private static readonly Color BarFill = new Color(0.45f, 0.8f, 1f, 1f);
        private static readonly Color BarFull = new Color(1f, 0.85f, 0.3f, 1f);

        private CultivationUpdate _shown;
        private float _overflowUntil;
        private long _overflow;
        private PhaChuongPreviewOk _preview;
        private bool _pending;
        private string _result = "";

        public void Draw(Rect area, WorldView world)
        {
            CultivationUpdate c = world.Cultivation;
            if (c == null)
            {
                return;
            }

            TrackOverflow(c);
            bool full = c.TuViCan > 0 && c.TuVi >= c.TuViCan;
            GUI.Label(new Rect(area.x, area.y, area.width, 24f),
                $"{ClientData.RealmName(c.RealmId)} · cấp {c.Level} · tu vi {c.TuVi:N0} / {c.TuViCan:N0}" + (c.TichTru > 0 ? $" · tích trữ {c.TichTru:N0}" : ""));
            DrawBar(new Rect(area.x, area.y + 26f, area.width, BarHeight), c.TuViCan > 0 ? (float)c.TuVi / c.TuViCan : 1f, full);

            float y = area.y + 26f + BarHeight + 4f;
            if (Time.unscaledTime < _overflowUntil)
            {
                GUI.Label(new Rect(area.x, y, area.width, 24f), $"Tu vi tràn: mất {_overflow:N0}");
                y += 24f;
            }

            if (full && c.Block == CultivationBlock.DoKiep)
            {
                GUI.Label(new Rect(area.x, y, area.width, 24f), "Đại viên mãn – chờ độ Thiên Kiếp");
            }
            else if (full && c.Block == CultivationBlock.PhaChuong)
            {
                GUI.enabled = !_pending;
                if (GUI.Button(new Rect(area.x, y, 200f, 32f), _pending ? "…" : "Phá bình cảnh"))
                {
                    RequestPreview();
                }

                GUI.enabled = true;
            }

            if (_result.Length > 0)
            {
                GUI.Label(new Rect(area.x + 210f, y + 4f, area.width - 210f, 24f), _result);
            }

            if (_preview != null)
            {
                DrawPreview();
            }
        }

        private static void DrawBar(Rect rect, float fill, bool full)
        {
            Color old = GUI.color;
            GUI.color = BarBack;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = full ? BarFull : BarFill;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(fill), rect.height), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void TrackOverflow(CultivationUpdate c)
        {
            if (ReferenceEquals(c, _shown))
            {
                return;
            }

            _shown = c;
            if (c.Tran > 0)
            {
                _overflow = c.Tran;
                _overflowUntil = Time.unscaledTime + OverflowShowSeconds;
            }
        }

        private void DrawPreview()
        {
            const float width = 380f;
            var box = new Rect(1280f / 2f - width / 2f, 220f, width, 240f);
            GUILayout.BeginArea(box, GUI.skin.box);
            GUILayout.Label("Phá bình cảnh");
            GUILayout.Label($"Tỉ lệ gốc: {Percent(_preview.TiLeGocBp)}");
            foreach (PhaChuongLine line in _preview.CacDong)
            {
                string name = line.Ten == PhaChuongLine.TichLuy ? "Tích lũy phá chướng" : line.Ten;
                GUILayout.Label($"+ {name}: {Percent(line.Bp)}");
            }

            GUILayout.Label($"Tỉ lệ cuối: {Percent(_preview.TiLeCuoiBp)}");
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Xác nhận", GUILayout.Height(40f)))
            {
                RequestDo();
            }

            if (GUILayout.Button("Hủy", GUILayout.Height(40f)))
            {
                _preview = null;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private static string Percent(int bp) => $"{bp / 100f:0.##}%";

        private void RequestPreview()
        {
            _pending = true;
            _result = "";
            NetClient.Instance.Request(Op.PhaChuongPreview, null, OnPreview);
        }

        private void RequestDo()
        {
            _preview = null;
            _pending = true;
            NetClient.Instance.Request(Op.PhaChuongDo, new PhaChuongDoReq { UseNgungKhi = false }, OnDo);
        }

        private void OnPreview(PacketHeader header, ByteBuffer body)
        {
            _pending = false;
            if (header.Op == Op.Error)
            {
                _result = ClientData.Error(PacketCodec.ReadBody<ErrorMsg>(body).Code);
                return;
            }

            _preview = PacketCodec.ReadBody<PhaChuongPreviewOk>(body);
        }

        private void OnDo(PacketHeader header, ByteBuffer body)
        {
            _pending = false;
            if (header.Op == Op.Error)
            {
                _result = ClientData.Error(PacketCodec.ReadBody<ErrorMsg>(body).Code);
                return;
            }

            PhaChuongDoOk ok = PacketCodec.ReadBody<PhaChuongDoOk>(body);
            _result = ok.ThanhCong
                ? $"Phá bình cảnh thành công – cấp {ok.Level}"
                : $"Thất bại – tích lũy phá chướng {Percent(ok.TichLuyBp)}";
        }
    }
}
