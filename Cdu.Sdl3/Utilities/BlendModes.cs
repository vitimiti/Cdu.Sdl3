namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Specifies the blend modes used in rendering operations.
/// </summary>
[Flags]
public enum BlendModes : uint
{
    /// <summary>
    /// No blending.
    /// </summary>
    None = 0x0000_0000U,

    /// <summary>
    /// Alpha blending.
    /// </summary>
    Alpha = 0x0000_0001U,

    /// <summary>
    /// Additive blending.
    /// </summary>
    Additive = 0x0000_0002U,

    /// <summary>
    /// Color modulation blending.
    /// </summary>
    ColorModulate = 0x0000_0004U,

    /// <summary>
    /// Color multiplication blending.
    /// </summary>
    ColorMultiply = 0x0000_0008U,

    /// <summary>
    /// Premultiplied alpha blending.
    /// </summary>
    PremultipliedAlpha = 0x0000_0010U,

    /// <summary>
    /// Premultiplied additive blending.
    /// </summary>
    PremultipliedAdditive = 0x0000_0020U,

    /// <summary>
    /// Invalid blend mode.
    /// </summary>
    Invalid = 0x7FFF_FFFFU,
}
