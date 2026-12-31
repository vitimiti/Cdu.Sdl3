namespace Cdu.Sdl3.Video;

/// <summary>
/// Flags for OpenGL context reset notifications.
/// </summary>
public enum GLContextResetNotification : uint
{
    /// <summary>
    /// No reset notification.
    /// </summary>
    None = 0x0000,

    /// <summary>
    /// Lose context reset notification.
    /// </summary>
    LoseContext = 0x0001,
}
