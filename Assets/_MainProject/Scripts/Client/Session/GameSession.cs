using System;
using System.Collections.Generic;
using GameUp.Core;
using Game.Client.Data;
using Game.Client.Net;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using Game.Shared.Serialization;
using UnityEngine;

namespace Game.Client.Session
{
    /// <summary>
    /// Luồng phiên: kết nối → HELLO → LOGIN → chọn/tạo nhân vật → CHAR_ENTER.
    /// Mất kết nối khi đang chơi thì tự nối lại (chờ 1, 2, 4… tối đa 10 giây) và vào lại đúng nhân vật.
    /// </summary>
    public sealed class GameSession : MonoSingleton<GameSession>
    {
        private const string Tag = "Session";
        private const float MaxReconnectDelay = 10f;

        private NetClient _net;
        private string _host;
        private int _port;
        private string _user;
        private string _password;
        private long _charId;
        private int _reconnectAttempt;
        private float _reconnectAt;

        protected override bool IsPersistent => true;

        public SessionPhase Phase { get; private set; } = SessionPhase.Offline;
        public List<CharBrief> Chars { get; } = new List<CharBrief>();

        /// <summary>Câu báo cho người chơi (đã dịch từ mã lỗi); rỗng khi không có gì.</summary>
        public string Message { get; private set; } = "";

        public float ReconnectIn => Mathf.Max(0f, _reconnectAt - Time.unscaledTime);

        /// <summary>Vào thế giới (lần đầu hoặc sau khi nối lại).</summary>
        public event Action<EnterOk> Entered;

        public void Login(string host, int port, string user, string password)
        {
            _host = host;
            _port = port;
            _user = user;
            _password = password;
            _charId = 0;
            Message = "";
            StartConnect(SessionPhase.Connecting);
        }

        public void CreateChar(string name, Gender gender, byte hairColor)
        {
            var req = new CharCreateReq { Name = name, Gender = gender, HairColor = hairColor };
            NetClient.Instance.Request(Op.CharCreate, req, OnCharCreated);
        }

        public void EnterWorld(long charId)
        {
            _charId = charId;
            Phase = SessionPhase.Entering;
            NetClient.Instance.Request(Op.CharEnter, new CharEnterReq { CharId = charId }, OnEntered);
        }

        public void Logout()
        {
            _charId = 0;
            Phase = SessionPhase.Offline;
            NetClient.Instance.Disconnect("người chơi thoát");
        }

        protected override void Awake()
        {
            base.Awake();
            _net = NetClient.Instance;
            _net.Connected += OnConnected;
            _net.Disconnected += OnDisconnected;
            _net.PacketReceived += OnPacket;
        }

        private void OnDestroy()
        {
            // Khi thoát ứng dụng Instance trả null; dùng tham chiếu giữ từ Awake.
            if (_net == null)
            {
                return;
            }

            _net.Connected -= OnConnected;
            _net.Disconnected -= OnDisconnected;
            _net.PacketReceived -= OnPacket;
        }

        private void Update()
        {
            if (Phase == SessionPhase.Reconnecting && NetClient.Instance.State == NetState.Disconnected && Time.unscaledTime >= _reconnectAt)
            {
                NetClient.Instance.Connect(_host, _port);
            }
        }

        private void StartConnect(SessionPhase phase)
        {
            NetClient.Instance.Disconnect("kết nối mới");
            Phase = phase;
            NetClient.Instance.Connect(_host, _port);
        }

        private void OnConnected()
        {
            var hello = new HelloReq { ClientVersion = ProtocolInfo.Version, DeviceId = SystemInfo.deviceUniqueIdentifier, Lang = "vi" };
            NetClient.Instance.Request(Op.Hello, hello, OnHello);
        }

