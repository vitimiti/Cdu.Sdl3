using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Internals;

internal static partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_ComposeCustomBlendMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial BlendModes ComposeCustomBlendMode(
        BlendFactor srcColorFactor,
        BlendFactor dstColorFactor,
        BlendOperation colorOperation,
        BlendFactor srcAlphaFactor,
        BlendFactor dstAlphaFactor,
        BlendOperation alphaOperation
    );
}
