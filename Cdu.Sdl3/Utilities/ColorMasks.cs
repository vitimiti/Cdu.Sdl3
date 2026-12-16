using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the color masks for each color channel (Red, Green, Blue, Alpha).
/// </summary>
/// <param name="Red">The mask for the red channel.</param>
/// <param name="Green">The mask for the green channel.</param>
/// <param name="Blue">The mask for the blue channel.</param>
/// <param name="Alpha">The mask for the alpha channel.</param>
public record ColorMasks(uint Red, uint Green, uint Blue, uint Alpha)
{
    /// <summary>
    /// Gets the pixel format corresponding to the specified bits per pixel and the current color masks.
    /// </summary>
    /// <param name="bitsPerPixel">The number of bits per pixel.</param>
    /// <returns>The pixel format corresponding to the specified bits per pixel and color masks.</returns>
    public PixelFormat GetPixelFormat(int bitsPerPixel) =>
        Sdl.GetPixelFormatForMasks(bitsPerPixel, Red, Green, Blue, Alpha);
}