        private void OnHello(PacketHeader header, ByteBuffer body)
        {
            if (!IsOk(header, body, Op.Hello))
            {
                Phase = SessionPhase.Offline;
                return;
            }

            if (Phase != SessionPhase.Reconnecting)
            {
                Phase = SessionPhase.LoggingIn;
            }

            NetClient.Instance.Request(Op.Login, LoginReq.FromCredentials(_user, _password), OnLogin);
        }

        private void OnLogin(PacketHeader header, ByteBuffer body)
        {
            if (!IsOk(header, body, Op.Login))
            {
                Phase = SessionPhase.Offline;
                NetClient.Instance.Disconnect("đăng nhập lỗi");
                return;
            }

            if (Phase == SessionPhase.Reconnecting && _charId != 0)
            {
                GULogger.Log(Tag, $"nối lại xong, vào lại nhân vật {_charId}");
                EnterWorld(_charId);
                return;
            }

            NetClient.Instance.Request(Op.CharList, null, OnCharList);
        }

        private void OnCharList(PacketHeader header, ByteBuffer body)
        {
            if (!IsOk(header, body, Op.CharList))
            {
                return;
            }

            Chars.Clear();
            Chars.AddRange(PacketCodec.ReadBody<CharListOk>(body).Chars);
            Phase = SessionPhase.CharSelect;
        }

        private void OnCharCreated(PacketHeader header, ByteBuffer body)
        {
            if (IsOk(header, body, Op.CharCreate))
            {
                Chars.Add(PacketCodec.ReadBody<CharBrief>(body));
                Message = "";
            }
        }

        private void OnEntered(PacketHeader header, ByteBuffer body)
        {
            if (header.Op != Op.EnterOk)
            {
                IsOk(header, body, Op.CharEnter);
                Phase = SessionPhase.CharSelect;
                return;
            }

            EnterOk enter = PacketCodec.ReadBody<EnterOk>(body);
            _reconnectAttempt = 0;
            Message = "";
            Phase = SessionPhase.InWorld;
            GULogger.Log(Tag, $"vào {enter.Map.MapId} tại ({enter.Map.X:0.#},{enter.Map.Y:0.#})");
            Entered?.Invoke(enter);
        }

        private void OnPacket(PacketHeader header, ByteBuffer body)
        {
            if (header.Op != Op.Error)
            {
                return;
            }

            ErrorMsg error = PacketCodec.ReadBody<ErrorMsg>(body);
            if (error.Code == ErrorCode.DaDangNhap)
            {
                // Bị đá vì đăng nhập nơi khác: không tự nối lại, kẻo hai máy đá nhau mãi.
                _charId = 0;
                Phase = SessionPhase.Offline;
            }

            Message = ClientData.Error(error.Code);
        }

        private void OnDisconnected(string reason)
        {
            bool wasPlaying = _charId != 0 && (Phase == SessionPhase.InWorld || Phase == SessionPhase.Entering || Phase == SessionPhase.Reconnecting);
            if (!wasPlaying)
            {
                if (Phase != SessionPhase.Offline)
                {
                    Message = $"Mất kết nối: {reason}";
                }

                Phase = SessionPhase.Offline;
                return;
            }

            float delay = Mathf.Min(MaxReconnectDelay, Mathf.Pow(2f, _reconnectAttempt));
            _reconnectAttempt++;
            _reconnectAt = Time.unscaledTime + delay;
            Phase = SessionPhase.Reconnecting;
            GULogger.Warning(Tag, $"mất kết nối ({reason}), nối lại sau {delay:0}s (lần {_reconnectAttempt})");
        }

        private bool IsOk(PacketHeader header, ByteBuffer body, string op)
        {
            if (header.Op == Op.Ok(op))
            {
                return true;
            }

            string code = header.Op == Op.Error ? PacketCodec.ReadBody<ErrorMsg>(body).Code : header.Op;
            Message = ClientData.Error(code);
            GULogger.Warning(Tag, $"{op} lỗi: {code}");
            return false;
        }
    }
}
