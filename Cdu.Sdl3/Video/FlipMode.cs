namespace Cdu.Sdl3.Video;

/// <summary>
/// Specifies the flip mode for rendering.
/// </summary>
public enum FlipMode
{
    /// <summary>
    /// No flipping is applied.
    /// </summary>
    None,

    /// <summary>
    /// The rendering is flipped horizontally.
    /// </summary>
    Horizontal,

    /// <summary>
    /// The rendering is flipped vertically.
    /// </summary>
    Vertical,

    /// <summary>
    /// The rendering is flipped both horizontally and vertically.
    /// </summary>
    HorizontalAndVertical = Horizontal | Vertical,
}
