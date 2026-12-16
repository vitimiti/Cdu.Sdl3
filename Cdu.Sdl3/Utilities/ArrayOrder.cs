namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Specifies the order of color components in an array.
/// </summary>
public enum ArrayOrder
{
    /// <summary>
    /// No specific order.
    /// </summary>
    None,

    /// <summary>
    /// Red, Green, Blue order.
    /// </summary>
    Rgb,

    /// <summary>
    /// Red, Green, Blue, Alpha order.
    /// </summary>
    Rgba,

    /// <summary>
    /// Alpha, Red, Green, Blue order.
    /// </summary>
    Argb,

    /// <summary>
    /// Blue, Green, Red order.
    /// </summary>
    Bgr,

    /// <summary>
    /// Blue, Green, Red, Alpha order.
    /// </summary>
    Bgra,

    /// <summary>
    /// Alpha, Blue, Green, Red order.
    /// </summary>
    Abgr,
}
