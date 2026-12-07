using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;
using Microsoft.Extensions.Logging;

namespace Cdu.Sdl3;

/// <summary>
/// Represents the native context for the SDL application, managing the initialization and cleanup of SDL subsystems.
/// </summary>
/// <remarks>
/// This class implements <see cref="IDisposable"/>.
/// </remarks>
public sealed class NativeContext : IDisposable
{
    private readonly ILogger? _logger;
    private readonly GCHandle _loggerHandle;

    private bool _disposed;

    /// <summary>
    /// Creates a new instance of the native context with the specified logger.
    /// </summary>
    /// <param name="logger">The logger instance to be used by the native context, or <see langword="null"/> if no logger is provided.</param>
    /// <param name="loggerHandle">The <see cref="GCHandle"/> for the logger instance.</param>
    internal unsafe NativeContext(ILogger? logger, GCHandle loggerHandle)
    {
        _logger = logger;
        _loggerHandle = loggerHandle;
        Sdl.UnsafeSetMainReady();
        if (_logger is not null && _loggerHandle.IsAllocated)
        {
            Sdl.UnsafeSetLogOutputFunction(
                &LoggerCallbackHandler,
                (void*)GCHandle.ToIntPtr(_loggerHandle)
            );
        }
    }

    /// <summary>
    /// Disposes the native context, cleaning up all initialized SDL subsystems and quitting SDL.
    /// </summary>
    public unsafe void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (var flag in Enum.GetValues<Sdl.InitFlags>())
        {
            if ((int)Sdl.UnsafeWasInit(flag) != 0)
            {
                Sdl.UnsafeQuitSubSystem(flag);
            }
        }

        Sdl.UnsafeQuit();
        if (_loggerHandle.IsAllocated)
        {
            _loggerHandle.Free();
        }
        Sdl.UnsafeSetLogOutputFunction(null, null);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void LoggerCallbackHandler(
        void* userdata,
        Sdl.LogCategory category,
        Sdl.LogPriority priority,
        byte* message
    )
    {
        if (userdata is null)
        {
            return;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not ILogger logger)
        {
            return;
        }

        var messageString = Marshal.PtrToStringUTF8((nint)message);
        if (messageString is not null)
        {
            Sdl.Log(
                logger,
                priority switch
                {
                    Sdl.LogPriority.Debug => LogLevel.Debug,
                    Sdl.LogPriority.Info => LogLevel.Information,
                    Sdl.LogPriority.Warn => LogLevel.Warning,
                    Sdl.LogPriority.Error => LogLevel.Error,
                    Sdl.LogPriority.Critical => LogLevel.Critical,
                    _ => LogLevel.None,
                },
                category,
                messageString
            );
        }
    }
}
