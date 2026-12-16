namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the matrix coefficients used in color conversion.
/// </summary>
public enum MatrixCoefficients
{
    /// <summary>
    /// Identity matrix coefficients.
    /// </summary>
    Identity,

    /// <summary>
    /// BT.709 matrix coefficients.
    /// </summary>
    BT709,

    /// <summary>
    /// Unspecified matrix coefficients.
    /// </summary>
    Unspecified,

    /// <summary>
    /// FCC matrix coefficients.
    /// </summary>
    Fcc = 4,

    /// <summary>
    /// BT.470BG matrix coefficients.
    /// </summary>
    BT470BG,

    /// <summary>
    /// BT.601 matrix coefficients.
    /// </summary>
    BT601,

    /// <summary>
    /// SMPTE 240 matrix coefficients.
    /// </summary>
    Smpte240,

    /// <summary>
    /// YCgCo matrix coefficients.
    /// </summary>
    YCgCo,

    /// <summary>
    /// BT.2020 non-constant luminance matrix coefficients.
    /// </summary>
    BT2020Ncl,

    /// <summary>
    /// BT.2020 constant luminance matrix coefficients.
    /// </summary>
    BT2020CL,

    /// <summary>
    /// SMPTE 2085 matrix coefficients.
    /// </summary>
    Smpte2085,

    /// <summary>
    /// Chroma derived non-constant luminance matrix coefficients.
    /// </summary>
    ChromaDerivedNcl,

    /// <summary>
    /// Chroma derived constant luminance matrix coefficients.
    /// </summary>
    ChromaDerivedCL,

    /// <summary>
    /// ICtCp matrix coefficients.
    /// </summary>
    ICtCp,

    /// <summary>
    /// Custom matrix coefficients.
    /// </summary>
    Custom = 31,
}
