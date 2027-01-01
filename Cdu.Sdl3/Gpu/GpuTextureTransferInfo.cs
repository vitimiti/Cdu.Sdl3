namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents information required to transfer data to or from a GPU texture.
/// </summary>
/// <param name="TransferBuffer">The transfer buffer.</param>
/// <param name="Offset">The offset within the transfer buffer.</param>
/// <param name="PixelsPerRow">The number of pixels per row.</param>
/// <param name="RowsPerLayer">The number of rows per layer.</param>
public record GpuTextureTransferInfo(
    GpuTransferBuffer TransferBuffer,
    uint Offset,
    uint PixelsPerRow,
    uint RowsPerLayer
);
