namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents an OpenGL profile.
/// </summary>
public enum GLProfile : uint
{
    /// <summary>
    /// Core profile.
    /// </summary>
    Core = 0x0001,

    /// <summary>
    /// Compatibility profile.
    /// </summary>
    Compatibility = 0x0002,

    /// <summary>
    /// OpenGL ES profile.
    /// </summary>
    ES = 0x0004,
}
