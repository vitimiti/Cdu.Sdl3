namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the target information for a GPU graphics pipeline.
/// </summary>
/// <param name="ColorTargetDescriptions">The color target descriptions for the graphics pipeline.</param>
/// <param name="DepthStencilFormat">The depth-stencil format for the graphics pipeline.</param>
/// <param name="HasDepthStencilTarget">Indicates whether the graphics pipeline has a depth-stencil target.</param>
public readonly record struct GpuGraphicsPipelineTargetInfo(
    IReadOnlyCollection<GpuColorTargetDescription> ColorTargetDescriptions,
    GpuTextureFormat DepthStencilFormat,
    bool HasDepthStencilTarget = false
);
