using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace Vmc.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [LibraryImport(DllName, EntryPoint = "SDL_SetLogPriorities")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UnsafeSetLogPriorities(LogPriority priority);

    [LibraryImport(DllName, EntryPoint = "SDL_SetLogOutputFunction")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UnsafeSetLogOutputFunction(
        delegate* unmanaged[Cdecl]<void*, LogCategory, LogPriority, byte*, void> callback,
        void* userdata
    );

    [LoggerMessage(Message = "[SDL::{Category}] {Message}")]
    public static partial void Log(
        ILogger logger,
        LogLevel level,
        LogCategory category,
        string message
    );

    public enum LogCategory
    {
        Application,
        Error,
        Assert,
        System,
        Audio,
        Video,
        Render,
        Input,
        Test,
        Gpu,
    }

    public enum LogPriority
    {
        Invalid,
        Trace,
        Verbose,
        Debug,
        Info,
        Warn,
        Error,
        Critical,
    }
}
