namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the addressing mode for GPU samplers.
/// </summary>
public enum GpuSamplerAddressMode
{
    /// <summary>
    /// Repeats the texture coordinates.
    /// </summary>
    Repeat,

    /// <summary>
    /// Repeats the texture coordinates with mirroring.
    /// </summary>
    MirroredRepeat,

    /// <summary>
    /// Clamps the texture coordinates to the edge.
    /// </summary>
    ClampToEdge,
}
