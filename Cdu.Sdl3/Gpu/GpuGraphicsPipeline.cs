using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU graphics pipeline used for rendering.
/// </summary>
public sealed unsafe class GpuGraphicsPipeline : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU graphics pipeline.
    /// </summary>
    internal Sdl.GpuGraphicsPipeline* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuGraphicsPipeline"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with the graphics pipeline.</param>
    /// <param name="handle">The handle to the underlying SDL GPU graphics pipeline.</param>
    internal GpuGraphicsPipeline(GpuDevice gpuDevice, Sdl.GpuGraphicsPipeline* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Releases the GPU graphics pipeline and associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuGraphicsPipeline(_gpuDevice.Handle, Handle);
    }
}
