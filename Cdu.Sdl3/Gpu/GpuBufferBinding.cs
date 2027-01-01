namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a binding of a GPU buffer with an offset.
/// </summary>
/// <param name="Buffer">The GPU buffer being bound.</param>
/// <param name="Offset">The offset within the GPU buffer.</param>
public record BufferBinding(GpuBuffer Buffer, uint Offset);
