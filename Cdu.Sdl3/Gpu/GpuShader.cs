using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU shader used for rendering operations.
/// </summary>
public sealed unsafe class GpuShader : IDisposable
{
    private readonly GpuDevice _gpuDevice;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL GPU shader.
    /// </summary>
    internal Sdl.GpuShader* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuShader"/> class with the specified GPU device and shader handle.
    /// </summary>
    /// <param name="gpuDevice">The GPU device associated with the shader.</param>
    /// <param name="handle">The handle to the underlying SDL GPU shader.</param>
    internal GpuShader(GpuDevice gpuDevice, Sdl.GpuShader* handle)
    {
        _gpuDevice = gpuDevice;
        Handle = handle;
    }

    /// <summary>
    /// Disposes the GPU shader and releases its associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.ReleaseGpuShader(_gpuDevice.Handle, Handle);
    }
}
