namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the depth-stencil target information for GPU rendering.
/// </summary>
/// <param name="Texture">The GPU texture associated with the depth-stencil target.</param>
/// <param name="ClearDepth">The depth value used to clear the depth buffer.</param>
/// <param name="Operation">The load and store operations for the depth buffer.</param>
/// <param name="StencilOperation">The load and store operations for the stencil buffer.</param>
/// <param name="ClearStencil">The stencil value used to clear the stencil buffer.</param>
/// <param name="MipLevel">The mip level of the texture.</param>
/// <param name="Layer">The layer of the texture.</param>
/// <param name="Cycle">Indicates whether the depth-stencil target should cycle.</param>
public record GpuDepthStencilTargetInfo(
    GpuTexture Texture,
    float ClearDepth,
    (GpuLoadOperation Load, GpuStoreOperation Store) Operation,
    (GpuLoadOperation Load, GpuStoreOperation Store) StencilOperation,
    byte ClearStencil,
    byte MipLevel,
    byte Layer,
    bool Cycle = false
);
