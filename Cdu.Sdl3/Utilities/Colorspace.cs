namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents a colorspace.
/// </summary>
public readonly record struct Colorspace(uint Value)
{
    /// <summary>
    /// Represents an unknown colorspace.
    /// </summary>
    public static Colorspace Unknown => 0U;

    /// <summary>
    /// Represents the sRGB colorspace.
    /// </summary>
    public static Colorspace Srgb => 0x1200_05A0U;

    /// <summary>
    /// Represents the linear sRGB colorspace.
    /// </summary>
    public static Colorspace SrgbLinear => 0x1200_0500U;

    /// <summary>
    /// Represents the HDR10 colorspace.
    /// </summary>
    public static Colorspace Hdr10 => 0x1200_2600U;

    /// <summary>
    /// Represents the JPEG colorspace.
    /// </summary>
    public static Colorspace Jpeg => 0x2200_04C6U;

    /// <summary>
    /// Represents the BT.601 limited range colorspace.
    /// </summary>
    public static Colorspace BT601Limited => 0x2110_18C6U;

    /// <summary>
    /// Represents the BT.601 full range colorspace.
    /// </summary>
    public static Colorspace BT601Full => 0x2210_18C6U;

    /// <summary>
    /// Represents the BT.709 limited range colorspace.
    /// </summary>
    public static Colorspace BT709Limited => 0x2110_0421U;

    /// <summary>
    /// Represents the BT.709 full range colorspace.
    /// </summary>
    public static Colorspace BT709Full => 0x2210_0421U;

    /// <summary>
    /// Represents the BT.2020 limited range colorspace.
    /// </summary>
    public static Colorspace BT2020Limited => 0x2110_2609U;

    /// <summary>
    /// Represents the BT.2020 full range colorspace.
    /// </summary>
    public static Colorspace BT2020Full => 0x2210_2609U;

    /// <summary>
    /// Represents the default RGB colorspace.
    /// </summary>
    public static Colorspace RgbDefault => Srgb;

    /// <summary>
    /// Represents the default YUV colorspace.
    /// </summary>
    public static Colorspace YuvDefault => BT601Limited;

    /// <summary>
    /// Gets the color type of the colorspace.
    /// </summary>
    public ColorType ColorType => (ColorType)((Value >> 28) & 0x0F);

    /// <summary>
    /// Gets the color range of the colorspace.
    /// </summary>
    public ColorRange Range => (ColorRange)((Value >> 24) & 0x0F);

    /// <summary>
    /// Gets the chroma location of the colorspace.
    /// </summary>
    public ChromaLocation Chroma => (ChromaLocation)((Value >> 20) & 0x0F);

    /// <summary>
    /// Gets the color primaries of the colorspace.
    /// </summary>
    public ColorPrimaries Primaries => (ColorPrimaries)((Value >> 10) & 0x1F);

    /// <summary>
    /// Gets the transfer characteristics of the colorspace.
    /// </summary>
    public TransferCharacteristics Transfer => (TransferCharacteristics)((Value >> 5) & 0x1F);

    /// <summary>
    /// Gets the matrix coefficients of the colorspace.
    /// </summary>
    public MatrixCoefficients Matrix => (MatrixCoefficients)(Value & 0x1F);

    /// <summary>
    /// Checks if the matrix coefficients correspond to BT.601.
    /// </summary>
    public bool IsMatrixBT601 => Matrix is MatrixCoefficients.BT601 or MatrixCoefficients.BT470BG;

    /// <summary>
    /// Checks if the matrix coefficients correspond to BT.709.
    /// </summary>
    public bool IsMatrixBT709 => Matrix is MatrixCoefficients.BT709;

    /// <summary>
    /// Checks if the matrix coefficients correspond to BT.2020 non-constant luminance.
    /// </summary>
    public bool IsMatrixBT2020Ncl => Matrix is MatrixCoefficients.BT2020Ncl;

    /// <summary>
    /// Checks if the colorspace uses limited range.
    /// </summary>
    public bool IsLimitedRange => Range is not ColorRange.Full;

    /// <summary>
    /// Checks if the colorspace uses full range.
    /// </summary>
    public bool IsFullRange => Range is ColorRange.Full;

    /// <summary>
    /// Defines a colorspace with the specified parameters.
    /// </summary>
    /// <param name="type">The color type.</param>
    /// <param name="range">The color range.</param>
    /// <param name="primaries">The color primaries.</param>
    /// <param name="transfer">The transfer characteristics.</param>
    /// <param name="matrix">The matrix coefficients.</param>
    /// <param name="chroma">The chroma location.</param>
    /// <returns>A Colorspace instance with the specified parameters.</returns>
    public static Colorspace Define(
        ColorType type,
        ColorRange range,
        ColorPrimaries primaries,
        TransferCharacteristics transfer,
        MatrixCoefficients matrix,
        ChromaLocation chroma
    ) =>
        (uint)type << 28
        | (uint)range << 24
        | (uint)chroma << 20
        | (uint)primaries << 10
        | (uint)transfer << 5
        | (uint)matrix;

    /// <summary>
    /// Converts a uint value to a Colorspace instance.
    /// </summary>
    /// <param name="value">The uint value representing the colorspace.</param>
    /// <returns>A Colorspace instance corresponding to the specified uint value.</returns>
    public static implicit operator Colorspace(uint value) => new(value);

    /// <summary>
    /// Converts a Colorspace instance to a uint value.
    /// </summary>
    /// <param name="colorspace">The Colorspace instance to convert.</param>
    /// <returns>The uint value representing the specified Colorspace instance.</returns>
    public static implicit operator uint(Colorspace colorspace) => colorspace.Value;
}
