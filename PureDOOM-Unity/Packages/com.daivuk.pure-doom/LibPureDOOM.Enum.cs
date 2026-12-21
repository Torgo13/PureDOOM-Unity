#nullable enable
#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    public enum doom_framebuffer_t
    {
        indexed = 1,
        RGB = 3,
        RGBA = 4,
    }

    public enum doom_seek_t
    {
        DOOM_SEEK_CUR = 1,
        DOOM_SEEK_END = 2,
        DOOM_SEEK_SET = 0
    }

    /// <summary>Doom key mapping</summary>
    public enum doom_key_t
    {
        DOOM_KEY_UNKNOWN = -1,
        DOOM_KEY_TAB = 9,
        DOOM_KEY_ENTER = 13,
        DOOM_KEY_ESCAPE = 27,
        DOOM_KEY_SPACE = 32,
        DOOM_KEY_APOSTROPHE = '\'',
        DOOM_KEY_MULTIPLY = '*',
        DOOM_KEY_COMMA = ',',
        DOOM_KEY_MINUS = 0x2d,
        DOOM_KEY_PERIOD = '.',
        DOOM_KEY_SLASH = '/',
        DOOM_KEY_0 = '0',
        DOOM_KEY_1 = '1',
        DOOM_KEY_2 = '2',
        DOOM_KEY_3 = '3',
        DOOM_KEY_4 = '4',
        DOOM_KEY_5 = '5',
        DOOM_KEY_6 = '6',
        DOOM_KEY_7 = '7',
        DOOM_KEY_8 = '8',
        DOOM_KEY_9 = '9',
        DOOM_KEY_SEMICOLON = ';',
        DOOM_KEY_EQUALS = 0x3d,
        DOOM_KEY_LEFT_BRACKET = '[',
        DOOM_KEY_RIGHT_BRACKET = ']',
        DOOM_KEY_A = 'a',
        DOOM_KEY_B = 'b',
        DOOM_KEY_C = 'c',
        DOOM_KEY_D = 'd',
        DOOM_KEY_E = 'e',
        DOOM_KEY_F = 'f',
        DOOM_KEY_G = 'g',
        DOOM_KEY_H = 'h',
        DOOM_KEY_I = 'i',
        DOOM_KEY_J = 'j',
        DOOM_KEY_K = 'k',
        DOOM_KEY_L = 'l',
        DOOM_KEY_M = 'm',
        DOOM_KEY_N = 'n',
        DOOM_KEY_O = 'o',
        DOOM_KEY_P = 'p',
        DOOM_KEY_Q = 'q',
        DOOM_KEY_R = 'r',
        DOOM_KEY_S = 's',
        DOOM_KEY_T = 't',
        DOOM_KEY_U = 'u',
        DOOM_KEY_V = 'v',
        DOOM_KEY_W = 'w',
        DOOM_KEY_X = 'x',
        DOOM_KEY_Y = 'y',
        DOOM_KEY_Z = 'z',
        DOOM_KEY_BACKSPACE = 127,
        DOOM_KEY_CTRL = (0x80 + 0x1d), // Both left and right
        DOOM_KEY_LEFT_ARROW = 0xac,
        DOOM_KEY_UP_ARROW = 0xad,
        DOOM_KEY_RIGHT_ARROW = 0xae,
        DOOM_KEY_DOWN_ARROW = 0xaf,
        DOOM_KEY_SHIFT = (0x80 + 0x36), // Both left and right
        DOOM_KEY_ALT = (0x80 + 0x38), // Both left and right
        DOOM_KEY_F1 = (0x80 + 0x3b),
        DOOM_KEY_F2 = (0x80 + 0x3c),
        DOOM_KEY_F3 = (0x80 + 0x3d),
        DOOM_KEY_F4 = (0x80 + 0x3e),
        DOOM_KEY_F5 = (0x80 + 0x3f),
        DOOM_KEY_F6 = (0x80 + 0x40),
        DOOM_KEY_F7 = (0x80 + 0x41),
        DOOM_KEY_F8 = (0x80 + 0x42),
        DOOM_KEY_F9 = (0x80 + 0x43),
        DOOM_KEY_F10 = (0x80 + 0x44),
        DOOM_KEY_F11 = (0x80 + 0x57),
        DOOM_KEY_F12 = (0x80 + 0x58),
        DOOM_KEY_PAUSE = 0xff
    }

    /// <summary>Mouse button mapping</summary>
    public enum doom_button_t
    {
        DOOM_LEFT_BUTTON = 0,
        DOOM_RIGHT_BUTTON = 1,
        DOOM_MIDDLE_BUTTON = 2
    }
}
