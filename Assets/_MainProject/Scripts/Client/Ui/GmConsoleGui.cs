using Game.Client.Net;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Ô gõ lệnh GM tạm (IMGUI) để thử nghiệm: /tp, /setlevel, /who… Server chỉ nhận từ tài khoản GM (appsettings GmAccounts).
    /// Thay bằng màn GM thật khi làm công cụ vận hành.
    /// </summary>
    public sealed class GmConsoleGui
    {
        private const int MaxLineLength = 120;

        private string _line = "";
        private string _output = "";

        public void Draw(Rect area)
        {
            GUILayout.BeginArea(area);
            GUILayout.BeginHorizontal();
            _line = GUILayout.TextField(_line, MaxLineLength, GUILayout.Width(area.width - 90f));
            bool enter = Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return;
            if ((GUILayout.Button("Lệnh GM", GUILayout.Width(84f)) || enter) && _line.Trim().Length > 0)
            {
                Send(_line.Trim());
            }

            GUILayout.EndHorizontal();
            if (_output.Length > 0)
            {
                GUILayout.Label(_output);
            }

            GUILayout.EndArea();
        }

        private void Send(string line)
        {
            _output = "…";
            NetClient.Instance.Request(Op.GmCommand, new GmCommandReq { Line = line }, OnReply);
        }

        private void OnReply(PacketHeader header, ByteBuffer body)
        {
            _output = header.Op == Op.Error
                ? $"Lỗi: {PacketCodec.ReadBody<ErrorMsg>(body).Code}"
                : PacketCodec.ReadBody<GmCommandOk>(body).Output;
        }
    }
}
