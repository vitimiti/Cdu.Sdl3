using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.IO;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_GetBasePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetBasePath();

    [LibraryImport(DllName, EntryPoint = "SDL_GetPrefPath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetPrefPath(byte* org, byte* app);

    [LibraryImport(DllName, EntryPoint = "SDL_GetUserFolder")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetUserFolder(Folder folder);

    [StructLayout(LayoutKind.Sequential)]
    public struct PathInfo
    {
        public PathType Type;
        public ulong Size;
        public Time CreateTime;
        public Time ModifyTime;
        public Time AccessTime;
    }

    [Flags]
    public enum GlobFlags : uint
    {
        None = 0U,
        CaseInsenitive = 1U << 0,
    }

    [LibraryImport(DllName, EntryPoint = "SDL_CreateDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CreateDirectory(byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_EnumerateDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool EnumerateDirectory(
        byte* path,
        delegate* unmanaged[Cdecl]<void*, byte*, byte*, EnumerationResult> callback,
        void* userData
    );

    [LibraryImport(DllName, EntryPoint = "SDL_RemovePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RemovePath(byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_RenamePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RenamePath(byte* oldPath, byte* newPath);

    [LibraryImport(DllName, EntryPoint = "SDL_CopyFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CopyFile(byte* oldPath, byte* newPath);

    [LibraryImport(DllName, EntryPoint = "SDL_GetPathInfo")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetPathInfo(byte* path, out PathInfo info);

    [LibraryImport(DllName, EntryPoint = "SDL_GlobDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte** GlobDirectory(
        byte* path,
        byte* pattern,
        GlobFlags flags,
        out int count
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetCurrentDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetCurrentDirectory();
}
