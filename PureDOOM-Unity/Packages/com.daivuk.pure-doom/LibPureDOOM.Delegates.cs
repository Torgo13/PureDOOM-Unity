#nullable enable
using System;
using System.Runtime.InteropServices;

namespace TCGE
{
    public static partial class LibPureDOOM
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void doom_print_delegate(IntPtr str);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate IntPtr doom_malloc_delegate(int size);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void doom_free_delegate(IntPtr ptr);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate IntPtr doom_open_delegate(IntPtr filename, IntPtr mode);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void doom_close_delegate(IntPtr handle);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int doom_read_delegate(IntPtr handle, IntPtr buf, int count);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int doom_write_delegate(IntPtr handle, IntPtr buf, int count);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int doom_seek_delegate(IntPtr handle, int offset, doom_seek_t origin);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int doom_tell_delegate(IntPtr handle);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int doom_eof_delegate(IntPtr handle);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void doom_gettime_delegate(ref int sec, ref int usec);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void doom_exit_delegate(int code);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate ref byte doom_getenv_delegate(IntPtr var);

        public static readonly doom_print_delegate doom_print_cb = doom_print_fn;
        public static readonly doom_malloc_delegate doom_malloc_cb = doom_malloc_fn;
        public static readonly doom_free_delegate doom_free_cb = doom_free_fn;
        public static readonly doom_open_delegate doom_open_cb = doom_open_fn;
        public static readonly doom_close_delegate doom_close_cb = doom_close_fn;
        public static readonly doom_read_delegate doom_read_cb = doom_read_fn;
        public static readonly doom_write_delegate doom_write_cb = doom_write_fn;
        public static readonly doom_seek_delegate doom_seek_cb = doom_seek_fn;
        public static readonly doom_tell_delegate doom_tell_cb = doom_tell_fn;
        public static readonly doom_eof_delegate doom_eof_cb = doom_eof_fn;
        public static readonly doom_gettime_delegate doom_gettime_cb = doom_gettime_fn;
        public static readonly doom_exit_delegate doom_exit_cb = doom_exit_fn;
        public static readonly doom_getenv_delegate doom_getenv_cb = doom_getenv_fn;
    }
}
