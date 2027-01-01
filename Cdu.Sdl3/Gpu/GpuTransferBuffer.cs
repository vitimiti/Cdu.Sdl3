using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU transfer buffer.
/// </summary>
public sealed unsafe class GpuTransferBuffer : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU transfer buffer.
    /// </summary>
    internal Sdl.GpuTransferBuffer* Handle { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuTransferBuffer"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with this transfer buffer.</param>
    /// <param name="handle">The handle to the underlying SDL GPU transfer buffer.</param>
    internal GpuTransferBuffer(GpuDevice gpuDevice, Sdl.GpuTransferBuffer* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Releases the GPU transfer buffer.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuTransferBuffer(_gpuDevice.Handle, Handle);
    }
}
