using Game.Client.Combat;
using Game.Client.Data;
using Game.Client.Net;
using Game.Client.Rig;
using Game.Client.Session;
using Game.Client.World;
using Game.Shared.Net;
using Game.Shared.Net.Messages;
using UnityEngine;

namespace Game.Client.Ui
{
    /// <summary>
    /// Màn TẠM của M0 (IMGUI): đăng nhập, chọn / tạo nhân vật, dòng trạng thái khi chơi.
    /// Thay ở M5 bằng UIScreen theo ui_lop1.md + ui_mockup (TU_QUYET 13/12). Chữ ở đây chưa qua text ID vì màn này sẽ bỏ.
    /// </summary>
    public sealed class DevLoginGui : MonoBehaviour
    {
        private const float RefWidth = 1280f;
        private const float RefHeight = 720f;

        private WorldView _world;
        private string _host = "127.0.0.1";
        private string _user = "";
        private string _password = "";
        private string _newName = "";
        private bool _female;
        private int _hair;
        private RigShowcase _showcase;
        private readonly GmConsoleGui _gm = new GmConsoleGui();
        private readonly CultivationGui _cultivation = new CultivationGui();
        private readonly KiepGui _kiep = new KiepGui();
        private readonly SkillBarGui _skillBar = new SkillBarGui();
        private readonly QuestGui _quests = new QuestGui();
        private readonly SectGui _sect = new SectGui();
        private readonly BagGui _bag = new BagGui();
        private readonly ShopGui _shop = new ShopGui();
        private readonly EnhanceGui _enhance = new EnhanceGui();

        private void Start()
        {
            _world = FindFirstObjectByType<WorldView>();
            _user = PlayerPrefs.GetString("tantu.user", "");
            _host = PlayerPrefs.GetString("tantu.host", "127.0.0.1");
        }

        private void Update()
        {
            GameSession session = GameSession.Instance;
            if (session != null && session.Phase == SessionPhase.InWorld && _world != null)
            {
                _sect.Tick(_world);
                _bag.Tick(_world);
                _shop.Tick(_world);
                _enhance.Tick(_world);
                _quests.Tick(_world, _bag.IsOpen || _shop.IsOpen || _enhance.IsOpen || _sect.IsOpen);
            }
            else
            {
                _world?.Interaction.Close();
                _bag.Close();
                _shop.Close();
                _enhance.Close();
            }
        }

