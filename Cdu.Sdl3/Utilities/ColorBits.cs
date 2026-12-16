namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the color bit depth for each color channel (Red, Green, Blue, Alpha).
/// </summary>
/// <param name="Red">The bit depth for the red channel.</param>
/// <param name="Green">The bit depth for the green channel.</param>
/// <param name="Blue">The bit depth for the blue channel.</param>
/// <param name="Alpha">The bit depth for the alpha channel.</param>
public record ColorBits(byte Red, byte Green, byte Blue, byte Alpha);
