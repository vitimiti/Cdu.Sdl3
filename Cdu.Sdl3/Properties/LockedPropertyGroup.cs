using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a locked property group that automatically releases the lock when disposed.
/// </summary>
/// <param name="group">The property group that is locked.</param>
public sealed class LockedPropertyGroup(PropertyGroup group) : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Gets the property group that is locked.
    /// </summary>
    public PropertyGroup Group { get; } = group;

    /// <summary>
    /// Gets a value indicating whether the property group has been unlocked.
    /// </summary>
    internal bool Unlocked { get; private set; } = false;

    /// <summary>
    /// Releases the lock on the property group when disposed.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        try
        {
            Sdl.UnlockProperties(Group.ID);
            Unlocked = true;
        }
        catch
        {
            // Ignore exceptions during unlock
            Unlocked = false;
        }
    }
}
