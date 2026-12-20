using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents a locked surface that automatically releases the lock when disposed.
/// </summary>
/// <param name="surface">The surface that is locked.</param>
public sealed class LockedSurface(Surface surface) : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Gets the surface that is locked.
    /// </summary>
    public Surface Surface { get; } = surface;

    /// <summary>
    /// Gets a value indicating whether the surface has been unlocked.
    /// </summary>
    internal bool Unlocked { get; private set; } = false;

    /// <summary>
    /// Releases the lock on the surface when disposed.
    /// </summary>
    public unsafe void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.UnlockSurface(Surface.Handle);
        Unlocked = true;
    }
}
