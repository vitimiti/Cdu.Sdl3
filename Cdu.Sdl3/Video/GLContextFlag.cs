namespace Cdu.Sdl3.Video;

/// <summary>
/// Flags for creating an OpenGL context.
/// </summary>
[Flags]
public enum GLContextFlag : uint
{
    /// <summary>
    /// Debug context flag.
    /// </summary>
    Debug = 0x0001,

    /// <summary>
    /// Forward compatible context flag.
    /// </summary>
    ForwardCompatible = 0x0002,

    /// <summary>
    /// Robust access context flag.
    /// </summary>
    RobustAccess = 0x0004,

    /// <summary>
    /// Reset isolation context flag.
    /// </summary>
    ResetIsolation = 0x0008,
}
