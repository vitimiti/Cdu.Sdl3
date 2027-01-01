namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a region of a GPU buffer.
/// </summary>
/// <param name="Buffer">The GPU buffer associated with this region.</param>
/// <param name="Offset">The offset within the GPU buffer.</param>
/// <param name="Size">The size of the region.</param>
public record GpuBufferRegion(GpuBuffer Buffer, uint Offset, uint Size);
