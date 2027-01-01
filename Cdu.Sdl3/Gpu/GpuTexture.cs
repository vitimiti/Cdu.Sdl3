using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU texture.
/// </summary>
public sealed unsafe class GpuTexture : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU texture.
    /// </summary>
    internal Sdl.GpuTexture* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuTexture"/> class.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with this texture.</param>
    /// <param name="handle">The handle to the underlying SDL GPU texture.</param>
    internal GpuTexture(GpuDevice gpuDevice, Sdl.GpuTexture* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Releases the resources used by the <see cref="GpuTexture"/> instance.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuTexture(_gpuDevice.Handle, Handle);
    }
}
