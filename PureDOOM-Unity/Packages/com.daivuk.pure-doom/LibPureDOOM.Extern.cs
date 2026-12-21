#nullable enable
using System.Runtime.InteropServices;

namespace TCGE
{
    public static partial class LibPureDOOM
    {
#if UNITY_EDITOR
        const string __DllName = "pureDOOM";
#else
        const string __DllName = "__Internal";
#endif // UNITY_EDITOR

        /// <summary>Set default configurations. Lets say, changing arrows to WASD as default controls.</summary>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern void doom_set_default_int(string name, int value);

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "Interop helper")]
        public static void doom_set_default_int(string name, doom_key_t value) => doom_set_default_int(name, (int)value);

        /// <inheritdoc cref="doom_set_default_int"/>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern void doom_set_default_string(string name, string value);

        #region Callbacks
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_print(System.IntPtr print_fn);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_malloc(System.IntPtr malloc_fn, System.IntPtr free_fn);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_file_io(
            System.IntPtr open_fn,
            System.IntPtr close_fn,
            System.IntPtr read_fn,
            System.IntPtr write_fn,
            System.IntPtr seek_fn,
            System.IntPtr tell_fn,
            System.IntPtr eof_fn
        );

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_gettime(System.IntPtr gettime_fn);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_exit(System.IntPtr exit_fn);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        static extern void doom_set_getenv(System.IntPtr getenv_fn);
        #endregion // Callbacks

        /// <summary>Initializes DOOM and start things up. Call only once.</summary>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern void doom_init(int argc, [In] string[] argv, int flags);

        /// <inheritdoc cref="doom_init(int, string[], int)"/>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "Interop helper")]
        public static void doom_init(string[] argv, int flags) => doom_init(argv.Length, argv, flags);

        /// <summary>Call this every frame.</summary>
        /// <remarks>This will update at 35 FPS.</remarks>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_update();

        /// <summary>Call this every frame.</summary>
        /// <remarks>This will run a frame every time it's called, regardless of FPS.</remarks>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_force_update();

        /// <summary>Channels: 1 = indexed, 3 = RGB, 4 = RGBA.</summary>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern ref byte doom_get_framebuffer(doom_framebuffer_t channels);

        #region Events
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_key_down(doom_key_t key);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_key_up(doom_key_t key);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_button_down(doom_button_t key);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_button_up(doom_button_t key);

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void doom_mouse_move(int delta_x, int delta_y);
        #endregion // Events
    }
}
