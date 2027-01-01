namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the load operation for a GPU render target.
/// </summary>
public enum GpuLoadOperation
{
    /// <summary>
    /// Load the existing contents of the render target.
    /// </summary>
    Load,

    /// <summary>
    /// Clear the render target to a specified value.
    /// </summary>
    Clear,

    /// <summary>
    /// The contents of the render target are undefined.
    /// </summary>
    DontCare,
}
