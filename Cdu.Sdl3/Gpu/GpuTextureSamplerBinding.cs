namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a binding between a GPU texture and a sampler.
/// </summary>
/// <param name="Texture">The GPU texture.</param>
/// <param name="Sampler">The sampler for the texture.</param>
public record GpuTextureSamplerBinding(GpuTexture Texture, GpuSampler Sampler);
