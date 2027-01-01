namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the culling mode for GPU rendering.
/// </summary>
public enum GpuCullMode
{
    /// <summary>
    /// No culling is performed.
    /// </summary>
    None,

    /// <summary>
    /// Front-face culling is performed.
    /// </summary>
    Front,

    /// <summary>
    /// Back-face culling is performed.
    /// </summary>
    Back,
}
