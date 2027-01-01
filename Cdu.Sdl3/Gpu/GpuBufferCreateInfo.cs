using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU buffer.
/// </summary>
/// <param name="Usage">The usage options for the GPU buffer.</param>
/// <param name="Size">The size of the GPU buffer.</param>
/// <param name="Properties">The optional properties for the GPU buffer.</param>
public readonly record struct GpuBufferCreateInfo(
    GpuBufferUsageOptions Usage,
    uint Size,
    GpuBufferPropertyGroup? Properties = null
);
