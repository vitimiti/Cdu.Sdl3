using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Utilities;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Surface
    {
        public SurfaceModes Flags;
        public PixelFormat Format;
        public int Width;
        public int Height;
        public int Pitch;
        public void* Pixels;
        public int RefCount;
        private readonly void* _reserved;
    }

    [LibraryImport(DllName, EntryPoint = "SDL_CreateSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* CreateSurface(int width, int height, PixelFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_CreateSurfaceFrom")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* CreateSurfaceFrom(
        int width,
        int height,
        PixelFormat format,
        void* pixels,
        int pitch
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DestroySurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroySurface(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PropertiesID GetSurfaceProperties(Surface* surface);

    public static ReadOnlySpan<byte> PropSurfaceSdrWhitePointFloat =>
        "SDL.surface.SDR_white_point\0"u8;
    public static ReadOnlySpan<byte> PropSurfaceHdrHeadroomFloat => "SDL.surface.HDR_headroom\0"u8;
    public static ReadOnlySpan<byte> PropSurfaceTonemapOperatorString => "SDL.surface.tonemap\0"u8;
    public static ReadOnlySpan<byte> PropSurfaceHotspotXNumber => "SDL.surface.hotspot.x\0"u8;
    public static ReadOnlySpan<byte> PropSurfaceHotspotYNumber => "SDL.surface.hotspot.y\0"u8;
    public static ReadOnlySpan<byte> PropSurfaceRotationFloat => "SDL.surface.rotation\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceColorspace")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceColorspace(Surface* surface, Colorspace colorspace);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceColorspace")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Colorspace GetSurfaceColorspace(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_CreateSurfacePalette")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Palette* CreateSurfacePalette(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfacePalette")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfacePalette(Surface* surface, Palette* palette);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfacePalette")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Palette* GetSurfacePalette(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_AddSurfaceAlternateImage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool AddSurfaceAlternateImage(Surface* surface, Surface* image);

    [LibraryImport(DllName, EntryPoint = "SDL_SurfaceHasAlternateImages")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SurfaceHasAlternateImages(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceImages")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface** GetSurfaceImages(Surface* surface, out int count);

    [LibraryImport(DllName, EntryPoint = "SDL_RemoveSurfaceAlternateImages")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void RemoveSurfaceAlternateImages(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_LockSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool LockSurface(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_UnlockSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UnlockSurface(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_LoadSurface_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadSurfaceIO(
        IOStream* src,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_LoadSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadSurface(byte* file);

    [LibraryImport(DllName, EntryPoint = "SDL_LoadBMP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadBmpIO(
        IOStream* src,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_LoadBMP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadBmp(byte* file);

    [LibraryImport(DllName, EntryPoint = "SDL_SaveBMP_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SaveBmpIO(
        Surface* surface,
        IOStream* dst,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SaveBMP")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SaveBmp(Surface* surface, byte* file);

    [LibraryImport(DllName, EntryPoint = "SDL_LoadPNG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadPngIO(
        IOStream* src,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_LoadPNG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* LoadPng(byte* file);

    [LibraryImport(DllName, EntryPoint = "SDL_SavePNG_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SavePngIO(
        Surface* surface,
        IOStream* dst,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SavePNG")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SavePng(Surface* surface, byte* file);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceRLE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceRle(
        Surface* surface,
        [MarshalAs(UnmanagedType.I1)] bool enabled
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SurfaceHasRLE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SurfaceHasRle(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceColorKey")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceColorKey(
        Surface* surface,
        [MarshalAs(UnmanagedType.I1)] bool enabled,
        PixelValue key
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SurfaceHasColorKey")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SurfaceHasColorKey(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceColorKey")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetSurfaceColorKey(Surface* surface, out PixelValue key);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceColorMod")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceColorMod(Surface* surface, byte r, byte g, byte b);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceColorMod")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetSurfaceColorMod(
        Surface* surface,
        out byte r,
        out byte g,
        out byte b
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceAlphaMod")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceAlphaMod(Surface* surface, byte alpha);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceAlphaMod")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetSurfaceAlphaMod(Surface* surface, out byte alpha);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceBlendMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceBlendMode(Surface* surface, BlendModes blendMode);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceBlendMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetSurfaceBlendMode(Surface* surface, out BlendModes blendMode);

    [LibraryImport(DllName, EntryPoint = "SDL_SetSurfaceClipRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetSurfaceClipRect(Surface* surface, Rect* rect);

    [LibraryImport(DllName, EntryPoint = "SDL_GetSurfaceClipRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetSurfaceClipRect(Surface* surface, out Rect rect);

    [LibraryImport(DllName, EntryPoint = "SDL_FlipSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool FlipSurface(Surface* surface, FlipMode flip);

    [LibraryImport(DllName, EntryPoint = "SDL_RotateSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RotateSurface(Surface* surface, float angle);

    [LibraryImport(DllName, EntryPoint = "SDL_DuplicateSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* DuplicateSurface(Surface* surface);

    [LibraryImport(DllName, EntryPoint = "SDL_ScaleSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ScaleSurface(
        Surface* surface,
        int width,
        int height,
        ScaleMode scaleMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ConvertSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* ConvertSurface(Surface* surface, PixelFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_ConvertSurfaceAndColorspace")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* ConvertSurfaceAndColorspace(
        Surface* surface,
        PixelFormat format,
        Palette* palette,
        Colorspace colorspace,
        PropertiesID props
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ConvertPixels")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ConvertPixels(
        int width,
        int height,
        PixelFormat srcFormat,
        void* src,
        int srcPitch,
        PixelFormat dstFormat,
        void* dst,
        int dstPitch
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ConvertPixelsAndColorspace")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ConvertPixelsAndColorspace(
        int width,
        int height,
        PixelFormat srcFormat,
        Colorspace srcColorspace,
        PropertiesID srcProperties,
        void* src,
        int srcPitch,
        PixelFormat dstFormat,
        Colorspace dstColorspace,
        PropertiesID dstProperties,
        void* dst,
        int dstPitch
    );

    [LibraryImport(DllName, EntryPoint = "SDL_PremultiplyAlpha")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool PremultiplyAlpha(
        int width,
        int height,
        PixelFormat srcFormat,
        void* src,
        int srcPitch,
        PixelFormat dstFormat,
        void* dst,
        int dstPitch,
        [MarshalAs(UnmanagedType.I1)] bool linear
    );

    [LibraryImport(DllName, EntryPoint = "SDL_PremultiplySurfaceAlpha")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool PremultiplySurfaceAlpha(
        Surface* surface,
        [MarshalAs(UnmanagedType.I1)] bool linear
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ClearSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ClearSurface(Surface* surface, float r, float g, float b, float a);

    [LibraryImport(DllName, EntryPoint = "SDL_FillSurfaceRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool FillSurfaceRect(Surface* surface, Rect* rect, PixelValue color);

    [LibraryImport(DllName, EntryPoint = "SDL_FillSurfaceRects")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool FillSurfaceRects(
        Surface* surface,
        Rect* rects,
        int count,
        PixelValue color
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurface(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurfaceUnchecked")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurfaceUnchecked(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurfaceScaled")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurfaceScaled(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect,
        ScaleMode scaleMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurfaceScaledUnchecked")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurfaceScaledUnchecked(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect,
        ScaleMode scaleMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_StretchSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool StretchSurface(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect,
        ScaleMode scaleMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurfaceTiled")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurfaceTiled(
        Surface* src,
        Rect* srcRect,
        Surface* dst,
        Rect* dstRect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurfaceTiledWithScale")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurfaceTiledWithScale(
        Surface* src,
        Rect* srcRect,
        float scale,
        ScaleMode scaleMode,
        Surface* dst,
        Rect* dstRect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitSurface9Grid")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool BlitSurface9Grid(
        Surface* src,
        Rect* srcRect,
        int leftWidth,
        int rightWidth,
        int topHeight,
        int bottomHeight,
        ScaleMode scaleMode,
        Surface* dst,
        Rect* dstRect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_MapSurfaceRGB")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelValue MapSurfaceRgb(Surface* surface, byte r, byte g, byte b);

    [LibraryImport(DllName, EntryPoint = "SDL_MapSurfaceRGBA")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelValue MapSurfaceRgba(
        Surface* surface,
        byte r,
        byte g,
        byte b,
        byte a
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ReadSurfacePixel")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadSurfacePixel(
        Surface* surface,
        int x,
        int y,
        out byte r,
        out byte g,
        out byte b,
        out byte a
    );

    [LibraryImport(DllName, EntryPoint = "SDL_WriteSurfacePixel")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteSurfacePixel(
        Surface* surface,
        int x,
        int y,
        byte r,
        byte g,
        byte b,
        byte a
    );
}
