namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the blend operations used in GPU blending.
/// </summary>
public enum GpuBlendOperation
{
    /// <summary>
    /// Represents an invalid blend operation.
    /// </summary>
    Invalid,

    /// <summary>
    /// Represents the addition blend operation.
    /// </summary>
    Add,

    /// <summary>
    /// Represents the subtraction blend operation.
    /// </summary>
    Subtract,

    /// <summary>
    /// Represents the reverse subtraction blend operation.
    /// </summary>
    ReverseSubtract,

    /// <summary>
    /// Represents the minimum blend operation.
    /// </summary>
    Min,

    /// <summary>
    /// Represents the maximum blend operation.
    /// </summary>
    Max,
}
