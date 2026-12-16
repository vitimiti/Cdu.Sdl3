using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents a pixel value.
/// </summary>
public readonly record struct PixelValue(uint Value)
{
    /// <summary>
    /// Gets the RGB color of the pixel value using the specified pixel format details and optional palette.
    /// </summary>
    /// <param name="format">The pixel format details to use.</param>
    /// <param name="palette">The optional palette to use.</param>
    /// <returns>The RGB color of the pixel value.</returns>
    public unsafe Color GetRgb(PixelFormatDetails format, Palette? palette = null)
    {
        ArgumentNullException.ThrowIfNull(format);
        Sdl.GetRgb(
            this,
            format.Handle,
            palette is null ? null : palette.Handle,
            out var r,
            out var g,
            out var b
        );

        return Color.FromArgb(r, g, b);
    }

    /// <summary>
    /// Gets the RGBA color of the pixel value using the specified pixel format details and optional palette.
    /// </summary>
    /// <param name="format">The pixel format details to use.</param>
    /// <param name="palette">The optional palette to use.</param>
    /// <returns>The RGBA color of the pixel value.</returns>
    public unsafe Color GetRgba(PixelFormatDetails format, Palette? palette = null)
    {
        ArgumentNullException.ThrowIfNull(format);
        Sdl.GetRgba(
            this,
            format.Handle,
            palette is null ? null : palette.Handle,
            out var r,
            out var g,
            out var b,
            out var a
        );

        return Color.FromArgb(a, r, g, b);
    }

    /// <summary>
    /// Implicitly converts a uint value to a PixelValue.
    /// </summary>
    /// <param name="value">The uint value to convert.</param>
    /// <returns>The corresponding PixelValue.</returns>
    public static implicit operator PixelValue(uint value) => new(value);

    /// <summary>
    /// Implicitly converts a PixelValue to a uint value.
    /// </summary>
    /// <param name="pixelValue">The PixelValue to convert.</param>
    /// <returns>The corresponding uint value.</returns>
    public static implicit operator uint(PixelValue pixelValue) => pixelValue.Value;
}
