namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a vertex attribute in a GPU vertex buffer.
/// </summary>
/// <param name="Location">The location of the vertex attribute.</param>
/// <param name="BufferSlot">The buffer slot of the vertex attribute.</param>
/// <param name="Format">The format of the vertex attribute.</param>
/// <param name="Offset">The offset of the vertex attribute within the buffer.</param>
public readonly record struct GpuVertexAttribute(
    uint Location,
    uint BufferSlot,
    GpuVertexElementFormat Format,
    uint Offset
);
