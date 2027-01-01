namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the rasterizer state for a GPU pipeline.
/// </summary>
/// <param name="FillMode">The fill mode for rasterization.</param>
/// <param name="CullMode">The cull mode for rasterization.</param>
/// <param name="FrontFace">The front face winding order.</param>
/// <param name="DepthBiasConstantFactor">The constant factor for depth bias.</param>
/// <param name="DepthBiasClamp">The clamp value for depth bias.</param>
/// <param name="DepthBiasSlopeFactor">The slope factor for depth bias.</param>
/// <param name="EnableDepthBias">Whether to enable depth bias.</param>
/// <param name="EnableDepthClip">Whether to enable depth clipping.</param>
public readonly record struct GpuRasterizerState(
    GpuFillMode FillMode,
    GpuCullMode CullMode,
    GpuFrontFace FrontFace,
    float DepthBiasConstantFactor = 0,
    float DepthBiasClamp = 0,
    float DepthBiasSlopeFactor = 0,
    bool EnableDepthBias = false,
    bool EnableDepthClip = false
);
