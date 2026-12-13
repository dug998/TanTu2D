using Game.Client.Net;
using Game.Client.Session;
using Game.Client.Ui;
using Game.Client.World;
using UnityEngine;

namespace Game.Client
{
    /// <summary>
    /// M0: tự dựng các thành phần client khi vào Play ở bất kỳ scene nào chưa có (không cần sửa scene bằng tay).
    /// M5 chuyển sang scene/prefab chuẩn với GUBootstrap.
    /// </summary>
    public static class ClientBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindFirstObjectByType<WorldView>() != null)
            {
                return;
            }

            Application.runInBackground = true;
            Application.targetFrameRate = 60;
            _ = NetClient.Instance;
            _ = GameSession.Instance;
            var root = new GameObject("TanTu (M0)");
            root.AddComponent<WorldView>();
            root.AddComponent<DevLoginGui>();
        }
    }
}
