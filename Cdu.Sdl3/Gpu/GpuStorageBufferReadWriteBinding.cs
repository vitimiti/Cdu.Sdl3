namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a read-write binding for a GPU storage buffer.
/// </summary>
/// <param name="Buffer">The GPU buffer associated with this binding.</param>
/// <param name="Cycle">Indicates whether the buffer should be cycled.</param>
public record GpuStorageBufferReadWriteBinding(GpuBuffer Buffer, bool Cycle);
