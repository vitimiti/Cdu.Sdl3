namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Specifies the order of color components in a bitmap.
/// </summary>
public enum BitmapOrder
{
    /// <summary>
    /// No specific order.
    /// </summary>
    None,

    /// <summary>
    /// Order of components is 4, 3, 2, 1.
    /// </summary>
    Order4321,

    /// <summary>
    /// Order of components is 1, 2, 3, 4.
    /// </summary>
    Order1234,
}
