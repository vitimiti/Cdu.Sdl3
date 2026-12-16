namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the packed order of pixel formats in SDL.
/// </summary>
public enum PackedOrder
{
    /// <summary>
    /// No packed order.
    /// </summary>
    None,

    /// <summary>
    /// XRGB order.
    /// </summary>
    Xrgb,

    /// <summary>
    /// RGBX order.
    /// </summary>
    Rgbx,

    /// <summary>
    /// ARGB order.
    /// </summary>
    Argb,

    /// <summary>
    /// RGBA order.
    /// </summary>
    Rgba,

    /// <summary>
    /// XBGR order.
    /// </summary>
    Xbgr,

    /// <summary>
    /// BGRX order.
    /// </summary>
    Bgrx,

    /// <summary>
    /// ABGR order.
    /// </summary>
    Abgr,

    /// <summary>
    /// BGRA order.
    /// </summary>
    Bgra,
}
