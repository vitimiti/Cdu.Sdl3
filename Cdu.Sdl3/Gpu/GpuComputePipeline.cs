using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU compute pipeline.
/// </summary>
public sealed unsafe class GpuComputePipeline : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the native GPU compute pipeline.
    /// </summary>
    internal Sdl.GpuComputePipeline* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuComputePipeline"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with this compute pipeline.</param>
    /// <param name="handle">The handle to the native GPU compute pipeline.</param>
    internal GpuComputePipeline(GpuDevice gpuDevice, Sdl.GpuComputePipeline* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Disposes the GPU compute pipeline and releases its resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuComputePipeline(_gpuDevice.Handle, Handle);
    }
}
