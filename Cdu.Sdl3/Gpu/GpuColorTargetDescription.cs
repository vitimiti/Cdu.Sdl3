namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the description of a color target in a GPU pipeline.
/// </summary>
/// <param name="Format">The texture format of the color target.</param>
/// <param name="BlendState">The blend state for the color target.</param>
public readonly record struct GpuColorTargetDescription(
    GpuTextureFormat Format,
    GpuColorTargetBlendState BlendState
);
