namespace Cdu.Sdl3.Video;

/// <summary>
/// Specifies the scale mode for rendering.
/// </summary>
public enum ScaleMode
{
    /// <summary>
    /// An invalid scale mode.
    /// </summary>
    Invalid = -1,

    /// <summary>
    /// Nearest-neighbor scaling.
    /// </summary>
    Nearest,

    /// <summary>
    /// Linear scaling.
    /// </summary>
    Linear,

    /// <summary>
    /// Pixel art scaling.
    /// </summary>
    PixelArt,
}
