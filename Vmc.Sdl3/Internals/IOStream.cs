using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Vmc.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    public enum IOStatus
    {
        Ready,
        Error,
        Eof,
        NotReady,
        ReadOnly,
        WriteOnly,
    }

    public enum IOWhence
    {
        Set,
        Cur,
        End,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct IOStreamInterface
    {
        public uint Version;
        public delegate* unmanaged[Cdecl]<void*, long> Size;
        public delegate* unmanaged[Cdecl]<void*, long, IOWhence, long> Seek;
        public delegate* unmanaged[Cdecl]<void*, void*, nuint, IOStatus*, nuint> Read;
        public delegate* unmanaged[Cdecl]<void*, void*, nuint, IOStatus*, nuint> Write;
        public delegate* unmanaged[Cdecl]<void*, IOStatus*, sbyte> Flush;
        public delegate* unmanaged[Cdecl]<void*, sbyte> Close;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct IOStream;

    [LibraryImport(DllName, EntryPoint = "SDL_IOFromFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStream* IOFromFile(byte* file, byte* mode);

    public static ReadOnlySpan<byte> PropIOStreamWindowsHandlePointer =>
        "SDL.iostream.windows.handle\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamStdIOFilePointer => "SDL.iostream.stdio.file\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamFileDescriptorNumber =>
        "SDL.iostream.file_descriptor\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamAndroidAAssetPointer =>
        "SDL.iostream.android.aasset\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_IOFromMem")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStream* IOFromMem(void* mem, nuint size);

    public static ReadOnlySpan<byte> PropIOStreamMemoryPointer => "SDL.iostream.memory.base\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamMemorySizeNumber => "SDL.iostream.memory.size\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamMemoryFreeFuncPointer =>
        "SDL.iostream.memory.free\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_IOFromConstMem")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStream* IOFromConstMem(void* mem, nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_IOFromDynamicMem")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStream* IOFromDynamicMem();

    public static ReadOnlySpan<byte> PropIOStreamDynamicMemoryPointer =>
        "SDL.iostream.dynamic.memory\0"u8;
    public static ReadOnlySpan<byte> PropIOStreamDynamicChunkSizeNumber =>
        "SDL.iostream.dynamic.chunksize\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_OpenIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStream* OpenIO(IOStreamInterface* iface, void* userdata);

    [LibraryImport(DllName, EntryPoint = "SDL_CloseIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CloseIO(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_GetIOProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PropertiesID GetIOProperties(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_GetIOStatus")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IOStatus GetIOStatus(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_GetIOSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long GetIOSize(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_SeekIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long SeekIO(IOStream* context, long offset, IOWhence whence);

    [LibraryImport(DllName, EntryPoint = "SDL_TellIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long TellIO(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint ReadIO(IOStream* context, void* ptr, nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint WriteIO(IOStream* context, void* ptr, nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_IOprintf")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint IOprintf(IOStream* context, byte* fmt, byte* arg1);

    [LibraryImport(DllName, EntryPoint = "SDL_FlushIO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool FlushIO(IOStream* context);

    [LibraryImport(DllName, EntryPoint = "SDL_LoadFile_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* LoadFileIO(
        IOStream* src,
        out nuint datasize,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_LoadFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* LoadFile(byte* file, out nuint datasize);

    [LibraryImport(DllName, EntryPoint = "SDL_SaveFile_IO")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SaveFileIO(
        IOStream* dst,
        void* data,
        nuint datasize,
        [MarshalAs(UnmanagedType.I1)] bool closeIO
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SaveFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SaveFile(byte* file, void* data, nuint datasize);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU8")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU8(IOStream* context, out byte value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS8")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS8(IOStream* context, out sbyte value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU16LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU16LE(IOStream* context, out ushort value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS16LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS16LE(IOStream* context, out short value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU16BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU16BE(IOStream* context, out ushort value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS16BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS16BE(IOStream* context, out short value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU32LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU32LE(IOStream* context, out uint value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS32LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS32LE(IOStream* context, out int value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU32BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU32BE(IOStream* context, out uint value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS32BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS32BE(IOStream* context, out int value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU64LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU64LE(IOStream* context, out ulong value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS64LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS64LE(IOStream* context, out long value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadU64BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadU64BE(IOStream* context, out ulong value);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadS64BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadS64BE(IOStream* context, out long value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU8")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU8(IOStream* context, byte value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS8")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS8(IOStream* context, sbyte value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU16LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU16LE(IOStream* context, ushort value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS16LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS16LE(IOStream* context, short value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU16BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU16BE(IOStream* context, ushort value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS16BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS16BE(IOStream* context, short value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU32LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU32LE(IOStream* context, uint value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS32LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS32LE(IOStream* context, int value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU32BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU32BE(IOStream* context, uint value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS32BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS32BE(IOStream* context, int value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU64LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU64LE(IOStream* context, ulong value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS64LE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS64LE(IOStream* context, long value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteU64BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteU64BE(IOStream* context, ulong value);

    [LibraryImport(DllName, EntryPoint = "SDL_WriteS64BE")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteS64BE(IOStream* context, long value);
}
