namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the color primaries used in a video or image.
/// </summary>
public enum ColorPrimaries
{
    /// <summary>
    /// Unknown color primaries.
    /// </summary>
    Unknown,

    /// <summary>
    /// BT.709 color primaries.
    /// </summary>
    Bt709,

    /// <summary>
    /// Unspecified color primaries.
    /// </summary>
    Unspecified,

    /// <summary>
    /// BT.470M color primaries.
    /// </summary>
    BT470M = 4,

    /// <summary>
    /// BT.470BG color primaries.
    /// </summary>
    BT470BG,

    /// <summary>
    /// BT.601 color primaries.
    /// </summary>
    BT601,

    /// <summary>
    /// SMPTE 240 color primaries.
    /// </summary>
    Smpte240,

    /// <summary>
    /// Generic film color primaries.
    /// </summary>
    GenericFilm,

    /// <summary>
    /// BT.2020 color primaries.
    /// </summary>
    BT2020,

    /// <summary>
    /// XYZ color primaries.
    /// </summary>
    Xyz,

    /// <summary>
    /// SMPTE 431 color primaries.
    /// </summary>
    Smpte431,

    /// <summary>
    /// SMPTE 432 color primaries.
    /// </summary>
    Smpte432,

    /// <summary>
    /// EBU 3213 color primaries.
    /// </summary>
    Ebu3213 = 22,

    /// <summary>
    /// Custom color primaries.
    /// </summary>
    Custom = 31,
}
