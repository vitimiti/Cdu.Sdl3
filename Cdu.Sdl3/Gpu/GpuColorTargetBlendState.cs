namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the blend state for a color target in a GPU pipeline.
/// </summary>
/// <param name="ColorBlend">The blend state for the color channels.</param>
/// <param name="AlphaBlend">The blend state for the alpha channel.</param>
/// <param name="ColorWriteMask">The color components to write to.</param>
/// <param name="EnableBlend">Indicates whether blending is enabled.</param>
/// <param name="EnableColorWriteMask">Indicates whether the color write mask is enabled.</param>
public readonly record struct GpuColorTargetBlendState(
    (GpuBlendFactor Source, GpuBlendFactor Destination, GpuBlendOperation Operation) ColorBlend,
    (GpuBlendFactor Source, GpuBlendFactor Destination, GpuBlendOperation Operation) AlphaBlend,
    GpuColorComponentOptions ColorWriteMask = GpuColorComponentOptions.None,
    bool EnableBlend = false,
    bool EnableColorWriteMask = false
);
