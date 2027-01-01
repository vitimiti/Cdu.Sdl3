using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU buffer.
/// </summary>
public sealed unsafe class GpuBuffer : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU buffer.
    /// </summary>
    internal Sdl.GpuBuffer* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuBuffer"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with this buffer.</param>
    /// <param name="handle">The handle to the underlying SDL GPU buffer.</param>
    internal GpuBuffer(GpuDevice gpuDevice, Sdl.GpuBuffer* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Releases the GPU buffer.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuBuffer(_gpuDevice.Handle, Handle);
    }
}
