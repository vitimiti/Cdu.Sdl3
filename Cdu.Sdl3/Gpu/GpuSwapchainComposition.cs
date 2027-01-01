namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the possible swapchain compositions for a GPU.
/// </summary>
public enum GpuSwapchainComposition
{
    /// <summary>
    /// Standard dynamic range composition.
    /// </summary>
    Sdr,

    /// <summary>
    /// Standard dynamic range linear composition.
    /// </summary>
    SdrLinear,

    /// <summary>
    /// High dynamic range extended linear composition.
    /// </summary>
    HdrExtendedLinear,

    /// <summary>
    /// High dynamic range 10-bit ST2084 composition.
    /// </summary>
    Hdr10ST2084,
}
