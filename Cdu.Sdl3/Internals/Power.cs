using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Internals;

internal static partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_GetPowerInfo")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PowerState GetPowerInfo(out int seconds, out int percent);
}
