namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the color shift for each color channel (Red, Green, Blue, Alpha).
/// </summary>
/// <param name="Red">The shift for the red channel.</param>
/// <param name="Green">The shift for the green channel.</param>
/// <param name="Blue">The shift for the blue channel.</param>
/// <param name="Alpha">The shift for the alpha channel.</param>
public record ColorShift(byte Red, byte Green, byte Blue, byte Alpha);
