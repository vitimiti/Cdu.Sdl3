namespace Cdu.Sdl3.Video;

/// <summary>
/// Defines the various modes that a surface can have.
/// </summary>
[Flags]
public enum SurfaceModes : uint
{
    /// <summary>
    /// No special surface mode.
    /// </summary>
    None = 0,

    /// <summary>
    /// The surface has preallocated memory.
    /// </summary>
    Preallocated = 0x0000_0001U,

    /// <summary>
    /// The surface requires locking before access.
    /// </summary>
    LockNeeded = 0x0000_0002U,

    /// <summary>
    /// The surface is currently locked.
    /// </summary>
    Locked = 0x0000_0004U,

    /// <summary>
    /// The surface is aligned for SIMD operations.
    /// </summary>
    SimdAligned = 0x0000_0008U,
}
