namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the orientation of a display.
/// </summary>
public enum DisplayOrientation
{
    /// <summary>
    /// The display orientation is unknown.
    /// </summary>
    Unknown,

    /// <summary>
    /// The display is in landscape orientation.
    /// </summary>
    Landscape,

    /// <summary>
    /// The display is in landscape orientation but flipped.
    /// </summary>
    LandscapeFlipped,

    /// <summary>
    /// The display is in portrait orientation.
    /// </summary>
    Portrait,

    /// <summary>
    /// The display is in portrait orientation but flipped.
    /// </summary>
    PortraitFlipped,
}
