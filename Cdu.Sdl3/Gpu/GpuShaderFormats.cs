namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the supported GPU shader formats.
/// </summary>
[Flags]
public enum GpuShaderFormats : uint
{
    /// <summary>
    /// Represents an invalid shader format.
    /// </summary>
    Invalid = 0U,

    /// <summary>
    /// Represents a private shader format.
    /// </summary>
    Private = 1U << 0,

    /// <summary>
    /// Represents the SPIR-V shader format.
    /// </summary>
    SpirV = 1U << 1,

    /// <summary>
    /// Represents the DXBC shader format.
    /// </summary>
    Dxbc = 1U << 2,

    /// <summary>
    /// Represents the DXIL shader format.
    /// </summary>
    Dxil = 1U << 3,

    /// <summary>
    /// Represents the MSL shader format.
    /// </summary>
    Msl = 1U << 4,

    /// <summary>
    /// Represents the Metal library shader format.
    /// </summary>
    MetalLib = 1U << 5,
}
