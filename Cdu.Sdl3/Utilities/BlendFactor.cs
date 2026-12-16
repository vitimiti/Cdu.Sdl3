namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Specifies the blend factor used in blending operations.
/// </summary>
public enum BlendFactor
{
    /// <summary>
    /// Represents a blend factor of zero.
    /// </summary>
    Zero = 1,

    /// <summary>
    /// Represents a blend factor of one.
    /// </summary>
    One,

    /// <summary>
    /// Represents the source color blend factor.
    /// </summary>
    SourceColor,

    /// <summary>
    /// Represents one minus the source color blend factor.
    /// </summary>
    OneMinusSourceColor,

    /// <summary>
    /// Represents the source alpha blend factor.
    /// </summary>
    SourceAlpha,

    /// <summary>
    /// Represents one minus the source alpha blend factor.
    /// </summary>
    OneMinusSourceAlpha,

    /// <summary>
    /// Represents the destination color blend factor.
    /// </summary>
    DestinationColor,

    /// <summary>
    /// Represents one minus the destination color blend factor.
    /// </summary>
    OneMinusDestinationColor,

    /// <summary>
    /// Represents the destination alpha blend factor.
    /// </summary>
    DestinationAlpha,

    /// <summary>
    /// Represents one minus the destination alpha blend factor.
    /// </summary>
    OneMinusDestinationAlpha,
}
