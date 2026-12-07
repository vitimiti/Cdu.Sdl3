using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.IO;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [StructLayout(LayoutKind.Sequential)]
    public struct StorageInterface
    {
        public uint Version;
        public delegate* unmanaged[Cdecl]<void*, sbyte> Close; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, sbyte> Ready; // sbyte is bool
        public delegate* unmanaged[Cdecl]<
            void*,
            byte*,
            delegate* unmanaged[Cdecl]<void*, byte*, byte*, EnumerationResult>,
            void*,
            sbyte> Enumerate; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, PathInfo*, sbyte> Info; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, void*, ulong, sbyte> ReadFile; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, void*, ulong, sbyte> WriteFile; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, sbyte> MkDir; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, sbyte> Remove; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, byte*, sbyte> Rename; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, byte*, byte*, sbyte> Copy; // sbyte is bool
        public delegate* unmanaged[Cdecl]<void*, ulong> SpaceRemaining;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Storage;

    [LibraryImport(DllName, EntryPoint = "SDL_OpenTitleStorage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Storage* OpenTitleStorage(byte* @override, PropertiesID props);

    [LibraryImport(DllName, EntryPoint = "SDL_OpenUserStorage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Storage* OpenUserStorage(byte* org, byte* app, PropertiesID props);

    [LibraryImport(DllName, EntryPoint = "SDL_OpenFileStorage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Storage* OpenFileStorage(byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_OpenStorage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Storage* OpenStorage(StorageInterface* iface, void* userdata);

    [LibraryImport(DllName, EntryPoint = "SDL_CloseStorage")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CloseStorage(Storage* storage);

    [LibraryImport(DllName, EntryPoint = "SDL_StorageReady")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool StorageReady(Storage* storage);

    [LibraryImport(DllName, EntryPoint = "SDL_GetStorageFileSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetStorageFileSize(Storage* storage, byte* path, out ulong length);

    [LibraryImport(DllName, EntryPoint = "SDL_ReadStorageFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReadStorageFile(
        Storage* storage,
        byte* path,
        void* destination,
        ulong length
    );

    [LibraryImport(DllName, EntryPoint = "SDL_WriteStorageFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WriteStorageFile(
        Storage* storage,
        byte* path,
        void* source,
        ulong length
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CreateStorageDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CreateStorageDirectory(Storage* storage, byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_EnumerateStorageDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool EnumerateStorageDirectory(
        Storage* storage,
        byte* path,
        delegate* unmanaged[Cdecl]<void*, byte*, byte*, EnumerationResult> callback,
        void* userdata
    );

    [LibraryImport(DllName, EntryPoint = "SDL_RemoveStoragePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RemoveStoragePath(Storage* storage, byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_RenameStoragePath")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RenameStoragePath(Storage* storage, byte* oldPath, byte* newPath);

    [LibraryImport(DllName, EntryPoint = "SDL_CopyStorageFile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CopyStorageFile(Storage* storage, byte* oldPath, byte* newPath);

    [LibraryImport(DllName, EntryPoint = "SDL_GetStoragePathInfo")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetStoragePathInfo(Storage* storage, byte* path, out PathInfo info);

    [LibraryImport(DllName, EntryPoint = "SDL_GetStorageSpaceRemaining")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ulong GetStorageSpaceRemaining(Storage* storage);

    [LibraryImport(DllName, EntryPoint = "SDL_GlobStorageDirectory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte** GlobStorageDirectory(
        Storage* storage,
        byte* path,
        byte* pattern,
        GlobFlags flags,
        out int count
    );
}
