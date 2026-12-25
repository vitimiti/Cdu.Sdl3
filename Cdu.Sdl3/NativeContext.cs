using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3;

/// <summary>
/// Represents the native context for the SDL application, managing the initialization and cleanup of SDL subsystems.
/// </summary>
/// <remarks>
/// This class implements <see cref="IDisposable"/>.
/// </remarks>
public sealed class NativeContext : IDisposable
{
    private readonly GCHandle _loggerHandle;

    private bool _disposed;

    /// <summary>
    /// Creates a new instance of the native context with the specified logger.
    /// </summary>
    /// <param name="loggerHandle">The <see cref="GCHandle"/> for the logger instance.</param>
    internal NativeContext(GCHandle loggerHandle)
    {
        _loggerHandle = loggerHandle;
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
            if ((int)Sdl.WasInit(flag) != 0)
            {
                Sdl.QuitSubSystem(flag);
            }
        }

        Sdl.Quit();
        if (_loggerHandle.IsAllocated)
        {
            _loggerHandle.Free();
        }
        Sdl.SetLogOutputFunction(null, null);
    }
}
