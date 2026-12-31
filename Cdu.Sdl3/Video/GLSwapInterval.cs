namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the swap interval for an OpenGL context.
/// </summary>
public enum GLSwapInterval
{
    /// <summary>
    /// Adaptive swap interval.
    /// </summary>
    Adaptive = -1,

    /// <summary>
    /// Immediate swap interval.
    /// </summary>
    Immediate,

    /// <summary>
    /// Synchronized swap interval.
    /// </summary>
    Synchronized,
}
