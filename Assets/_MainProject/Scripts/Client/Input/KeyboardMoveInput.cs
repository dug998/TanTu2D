using Game.Shared.Net;
using UnityEngine.InputSystem;

namespace Game.Client.Input
{
    /// <summary>
    /// Đọc hướng chạy từ bàn phím (WASD / mũi tên) → 8 hướng của MOVE_INPUT.
    /// Cần điều khiển trên điện thoại (joystick ảo) thêm ở M5 theo ui_lop1.md.
    /// </summary>
    public static class KeyboardMoveInput
    {
        public static byte ReadDir()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return MoveDir.Stop;
            }

            float x = 0f;
            float y = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
            return MoveDir.FromVector(x, y);
        }
    }
}
