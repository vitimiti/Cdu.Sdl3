using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_SetClipboardText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetClipboardText(byte* text);

    [LibraryImport(DllName, EntryPoint = "SDL_GetClipboardText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetClipboardText();

    [LibraryImport(DllName, EntryPoint = "SDL_HasClipboardText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool HasClipboardText();

    [LibraryImport(DllName, EntryPoint = "SDL_SetPrimarySelectionText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetPrimarySelectionText(byte* text);

    [LibraryImport(DllName, EntryPoint = "SDL_GetPrimarySelectionText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetPrimarySelectionText();

    [LibraryImport(DllName, EntryPoint = "SDL_HasPrimarySelectionText")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool HasPrimarySelectionText();

    [LibraryImport(DllName, EntryPoint = "SDL_SetClipboardData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetClipboardData(
        delegate* unmanaged[Cdecl]<void*, byte*, nuint*, void*> callback,
        delegate* unmanaged[Cdecl]<void*, void> cleanup,
        void* userdata,
        byte** mimeTypes,
        nuint numMimeTypes
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ClearClipboardData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ClearClipboardData();

    [LibraryImport(DllName, EntryPoint = "SDL_GetClipboardData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetClipboardData(byte* mimeType, out nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_HasClipboardData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool HasClipboardData(byte* mimeType);

    [LibraryImport(DllName, EntryPoint = "SDL_GetClipboardMimeTypes")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte** GetClipboardMimeTypes(out nuint numMimeTypes);
}