        private void OnGUI()
        {
            float scale = Mathf.Min(Screen.width / RefWidth, Screen.height / RefHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUI.skin.label.fontSize = 18;
            GUI.skin.button.fontSize = 18;
            GUI.skin.textField.fontSize = 18;

            GameSession session = GameSession.Instance;
            switch (session.Phase)
            {
                case SessionPhase.Offline:
                    DrawLogin(session);
                    break;
                case SessionPhase.Connecting:
                case SessionPhase.LoggingIn:
                case SessionPhase.Entering:
                    DrawPanel("Đang kết nối…", session.Message);
                    break;
                case SessionPhase.CharSelect:
                    DrawCharSelect(session);
                    break;
                case SessionPhase.InWorld:
                    DrawHud(session);
                    break;
                case SessionPhase.Reconnecting:
                    DrawHud(session);
                    GUI.Box(new Rect(RefWidth / 2f - 220f, 300f, 440f, 60f), $"Mất kết nối – đang nối lại sau {session.ReconnectIn:0} giây…");
                    break;
            }
        }

        private void DrawLogin(GameSession session)
        {
            if (_showcase != null)
            {
                DrawShowcaseBar();
                return;
            }

            GUILayout.BeginArea(new Rect(RefWidth / 2f - 220f, 160f, 440f, 400f), GUI.skin.box);
            GUILayout.Label("TÁN TU – bản thử M0");
            GUILayout.Label("Máy chủ");
            _host = GUILayout.TextField(_host, 64);
            GUILayout.Label("Tài khoản (chưa có thì tự tạo)");
            _user = GUILayout.TextField(_user, 32);
            GUILayout.Label("Mật khẩu (từ 4 ký tự)");
            _password = GUILayout.PasswordField(_password, '*', 64);
            GUILayout.Space(10f);
            if (GUILayout.Button("Vào", GUILayout.Height(44f)))
            {
                PlayerPrefs.SetString("tantu.user", _user);
                PlayerPrefs.SetString("tantu.host", _host);
                session.Login(_host.Trim(), ProtocolInfo.DefaultPort, _user.Trim(), _password);
            }

            if (_world != null && GUILayout.Button("Xem ghép xương (A0)"))
            {
                _showcase = _world.CreateRigShowcase();
            }

            DrawMessage(session.Message);
            GUILayout.EndArea();
        }

        private void DrawShowcaseBar()
        {
            GUILayout.BeginArea(new Rect(16f, 16f, 520f, 90f), GUI.skin.box);
            GUILayout.Label("Phím 1–8: idle run attack cast hurt die meditate ride · 0 / Space: vòng tự động");
            if (GUILayout.Button("Đóng"))
            {
                Destroy(_showcase.gameObject);
                _showcase = null;
            }

            GUILayout.EndArea();
        }

        private void DrawCharSelect(GameSession session)
        {
            GUILayout.BeginArea(new Rect(RefWidth / 2f - 260f, 100f, 520f, 520f), GUI.skin.box);
            GUILayout.Label("Chọn nhân vật");
            foreach (CharBrief brief in session.Chars)
            {
                if (GUILayout.Button($"{brief.Name} · cấp {brief.Level}", GUILayout.Height(40f)))
                {
                    session.EnterWorld(brief.Id);
                }
            }

            GUILayout.Space(16f);
            GUILayout.Label("Tạo nhân vật mới (2–12 chữ, không dấu cách)");
            _newName = GUILayout.TextField(_newName, NameRules.MaxLength);
            GUILayout.BeginHorizontal();
            _female = GUILayout.Toggle(_female, _female ? "Nữ" : "Nam", GUI.skin.button, GUILayout.Width(100f));
            GUILayout.Label($"Màu tóc {_hair}", GUILayout.Width(110f));
            _hair = Mathf.RoundToInt(GUILayout.HorizontalSlider(_hair, 0, CharCreateReq.MaxHairColor, GUILayout.Width(200f)));
            GUILayout.EndHorizontal();
            if (GUILayout.Button("Tạo", GUILayout.Height(40f)))
            {
                session.CreateChar(_newName.Trim(), _female ? Gender.F : Gender.M, (byte)_hair);
            }

            if (GUILayout.Button("Thoát"))
            {
                session.Logout();
            }

            DrawMessage(session.Message);
            GUILayout.EndArea();
        }

        private void DrawHud(GameSession session)
        {
            string map = _world != null ? ClientData.MapName(_world.MapId) : "";
            int count = _world != null ? _world.EntityCount : 0;
            int ping = NetClient.Instance.PingMs;
            GUI.Label(new Rect(12f, 8f, 1050f, 28f), $"{map} · {count} thực thể · ping {(ping < 0 ? "-" : ping.ToString())} ms · WASD đi · J/Space đánh · B túi · F nhặt · E nói chuyện");

            bool shakeOn = ScreenShake.Enabled.Value;
            if (GUI.Button(new Rect(RefWidth - 190f, 8f, 178f, 32f), shakeOn ? "Rung màn: Bật" : "Rung màn: Tắt"))
            {
                ScreenShake.Enabled.Value = !shakeOn;
            }

            if (!string.IsNullOrEmpty(session.Message))
            {
                GUI.Label(new Rect(12f, 36f, 900f, 28f), session.Message);
            }

            if (session.Phase == SessionPhase.InWorld && _world != null && _world.Interaction.Speaker != null)
            {
                _world.SetTypingGm(false);
                _quests.Draw(_world, _sect, _bag, _shop);
                return;
            }

            var gmRect = new Rect(12f, RefHeight - 76f, 460f, 68f);
            if (Event.current.type == EventType.MouseDown && !gmRect.Contains(Event.current.mousePosition))
            {
                GUIUtility.keyboardControl = 0;
            }

            if (_world != null)
            {
                _cultivation.Draw(new Rect(12f, 64f, 620f, 120f), _world);
                _bag.DrawCurrencyHud(_world);
                _skillBar.Draw(_world);
                _sect.Draw(_world);
                _shop.Draw(_world, _bag, _enhance);
                _enhance.Draw(_world, _shop);
                _bag.Draw(_world, _shop.IsOpen);
                _kiep.Draw(_world);
            }

            // Khung chọn thẻ chiếm cả phần dưới bên trái trong Thiên Kiếp.
            if (_world == null || !_world.Kiep.Active)
            {
                _gm.Draw(gmRect);
            }

            if (_world != null)
            {
                _world.SetTypingGm(GUIUtility.keyboardControl != 0);
                if (session.Phase == SessionPhase.InWorld && _world.HasSelf && !_world.IsSelfDead
                    && !_world.Kiep.Active && !_bag.IsOpen && !_shop.IsOpen && !_enhance.IsOpen && !_sect.IsOpen)
                    _quests.Draw(_world, _sect, _bag, _shop);
            }

            if (_world != null && _world.IsSelfDead)
            {
                DrawReviveDialog();
            }
        }

        private void DrawReviveDialog()
        {
            GUILayout.BeginArea(new Rect(RefWidth / 2f - 180f, RefHeight / 2f - 70f, 360f, 140f), GUI.skin.box);
            GUILayout.Space(12f);
            GUILayout.Label("Bạn đã tử vong");
            GUILayout.Space(16f);
            GUI.enabled = !_world.RevivePending;
            if (GUILayout.Button(_world.RevivePending ? "Đang hồi sinh…" : "Về điểm hồi sinh", GUILayout.Height(46f)))
            {
                _world.RequestRevive();
            }

            GUI.enabled = true;
            GUILayout.EndArea();
        }

        private static void DrawPanel(string title, string message)
        {
            GUILayout.BeginArea(new Rect(RefWidth / 2f - 200f, 300f, 400f, 120f), GUI.skin.box);
            GUILayout.Label(title);
            DrawMessage(message);
            GUILayout.EndArea();
        }

        private static void DrawMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                GUILayout.Label(message);
            }
        }
    }
}
