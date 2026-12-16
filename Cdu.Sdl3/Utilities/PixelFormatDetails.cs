using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the details of a pixel format, including its color masks, bits, and shifts.
/// </summary>
public sealed unsafe class PixelFormatDetails
{
    /// <summary>
    /// Gets the pixel format.
    /// </summary>
    public PixelFormat Format => Handle->Format;

    /// <summary>
    /// Gets the number of bits per pixel.
    /// </summary>
    public byte BitsPerPixel => Handle->BitsPerPixel;

    /// <summary>
    /// Gets the number of bytes per pixel.
    /// </summary>
    public byte BytesPerPixel => Handle->BytesPerPixel;

    /// <summary>
    /// Gets the color masks for the pixel format.
    /// </summary>
    public ColorMasks ColorMasks => new(Handle->RMask, Handle->GMask, Handle->BMask, Handle->AMask);

    /// <summary>
    /// Gets the color bits for the pixel format.
    /// </summary>
    public ColorBits ColorBits => new(Handle->RBits, Handle->GBits, Handle->BBits, Handle->ABits);

    /// <summary>
    /// Gets the color shifts for the pixel format.
    /// </summary>
    public ColorShift ColorShift =>
        new(Handle->RShift, Handle->GShift, Handle->BShift, Handle->AShift);

    /// <summary>
    /// Gets the underlying SDL pixel format details handle.
    /// </summary>
    internal Sdl.PixelFormatDetails* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PixelFormatDetails"/> class with the specified SDL pixel format details handle.
    /// </summary>
    /// <param name="details">The SDL pixel format details handle.</param>
    internal PixelFormatDetails(Sdl.PixelFormatDetails* details) => Handle = details;

    /// <summary>
    /// Maps an RGB color to a pixel value using the pixel format details.
    /// </summary>
    /// <param name="color">The color to map.</param>
    /// <param name="palette">The optional palette to use for mapping.</param>
    /// <returns>The mapped pixel value.</returns>
    public PixelValue MapRgb(Color color, Palette? palette = null) =>
        Sdl.MapRgb(Handle, palette is null ? null : palette.Handle, color.R, color.G, color.B);

    /// <summary>
    /// Maps an RGBA color to a pixel value using the pixel format details.
    /// </summary>
    /// <param name="color">The color to map.</param>
    /// <param name="palette">The optional palette to use for mapping.</param>
    /// <returns>The mapped pixel value.</returns>
    public PixelValue MapRgba(Color color, Palette? palette = null) =>
        Sdl.MapRgba(
            Handle,
            palette is null ? null : palette.Handle,
            color.R,
            color.G,
            color.B,
            color.A
        );
}
