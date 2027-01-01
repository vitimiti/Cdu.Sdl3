namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a location within a GPU transfer buffer.
/// </summary>
/// <param name="TransferBuffer">The GPU transfer buffer.</param>
/// <param name="Offset">The offset within the GPU transfer buffer.</param>
public record GpuTransferBufferLocation(GpuTransferBuffer TransferBuffer, uint Offset);
