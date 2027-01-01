using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a mapped GPU transfer buffer.
/// </summary>
public sealed unsafe class GpuMap : IDisposable
{
    private readonly GpuDevice _gpuDevice;
    private readonly GpuTransferBuffer _transferBuffer;
    private readonly void* _mappedPtr;

    private bool _disposed;

    /// <summary>
    /// Gets the address of the mapped GPU transfer buffer.
    /// </summary>
    public nint Address => (nint)_mappedPtr;

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuMap"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with the transfer buffer.</param>
    /// <param name="transferBuffer">The GPU transfer buffer to map.</param>
    /// <param name="mappedPtr">The pointer to the mapped memory.</param>
    internal GpuMap(GpuDevice gpuDevice, GpuTransferBuffer transferBuffer, void* mappedPtr)
    {
        _gpuDevice = gpuDevice;
        _transferBuffer = transferBuffer;
        _mappedPtr = mappedPtr;
    }

    /// <summary>
    /// Releases the mapped GPU transfer buffer.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.UnmapGpuTransferBuffer(_gpuDevice.Handle, _transferBuffer.Handle);
    }
}
