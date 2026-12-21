#nullable enable
using UnityEngine;

namespace TCGE
{
    public static class PureDOOMInput
    {
        private static readonly KeyCode[] allKeys = (KeyCode[])System.Enum.GetValues(typeof(KeyCode));
        public static readonly KeyCode[] Keys = allKeys[..LastIndex()];

        /// <summary>Only include keyboard keys.</summary>
        private static int LastIndex()
        {
            for (int i = 0; i < allKeys.Length; i++)
            {
                if (allKeys[i] == KeyCode.Mouse0)
                {
                    return i - 1;
                }
            }

            return 0;
        }

        public static doom_button_t KeyCodeToDoomButton(KeyCode button) => button switch
        {
            KeyCode.Mouse0 => doom_button_t.DOOM_LEFT_BUTTON,
            KeyCode.Mouse1 => doom_button_t.DOOM_RIGHT_BUTTON,
            KeyCode.Mouse2 => doom_button_t.DOOM_MIDDLE_BUTTON,
            _ => 0,
        };

        public static doom_key_t KeyCodeToDoomKey(KeyCode scancode) => scancode switch
        {
            KeyCode.Tab => doom_key_t.DOOM_KEY_TAB,
            KeyCode.Return => doom_key_t.DOOM_KEY_ENTER,
            KeyCode.Escape => doom_key_t.DOOM_KEY_ESCAPE,
            KeyCode.Space => doom_key_t.DOOM_KEY_SPACE,
            KeyCode.Backslash => doom_key_t.DOOM_KEY_APOSTROPHE,
            KeyCode.KeypadMultiply => doom_key_t.DOOM_KEY_MULTIPLY,
            KeyCode.Comma => doom_key_t.DOOM_KEY_COMMA,
            KeyCode.Minus => doom_key_t.DOOM_KEY_MINUS,
            KeyCode.Period => doom_key_t.DOOM_KEY_PERIOD,
            KeyCode.Slash => doom_key_t.DOOM_KEY_SLASH,
            KeyCode.Alpha0 => doom_key_t.DOOM_KEY_0,
            KeyCode.Alpha1 => doom_key_t.DOOM_KEY_1,
            KeyCode.Alpha2 => doom_key_t.DOOM_KEY_2,
            KeyCode.Alpha3 => doom_key_t.DOOM_KEY_3,
            KeyCode.Alpha4 => doom_key_t.DOOM_KEY_4,
            KeyCode.Alpha5 => doom_key_t.DOOM_KEY_5,
            KeyCode.Alpha6 => doom_key_t.DOOM_KEY_6,
            KeyCode.Alpha7 => doom_key_t.DOOM_KEY_7,
            KeyCode.Alpha8 => doom_key_t.DOOM_KEY_8,
            KeyCode.Alpha9 => doom_key_t.DOOM_KEY_9,
            KeyCode.Semicolon => doom_key_t.DOOM_KEY_SEMICOLON,
            KeyCode.Equals => doom_key_t.DOOM_KEY_EQUALS,
            KeyCode.LeftBracket => doom_key_t.DOOM_KEY_LEFT_BRACKET,
            KeyCode.RightBracket => doom_key_t.DOOM_KEY_RIGHT_BRACKET,
            KeyCode.A => doom_key_t.DOOM_KEY_A,
            KeyCode.B => doom_key_t.DOOM_KEY_B,
            KeyCode.C => doom_key_t.DOOM_KEY_C,
            KeyCode.D => doom_key_t.DOOM_KEY_D,
            KeyCode.E => doom_key_t.DOOM_KEY_E,
            KeyCode.F => doom_key_t.DOOM_KEY_F,
            KeyCode.G => doom_key_t.DOOM_KEY_G,
            KeyCode.H => doom_key_t.DOOM_KEY_H,
            KeyCode.I => doom_key_t.DOOM_KEY_I,
            KeyCode.J => doom_key_t.DOOM_KEY_J,
            KeyCode.K => doom_key_t.DOOM_KEY_K,
            KeyCode.L => doom_key_t.DOOM_KEY_L,
            KeyCode.M => doom_key_t.DOOM_KEY_M,
            KeyCode.N => doom_key_t.DOOM_KEY_N,
            KeyCode.O => doom_key_t.DOOM_KEY_O,
            KeyCode.P => doom_key_t.DOOM_KEY_P,
            KeyCode.Q => doom_key_t.DOOM_KEY_Q,
            KeyCode.R => doom_key_t.DOOM_KEY_R,
            KeyCode.S => doom_key_t.DOOM_KEY_S,
            KeyCode.T => doom_key_t.DOOM_KEY_T,
            KeyCode.U => doom_key_t.DOOM_KEY_U,
            KeyCode.V => doom_key_t.DOOM_KEY_V,
            KeyCode.W => doom_key_t.DOOM_KEY_W,
            KeyCode.X => doom_key_t.DOOM_KEY_X,
            KeyCode.Y => doom_key_t.DOOM_KEY_Y,
            KeyCode.Z => doom_key_t.DOOM_KEY_Z,
            KeyCode.Backspace => doom_key_t.DOOM_KEY_BACKSPACE,
            KeyCode.LeftControl or KeyCode.RightControl => doom_key_t.DOOM_KEY_CTRL,
            KeyCode.LeftArrow => doom_key_t.DOOM_KEY_LEFT_ARROW,
            KeyCode.UpArrow => doom_key_t.DOOM_KEY_UP_ARROW,
            KeyCode.RightArrow => doom_key_t.DOOM_KEY_RIGHT_ARROW,
            KeyCode.DownArrow => doom_key_t.DOOM_KEY_DOWN_ARROW,
            KeyCode.LeftShift or KeyCode.RightShift => doom_key_t.DOOM_KEY_SHIFT,
            KeyCode.LeftAlt or KeyCode.RightAlt => doom_key_t.DOOM_KEY_ALT,
            KeyCode.F1 => doom_key_t.DOOM_KEY_F1,
            KeyCode.F2 => doom_key_t.DOOM_KEY_F2,
            KeyCode.F3 => doom_key_t.DOOM_KEY_F3,
            KeyCode.F4 => doom_key_t.DOOM_KEY_F4,
            KeyCode.F5 => doom_key_t.DOOM_KEY_F5,
            KeyCode.F6 => doom_key_t.DOOM_KEY_F6,
            KeyCode.F7 => doom_key_t.DOOM_KEY_F7,
            KeyCode.F8 => doom_key_t.DOOM_KEY_F8,
            KeyCode.F9 => doom_key_t.DOOM_KEY_F9,
            KeyCode.F10 => doom_key_t.DOOM_KEY_F10,
            KeyCode.F11 => doom_key_t.DOOM_KEY_F11,
            KeyCode.F12 => doom_key_t.DOOM_KEY_F12,
            KeyCode.Pause => doom_key_t.DOOM_KEY_PAUSE,
            _ => doom_key_t.DOOM_KEY_UNKNOWN,
        };
    }
}
