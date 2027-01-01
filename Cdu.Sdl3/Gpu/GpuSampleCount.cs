namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the number of samples for GPU rendering.
/// </summary>
public enum GpuSampleCount
{
    /// <summary>
    /// One sample per pixel.
    /// </summary>
    Sample1,

    /// <summary>
    /// Two samples per pixel.
    /// </summary>
    Sample2,

    /// <summary>
    /// Four samples per pixel.
    /// </summary>
    Sample4,

    /// <summary>
    /// Eight samples per pixel.
    /// </summary>
    Sample8,
}
