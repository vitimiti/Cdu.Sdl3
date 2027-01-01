namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the state of vertex input for a GPU pipeline.
/// </summary>
/// <param name="VertexBufferDescriptions">The descriptions of the vertex buffers.</param>
/// <param name="VertexAttributes">The attributes of the vertex elements.</param>
public readonly record struct GpuVertexInputState(
    IReadOnlyCollection<GpuVertexBufferDescription> VertexBufferDescriptions,
    IReadOnlyCollection<GpuVertexAttribute> VertexAttributes
);
