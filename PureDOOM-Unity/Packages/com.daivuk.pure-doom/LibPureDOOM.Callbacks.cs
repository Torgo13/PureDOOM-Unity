#nullable enable
using System;
using System.Runtime.InteropServices;

#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    public static partial class LibPureDOOM
    {
        /// <summary>Keep track of the current <see langword="byte"/> offset.</summary>
        static int filePosition;

        [AOT.MonoPInvokeCallback(typeof(doom_print_delegate))]
        public static void doom_print_fn(IntPtr str) => doom_print_fn(Marshal.PtrToStringAnsi(str));

        /// <summary>Log only when the scripting define symbol DEBUG is set.</summary>
        /// <remarks><see cref="System.Diagnostics.ConditionalAttribute"/> cannot be placed on <see langword="extern"/> functions.</remarks>
        [System.Diagnostics.Conditional("DEBUG")]
        public static void doom_print_fn(string str) => UnityEngine.Debug.Log(str);

        [AOT.MonoPInvokeCallback(typeof(doom_malloc_delegate))]
        public static IntPtr doom_malloc_fn(int size) => Marshal.AllocHGlobal(size);

        [AOT.MonoPInvokeCallback(typeof(doom_free_delegate))]
        public static void doom_free_fn(IntPtr ptr) => Marshal.FreeHGlobal(ptr);

        [AOT.MonoPInvokeCallback(typeof(doom_open_delegate))]
        public static IntPtr doom_open_fn(IntPtr filename, IntPtr mode)
        {
            string file = Marshal.PtrToStringAnsi(filename);
            if (file.Contains(PureDOOM.WadName, StringComparison.OrdinalIgnoreCase))
            {
                doom_print_fn(file);
                return PureDOOM.Wad;
            }

            return IntPtr.Zero;
        }

        [AOT.MonoPInvokeCallback(typeof(doom_close_delegate))]
        public static void doom_close_fn(IntPtr handle)
        {
        }

        /// <summary>
        /// <see href="https://en.cppreference.com/c/io/fread"/>
        /// Reads up to <paramref name="count"/> bytes into the array <paramref name="buf"/>
        /// from the given input stream <paramref name="handle"/>
        /// as if by calling fgetc size times for each object, and storing the results,
        /// in the order obtained, into the successive positions of <paramref name="buf"/>, which is
        /// reinterpreted as an array of <see langword="byte"/>. The file position indicator
        /// for the stream is advanced by the number of characters read.
        /// </summary>
        /// <param name="handle">The stream to read.</param>
        /// <param name="buf">Pointer to the array where the read objects are stored.</param>
        /// <param name="count">The number of bytes to be read.</param>
        /// <returns>Number of objects read successfully, which may be less than <paramref name="count"/>
        /// if an error or end-of-file condition occurs.</returns>
        [AOT.MonoPInvokeCallback(typeof(doom_read_delegate))]
        public static int doom_read_fn(IntPtr handle, IntPtr buf, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int pos = filePosition + i;

                // Reached the end of the file
                if (pos >= PureDOOM.WadLength)
                {
                    filePosition += i;
                    return i;
                }

                Marshal.WriteByte(buf, i, Marshal.ReadByte(handle, pos));
            }

            filePosition += count;
            return count;
        }

        [AOT.MonoPInvokeCallback(typeof(doom_write_delegate))]
        public static int doom_write_fn(IntPtr handle, IntPtr buf, int count) => -1;

        [AOT.MonoPInvokeCallback(typeof(doom_seek_delegate))]
        public static int doom_seek_fn(IntPtr handle, int offset, doom_seek_t origin)
        {
            int pos = origin switch
            {
                doom_seek_t.DOOM_SEEK_CUR => filePosition + offset,
                doom_seek_t.DOOM_SEEK_END => PureDOOM.WadLength - offset,
                _ => offset,
            };

            if (pos < 0 || pos >= PureDOOM.WadLength)
                return -1;

            filePosition = pos;
            return 0;
        }

        [AOT.MonoPInvokeCallback(typeof(doom_tell_delegate))]
        public static int doom_tell_fn(IntPtr handle) => -1;

        [AOT.MonoPInvokeCallback(typeof(doom_eof_delegate))]
        public static int doom_eof_fn(IntPtr handle) => -1;

        [AOT.MonoPInvokeCallback(typeof(doom_gettime_delegate))]
        public static void doom_gettime_fn(ref int sec, ref int usec)
        {
            double time = UnityEngine.Time.timeAsDouble;
            sec = (int)time;
            usec = (int)(time * (1000 * 1000));
        }

        [AOT.MonoPInvokeCallback(typeof(doom_exit_delegate))]
        public static void doom_exit_fn(int code)
        {
            doom_print_fn($"Exit code: {code}");
            UnityEngine.Application.Quit(code);
        }

        [AOT.MonoPInvokeCallback(typeof(doom_getenv_delegate))]
        public static ref byte doom_getenv_fn(IntPtr var)
        {
#if DEBUG
            string env = Marshal.PtrToStringAnsi(var);
            if (env.Equals("HOME", StringComparison.Ordinal))
            {
                doom_print_fn("HOME");
            }
            else if (env.Equals("DOOMWADDIR", StringComparison.Ordinal))
            {
                doom_print_fn("DOOMWADDIR");
            }
#endif // DEBUG

            return ref PureDOOM.Dir.AsSpan()[0];
        }
    }
}
