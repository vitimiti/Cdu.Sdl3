namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the stencil operations for a GPU.
/// </summary>
public enum GpuStencilOperation
{
    /// <summary>
    /// Represents an invalid stencil operation.
    /// </summary>
    Invalid,

    /// <summary>
    /// Keeps the current stencil value.
    /// </summary>
    Keep,

    /// <summary>
    /// Sets the stencil value to zero.
    /// </summary>
    Zero,

    /// <summary>
    /// Replaces the stencil value with a reference value.
    /// </summary>
    Replace,

    /// <summary>
    /// Increments the stencil value and clamps it to the maximum value.
    /// </summary>
    IncrementAndClamp,

    /// <summary>
    /// Decrements the stencil value and clamps it to zero.
    /// </summary>
    DecrementAndClamp,

    /// <summary>
    /// Inverts the stencil value.
    /// </summary>
    Invert,

    /// <summary>
    /// Increments the stencil value and wraps it around on overflow.
    /// </summary>
    IncrementAndWrap,

    /// <summary>
    /// Decrements the stencil value and wraps it around on underflow.
    /// </summary>
    DecrementAndWrap,
}
