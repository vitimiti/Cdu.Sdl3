namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the transfer characteristics used in a video or image.
/// </summary>
public enum TransferCharacteristics
{
    /// <summary>
    /// Unknown transfer characteristics.
    /// </summary>
    Unkwno,

    /// <summary>
    /// BT.709 transfer characteristics.
    /// </summary>
    BT709,

    /// <summary>
    /// Unspecified transfer characteristics.
    /// </summary>
    Unspecified,

    /// <summary>
    /// Gamma 2.2 transfer characteristics.
    /// </summary>
    Gamma22 = 4,

    /// <summary>
    /// Gamma 2.8 transfer characteristics.
    /// </summary>
    Gamma28,

    /// <summary>
    /// BT.601 transfer characteristics.
    /// </summary>
    BT601,

    /// <summary>
    /// SMPTE 240 transfer characteristics.
    /// </summary>
    Smpte240,

    /// <summary>
    /// Linear transfer characteristics.
    /// </summary>
    Linear,

    /// <summary>
    /// Logarithmic 100 transfer characteristics.
    /// </summary>
    Log100,

    /// <summary>
    /// Logarithmic 100 sqrt(10) transfer characteristics.
    /// </summary>
    Log100Sqrt10,

    /// <summary>
    /// IEC 61966 transfer characteristics.
    /// </summary>
    Iec61966,

    /// <summary>
    /// BT.1361 transfer characteristics.
    /// </summary>
    BT1361,

    /// <summary>
    /// sRGB transfer characteristics.
    /// </summary>
    Srgb,

    /// <summary>
    /// BT.2020 for 10-bit transfer characteristics.
    /// </summary>
    BT2020For10Bit,

    /// <summary>
    /// BT.2020 for 12-bit transfer characteristics.
    /// </summary>
    BT2020For12Bit,

    /// <summary>
    /// PQ transfer characteristics.
    /// </summary>
    PQ,

    /// <summary>
    /// SMPTE 428 transfer characteristics.
    /// </summary>
    Smpte428,

    /// <summary>
    /// HLG transfer characteristics.
    /// </summary>
    Hlg,

    /// <summary>
    /// Custom transfer characteristics.
    /// </summary>
    Custom = 31,
}
