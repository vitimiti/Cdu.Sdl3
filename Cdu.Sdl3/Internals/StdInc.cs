using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_malloc")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* Malloc(nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_free")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void Free(void* ptr);

    public static void InitInterface(IOStreamInterface* iface)
    {
        ZeroP(iface);
        iface->Version = (uint)sizeof(IOStreamInterface);
    }

    public static void InitInterface(StorageInterface* iface)
    {
        ZeroP(iface);
        iface->Version = (uint)sizeof(StorageInterface);
    }

    public static uint FourCC(char a, char b, char c, char d) =>
        (uint)(a | b << 8 | c << 16 | d << 24);

    public readonly record struct Time(long Value)
    {
        public static implicit operator long(Time time) => time.Value;

        public static implicit operator Time(long value) => new(value);
    }

    [LibraryImport(DllName, EntryPoint = "SDL_memset")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial void MemSet(void* dst, int c, nuint len);

    private static void ZeroP<T>(T* ptr)
        where T : unmanaged => MemSet(ptr, 0, (nuint)sizeof(T));
}
