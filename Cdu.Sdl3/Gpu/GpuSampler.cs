using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU sampler used for texture sampling in GPU rendering.
/// </summary>
public sealed unsafe class GpuSampler : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the native handle to the GPU sampler.
    /// </summary>
    internal Sdl.GpuSampler* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuSampler"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with the sampler.</param>
    /// <param name="handle">The native handle to the GPU sampler.</param>
    internal GpuSampler(GpuDevice gpuDevice, Sdl.GpuSampler* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Disposes the GPU sampler and releases its associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuSampler(_gpuDevice.Handle, Handle);
    }
}
