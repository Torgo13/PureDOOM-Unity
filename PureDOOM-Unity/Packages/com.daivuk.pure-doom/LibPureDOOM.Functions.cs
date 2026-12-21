#nullable enable
using System.Runtime.InteropServices;
using UnityEngine;

namespace TCGE
{
    public static partial class LibPureDOOM
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            filePosition = 0;

            doom_set_print(Marshal.GetFunctionPointerForDelegate(doom_print_cb));
            doom_set_malloc(Marshal.GetFunctionPointerForDelegate(doom_malloc_cb), Marshal.GetFunctionPointerForDelegate(doom_free_cb));
            doom_set_file_io(
                Marshal.GetFunctionPointerForDelegate(doom_open_cb),
                Marshal.GetFunctionPointerForDelegate(doom_close_cb),
                Marshal.GetFunctionPointerForDelegate(doom_read_cb),
                Marshal.GetFunctionPointerForDelegate(doom_write_cb),
                Marshal.GetFunctionPointerForDelegate(doom_seek_cb),
                Marshal.GetFunctionPointerForDelegate(doom_tell_cb),
                Marshal.GetFunctionPointerForDelegate(doom_eof_cb));
            doom_set_gettime(Marshal.GetFunctionPointerForDelegate(doom_gettime_cb));
            doom_set_exit(Marshal.GetFunctionPointerForDelegate(doom_exit_cb));
            doom_set_getenv(Marshal.GetFunctionPointerForDelegate(doom_getenv_cb));
        }
    }
}
