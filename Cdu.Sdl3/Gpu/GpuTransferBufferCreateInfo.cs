using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU transfer buffer.
/// </summary>
/// <param name="Usage">The usage of the GPU transfer buffer.</param>
/// <param name="Size">The size of the GPU transfer buffer.</param>
/// <param name="Properties">Optional properties for the GPU transfer buffer.</param>
public readonly record struct GpuTransferBufferCreateInfo(
    GpuTransferBufferUsage Usage,
    uint Size,
    GpuTransferBufferPropertyGroup? Properties = null
);
