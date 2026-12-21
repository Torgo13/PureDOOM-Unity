#nullable enable
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using Unity.Collections;
using IntPtr = System.IntPtr;

namespace TCGE
{
    public struct Color24
    {
        public byte r;
        public byte g;
        public byte b;

        public static explicit operator Color24(Color32 c32) => new Color24 { r = c32.r, g = c32.g, b = c32.b };
        public static implicit operator Color32(Color24 c24) => new Color32(c24.r, c24.g, c24.b, byte.MaxValue);
    }

    public class PureDOOM : MonoBehaviour
    {
        #region Public Fields
        [SerializeField] private RawImage rawImage = null!;
        [SerializeField] private TextAsset wad = null!;

        /// <summary>Cannot be changed after initialisation.</summary>
        [SerializeField] private bool darken;

        /// <summary>Use negative values to invert the axis.</summary>
        public Vector2 MouseSensitivity = new Vector2(2.5f, 2.5f);
        #endregion // Public Fields

        #region Private Fields
        /// <summary>Call <see cref="Texture2D.Apply()"/> to update the GPU copy
        /// with the contents of <see cref="screenBufferBytes"/>.</summary>
        private Texture2D screenBuffer = null!;

        private NativeArray<byte> screenBufferBytes;
        #endregion // Private Fields

        #region Static
        /// <summary><see langword="null"/>-terminated copy of <see cref="wad"/>.</summary>
        public static IntPtr Wad { get; private set; }

        /// <summary>Not including the <see langword="null"/> terminator.</summary>
        public static int WadLength { get; private set; }

        /// <summary>Name of the wad file, not including the path or extension.</summary>
        public static string WadName { get; private set; } = string.Empty;

        public static NativeArray<byte> Dir { get; private set; }
        #endregion // Static

        #region Constants
        const int width = 320;
        const int height = 200;

        /// <summary>Darken background when menu is open, making it more readable.</summary>
        /// <remarks>This uses a bit more CPU and redraws the HUD every frame.</remarks>
        const int DOOM_FLAG_MENU_DARKEN_BG = 8;

        const doom_framebuffer_t framebuffer = doom_framebuffer_t.RGB;
        #endregion // Constants

        #region MonoBehaviour
#if UNITY_EDITOR
        protected void OnValidate()
        {
            UnityEngine.Assertions.Assert.IsNotNull(rawImage, "Assign a RawImage. Ensure the Y scale is -1.");
            UnityEngine.Assertions.Assert.IsNotNull(wad, "Assign a WAD with the .bytes extension.");
        }
#endif // UNITY_EDITOR

        protected void Start()
        {
            Time.fixedDeltaTime = 1f / 35;

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            if (Wad == IntPtr.Zero)
            {
                WadName = wad.name;
                byte[] bytes = wad.bytes;
                WadLength = bytes.Length;
                Wad = Marshal.AllocHGlobal(1 + bytes.Length);
                Marshal.WriteByte(Wad, bytes.Length, (byte)'\0');
                Marshal.Copy(bytes, startIndex: 0, Wad, bytes.Length);
            }

            if (!Dir.IsCreated)
            {
                Dir = new NativeArray<byte>(2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory)
                {
                    [0] = (byte)'.',
                    [1] = (byte)'\0',
                };
            }

            screenBuffer = new Texture2D(width, height, TextureFormat.RGB24,
                mipChain: false, linear: false, createUninitialized: true)
            {
                filterMode = FilterMode.Point,
            };

            rawImage.texture = screenBuffer;
            screenBufferBytes = screenBuffer.GetRawTextureData<Color24>().Reinterpret<byte>(sizeof(byte));

            // Change default bindings to modern mapping
            LibPureDOOM.doom_set_default_int("key_up", doom_key_t.DOOM_KEY_W);
            LibPureDOOM.doom_set_default_int("key_down", doom_key_t.DOOM_KEY_S);
            LibPureDOOM.doom_set_default_int("key_strafeleft", doom_key_t.DOOM_KEY_A);
            LibPureDOOM.doom_set_default_int("key_straferight", doom_key_t.DOOM_KEY_D);
            LibPureDOOM.doom_set_default_int("key_use", doom_key_t.DOOM_KEY_E);
            LibPureDOOM.doom_set_default_int("mouse_move", 0); // Mouse will not move forward

            // Remove border
            LibPureDOOM.doom_set_default_int("screenblocks", 10);

            string[] argv = new string[] { string.Empty, };
            LibPureDOOM.doom_init(argv, flags: darken ? DOOM_FLAG_MENU_DARKEN_BG : 0);
        }

        protected void OnDestroy()
        {
            if (Wad != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(Wad);
            }

            if (Dir.IsCreated)
            {
                Dir.Dispose();
            }
        }

        /// <summary>Read every <see cref="Input"/> each frame.</summary>
        protected void Update()
        {
            Vector2 mousePositionDelta = (Vector2)Input.mousePositionDelta * MouseSensitivity;
            var mousePositionDeltaInt = new Vector2Int((int)mousePositionDelta.x, -(int)mousePositionDelta.y);
            if (mousePositionDeltaInt != default)
            {
                LibPureDOOM.doom_mouse_move(mousePositionDeltaInt.x, mousePositionDeltaInt.y);
            }

            for (var m = KeyCode.Mouse0; m <= KeyCode.Mouse2; m++)
            {
                if (Input.GetKeyDown(m))
                {
                    LibPureDOOM.doom_button_down(PureDOOMInput.KeyCodeToDoomButton(m));
                }
                else if (Input.GetKeyUp(m))
                {
                    LibPureDOOM.doom_button_up(PureDOOMInput.KeyCodeToDoomButton(m));
                }
            }

            foreach (var key in PureDOOMInput.Keys)
            {
                doom_key_t doomKey = PureDOOMInput.KeyCodeToDoomKey(key);
                if (doomKey != doom_key_t.DOOM_KEY_UNKNOWN)
                {
                    if (Input.GetKeyDown(key))
                    {
                        LibPureDOOM.doom_key_down(doomKey);
                    }
                    else if (Input.GetKeyUp(key))
                    {
                        LibPureDOOM.doom_key_up(doomKey);
                    }
                }
            }
        }

        /// <summary>Render at a fixed 35 fps.</summary>
        protected void FixedUpdate()
        {
            LibPureDOOM.doom_force_update();

            // Copy framebuffer to rawImage
            MemoryMarshal.CreateReadOnlySpan(ref LibPureDOOM.doom_get_framebuffer(framebuffer),
                width * height * (int)framebuffer).CopyTo(screenBufferBytes);

            screenBuffer.Apply();
        }
        #endregion // MonoBehaviour
    }
}
