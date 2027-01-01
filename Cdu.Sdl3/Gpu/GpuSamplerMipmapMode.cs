namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the mipmap mode for GPU samplers.
/// </summary>
public enum GpuSamplerMipmapMode
{
    /// <summary>
    /// Uses the nearest mipmap level.
    /// </summary>
    Nearest,

    /// <summary>
    /// Uses linear interpolation between mipmap levels.
    /// </summary>
    Linear,
}
