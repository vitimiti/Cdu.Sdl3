namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the usage of a GPU transfer buffer.
/// </summary>
public enum GpuTransferBufferUsage
{
    /// <summary>
    /// The GPU transfer buffer is used for uploading data to the GPU.
    /// </summary>
    Upload,

    /// <summary>
    /// The GPU transfer buffer is used for downloading data from the GPU.
    /// </summary>
    Download,
}
