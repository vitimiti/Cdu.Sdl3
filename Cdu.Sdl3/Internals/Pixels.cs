using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Color
    {
        public byte R;
        public byte G;
        public byte B;
        public byte A;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct FColor
    {
        public float R;
        public float G;
        public float B;
        public float A;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Palette
    {
        public int NColors;
        public Color* Colors;
        public uint Version;
        public int RefCount;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PixelFormatDetails
    {
        public PixelFormat Format;
        public byte BitsPerPixel;
        public byte BytesPerPixel;
        private fixed byte _padding[2];
        public uint RMask;
        public uint GMask;
        public uint BMask;
        public uint AMask;
        public byte RBits;
        public byte GBits;
        public byte BBits;
        public byte ABits;
        public byte RShift;
        public byte GShift;
        public byte BShift;
        public byte AShift;
    }

    [LibraryImport(DllName, EntryPoint = "SDL_GetPixelFormatName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetPixelFormatName(PixelFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_GetMasksForPixelFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetMasksForPixelFormat(
        PixelFormat format,
        out int bpp,
        out uint rMask,
        out uint gMask,
        out uint bMask,
        out uint aMask
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetPixelFormatForMasks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelFormat GetPixelFormatForMasks(
        int bpp,
        uint rMask,
        uint gMask,
        uint bMask,
        uint aMask
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetPixelFormatDetails")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelFormatDetails* GetPixelFormatDetails(PixelFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_CreatePalette")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Palette* CreatePalette(int nColors);

    [LibraryImport(DllName, EntryPoint = "SDL_SetPaletteColors")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetPaletteColors(
        Palette* palette,
        Color* colors,
        int firstColor,
        int nColors
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DestroyPalette")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyPalette(Palette* palette);

    [LibraryImport(DllName, EntryPoint = "SDL_MapRGB")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelValue MapRgb(
        PixelFormatDetails* format,
        Palette* palette,
        byte r,
        byte g,
        byte b
    );

    [LibraryImport(DllName, EntryPoint = "SDL_MapRGBA")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelValue MapRgba(
        PixelFormatDetails* format,
        Palette* palette,
        byte r,
        byte g,
        byte b,
        byte a
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetRGB")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GetRgb(
        PixelValue pixel,
        PixelFormatDetails* format,
        Palette* palette,
        out byte r,
        out byte g,
        out byte b
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetRGBA")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GetRgba(
        PixelValue pixel,
        PixelFormatDetails* format,
        Palette* palette,
        out byte r,
        out byte g,
        out byte b,
        out byte a
    );
}
