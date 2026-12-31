using System.Drawing;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the display mode for a display.
/// </summary>
/// <param name="DisplayID">The identifier of the display.</param>
/// <param name="Format">The pixel format of the display mode.</param>
/// <param name="Size">The resolution of the display mode.</param>
/// <param name="PixelDensity">The pixel density of the display mode.</param>
/// <param name="RefreshRate">The refresh rate of the display mode.</param>
/// <param name="RefreshRateFraction">The refresh rate as a fraction (numerator/denominator).</param>
public readonly record struct DisplayMode(
    DisplayID DisplayID,
    PixelFormat Format,
    Size Size,
    float PixelDensity,
    float RefreshRate,
    (int Numerator, int Denominator) RefreshRateFraction
)
{
    /// <summary>
    /// Gets the internal representation of the display mode.
    /// </summary>
    /// <remarks>
    /// This property is intended for internal use and represents the native handle to the display mode data.
    /// </remarks>
    internal nint Internal { get; init; }
}
