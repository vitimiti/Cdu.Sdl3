namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents usage options for a GPU texture.
/// </summary>
[Flags]
public enum GpuTextureUsageOptions : uint
{
    /// <summary>
    /// No usage.
    /// </summary>
    None = 0U,

    /// <summary>
    /// Texture can be used as a sampler.
    /// </summary>
    Sampler = 1U << 0,

    /// <summary>
    /// Texture can be used as a color target.
    /// </summary>
    ColorTarget = 1U << 1,

    /// <summary>
    /// Texture can be used as a depth-stencil target.
    /// </summary>
    DepthStencilTarget = 1U << 2,

    /// <summary>
    /// Texture can be used for graphics storage read.
    /// </summary>
    GraphicsStorageRead = 1U << 3,

    /// <summary>
    /// Texture can be used for compute storage read.
    /// </summary>
    ComputeStorageRead = 1U << 4,

    /// <summary>
    /// Texture can be used for compute storage write.
    /// </summary>
    ComputeStorageWrite = 1U << 5,

    /// <summary>
    /// Texture can be used for simultaneous compute storage read and write.
    /// </summary>
    ComputeStorageSimultaneousReadWrite = 1U << 6,
}
