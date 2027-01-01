namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the blend factors used in GPU blending operations.
/// </summary>
public enum GpuBlendFactor
{
    /// <summary>
    /// Represents an invalid blend factor.
    /// </summary>
    Invalid,

    /// <summary>
    /// Represents a blend factor of zero.
    /// </summary>
    Zero,

    /// <summary>
    /// Represents a blend factor of one.
    /// </summary>
    One,

    /// <summary>
    /// Represents the source color blend factor.
    /// </summary>
    SrcColor,

    /// <summary>
    /// Represents one minus the source color blend factor.
    /// </summary>
    OneMinusSrcColor,

    /// <summary>
    /// Represents the destination color blend factor.
    /// </summary>
    DstColor,

    /// <summary>
    /// Represents one minus the destination color blend factor.
    /// </summary>
    OneMinusDstColor,

    /// <summary>
    /// Represents the source alpha blend factor.
    /// </summary>
    SrcAlpha,

    /// <summary>
    /// Represents one minus the source alpha blend factor.
    /// </summary>
    OneMinusSrcAlpha,

    /// <summary>
    /// Represents the destination alpha blend factor.
    /// </summary>
    DstAlpha,

    /// <summary>
    /// Represents one minus the destination alpha blend factor.
    /// </summary>
    OneMinusDstAlpha,

    /// <summary>
    /// Represents the constant color blend factor.
    /// </summary>
    ConstantColor,

    /// <summary>
    /// Represents one minus the constant color blend factor.
    /// </summary>
    OneMinusConstantColor,

    /// <summary>
    /// Represents the source alpha saturate blend factor.
    /// </summary>
    SrcAlphaSaturate,
}
