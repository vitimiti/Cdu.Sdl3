using System.Drawing;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the information for a color target in a GPU pipeline.
/// </summary>
/// <param name="Texture">The texture associated with the color target.</param>
/// <param name="MipLevel">The mip level of the texture.</param>
/// <param name="LayerOrDepthPlane">The layer or depth plane of the texture.</param>
/// <param name="ClearColor">The clear color for the color target.</param>
/// <param name="LoadOperation">The load operation for the color target.</param>
/// <param name="StoreOperation">The store operation for the color target.</param>
/// <param name="Cycle">Indicates whether the color target should cycle.</param>
/// <param name="ResolveTexture">The resolve texture, if any.</param>
/// <param name="ResolveMipLevel">The mip level of the resolve texture.</param>
/// <param name="ResolveLayer">The layer of the resolve texture.</param>
/// <param name="CycleResolveTexture">Indicates whether the resolve texture should cycle.</param>
public record GpuColorTargetInfo(
    GpuTexture Texture,
    uint MipLevel,
    uint LayerOrDepthPlane,
    Color ClearColor,
    GpuLoadOperation LoadOperation,
    GpuStoreOperation StoreOperation,
    bool Cycle = false,
    GpuTexture? ResolveTexture = null,
    uint ResolveMipLevel = 0,
    uint ResolveLayer = 0,
    bool CycleResolveTexture = false
);
