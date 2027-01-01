using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU compute pass.
/// </summary>
public sealed unsafe class GpuComputePass : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Gets the native handle for the GPU compute pass.
    /// </summary>
    internal Sdl.GpuComputePass* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuComputePass"/> class with the specified native handle.
    /// </summary>
    /// <param name="handle">The native handle for the GPU compute pass.</param>
    internal GpuComputePass(Sdl.GpuComputePass* handle) => Handle = handle;

    /// <summary>
    /// Ends the GPU compute pass and releases associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.EndGpuComputePass(Handle);
    }

    /// <summary>
    /// Binds the specified compute pipeline to the GPU compute pass.
    /// </summary>
    /// <param name="pipeline">The compute pipeline to bind.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the compute pipeline is <see langword="null"/>.</exception>
    public void BindComputePipeline(GpuComputePipeline pipeline)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(pipeline);
        Sdl.BindGpuComputePipeline(Handle, pipeline.Handle);
    }

    /// <summary>
    /// Binds the specified compute samplers to the GPU compute pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the samplers to.</param>
    /// <param name="textureSamplerBindings">The texture sampler bindings to bind.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the texture sampler bindings are <see langword="null"/>.</exception>
    public void BindComputeSamplers(
        uint firstSlot,
        IReadOnlyCollection<GpuTextureSamplerBinding> textureSamplerBindings
    )
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(textureSamplerBindings);
        var nativeTextureSamplerBindings = new Sdl.GpuTextureSamplerBinding[
            textureSamplerBindings.Count
        ];
        for (var i = 0; i < textureSamplerBindings.Count; i++)
        {
            nativeTextureSamplerBindings[i] = new Sdl.GpuTextureSamplerBinding
            {
                Texture = textureSamplerBindings.ElementAt(i).Texture.Handle,
                Sampler = textureSamplerBindings.ElementAt(i).Sampler.Handle,
            };
        }

        fixed (Sdl.GpuTextureSamplerBinding* bindingsPtr = nativeTextureSamplerBindings)
        {
            Sdl.BindGpuComputeSamplers(
                Handle,
                firstSlot,
                bindingsPtr,
                (uint)textureSamplerBindings.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified compute storage textures to the GPU compute pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the storage textures to.</param>
    /// <param name="storageTextures">The storage textures to bind.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the storage textures are <see langword="null"/>.</exception>
    public void BindComputeStorageTextures(
        uint firstSlot,
        IReadOnlyCollection<GpuTexture> storageTextures
    )
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(storageTextures);
        var nativeStorageTextures = new Sdl.GpuTexture*[storageTextures.Count];
        for (var i = 0; i < storageTextures.Count; i++)
        {
            var texture = storageTextures.ElementAt(i);
            nativeStorageTextures[i] = texture.Handle;
        }

        fixed (Sdl.GpuTexture** nativeStorageTexturesPtr = nativeStorageTextures)
        {
            Sdl.BindGpuComputeStorageTextures(
                Handle,
                firstSlot,
                nativeStorageTexturesPtr,
                (uint)storageTextures.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified compute storage buffers to the GPU compute pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the storage buffers to.</param>
    /// <param name="storageBuffers">The storage buffers to bind.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the storage buffers are <see langword="null"/>.</exception>
    public void BindComputeStorageBuffers(
        uint firstSlot,
        IReadOnlyCollection<GpuBuffer> storageBuffers
    )
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(storageBuffers);
        var nativeStorageBuffers = new Sdl.GpuBuffer*[storageBuffers.Count];
        for (var i = 0; i < storageBuffers.Count; i++)
        {
            var buffer = storageBuffers.ElementAt(i);
            nativeStorageBuffers[i] = buffer.Handle;
        }

        fixed (Sdl.GpuBuffer** nativeStorageBuffersPtr = nativeStorageBuffers)
        {
            Sdl.BindGpuComputeStorageBuffers(
                Handle,
                firstSlot,
                nativeStorageBuffersPtr,
                (uint)storageBuffers.Count
            );
        }
    }

    /// <summary>
    /// Dispatches a compute operation with the specified group counts.
    /// </summary>
    /// <param name="groupCounts">The number of workgroups to dispatch in each dimension.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    public void DispatchCompute((uint X, uint Y, uint Z) groupCounts)
    {
        ThrowIfDisposed();
        Sdl.DispatchGpuCompute(Handle, groupCounts.X, groupCounts.Y, groupCounts.Z);
    }

    /// <summary>
    /// Dispatches a compute operation indirectly using the specified buffer and offset.
    /// </summary>
    /// <param name="buffer">The buffer containing the indirect dispatch parameters.</param>
    /// <param name="offset">The offset within the buffer to read the dispatch parameters from.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU compute pass has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the buffer is <see langword="null"/>.</exception>
    public void DispatchComputeIndirect(GpuBuffer buffer, uint offset)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(buffer);
        Sdl.DispatchGpuComputeIndirect(Handle, buffer.Handle, offset);
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
