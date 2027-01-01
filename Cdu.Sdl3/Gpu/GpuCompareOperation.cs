namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies comparison operations for GPU resources.
/// </summary>
public enum GpuCompareOperation
{
    /// <summary>
    /// Represents an invalid comparison operation.
    /// </summary>
    Invalid,

    /// <summary>
    /// The comparison always fails.
    /// </summary>
    Never,

    /// <summary>
    /// The comparison succeeds if the first value is less than the second value.
    /// </summary>
    Less,

    /// <summary>
    /// The comparison succeeds if the first value is equal to the second value.
    /// </summary>
    Equal,

    /// <summary>
    /// The comparison succeeds if the first value is less than or equal to the second value.
    /// </summary>
    LessOrEqual,

    /// <summary>
    /// The comparison succeeds if the first value is greater than the second value.
    /// </summary>
    Greater,

    /// <summary>
    /// The comparison succeeds if the first value is not equal to the second value.
    /// </summary>
    NotEqual,

    /// <summary>
    /// The comparison succeeds if the first value is greater than or equal to the second value.
    /// </summary>
    GreaterOrEqual,

    /// <summary>
    /// The comparison always succeeds.
    /// </summary>
    Always,
}
