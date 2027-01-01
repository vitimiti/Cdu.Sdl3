using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU fence used for synchronization.
/// </summary>
public sealed unsafe class GpuFence : IDisposable
{
    private readonly GpuDevice _device;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU fence.
    /// </summary>
    internal Sdl.GpuFence* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuFence"/> class.
    /// </summary>
    /// <param name="device">The GPU device associated with the fence.</param>
    /// <param name="handle">The handle to the underlying SDL GPU fence.</param>
    internal GpuFence(GpuDevice device, Sdl.GpuFence* handle)
    {
        _device = device;
        Handle = handle;
    }

    /// <summary>
    /// Releases the GPU fence and associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuFence(_device.Handle, Handle);
    }
}
