using System.Drawing;
using Cdu.Sdl3.Extensions;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU render pass.
/// </summary>
public sealed unsafe class GpuRenderPass : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Gets the native handle for the GPU render pass.
    /// </summary>
    internal Sdl.GpuRenderPass* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuRenderPass"/> class with the specified native handle.
    /// </summary>
    /// <param name="handle">The native handle for the GPU render pass.</param>
    internal GpuRenderPass(Sdl.GpuRenderPass* handle) => Handle = handle;

    /// <summary>
    /// Ends the GPU render pass and releases its resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.EndGpuRenderPass(Handle);
    }

    /// <summary>
    /// Binds the specified graphics pipeline to the GPU render pass.
    /// </summary>
    /// <param name="pipeline">The graphics pipeline to bind.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void BindGraphicsPipeline(GpuGraphicsPipeline pipeline)
    {
        ThrowIfDisposed();
        Sdl.BindGpuGraphicsPipeline(Handle, pipeline.Handle);
    }

    /// <summary>
    /// Sets the viewport for the GPU render pass.
    /// </summary>
    /// <param name="viewport">The viewport to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void SetViewport(GpuViewport viewport)
    {
        ThrowIfDisposed();
        var nativeViewport = new Sdl.GpuViewport
        {
            X = viewport.Dimensions.X,
            Y = viewport.Dimensions.Y,
            W = viewport.Dimensions.Width,
            H = viewport.Dimensions.Height,
            MinDepth = viewport.Depth.Minimum,
            MaxDepth = viewport.Depth.Maximum,
        };

        Sdl.SetGpuViewport(Handle, in nativeViewport);
    }

    /// <summary>
    /// Sets the scissor rectangle for the GPU render pass.
    /// </summary>
    /// <param name="scissor">The scissor rectangle to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void SetScissor(Rectangle scissor)
    {
        ThrowIfDisposed();
        var nativeScissor = scissor.ToRect();
        Sdl.SetGpuScissor(Handle, in nativeScissor);
    }

    /// <summary>
    /// Sets the blend constants for the GPU render pass.
    /// </summary>
    /// <param name="blendConstants">The blend constants to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void SetBlendConstants(Color blendConstants)
    {
        ThrowIfDisposed();
        var nativeBlendConstants = new Sdl.FColor
        {
            R = blendConstants.R / 255F,
            G = blendConstants.G / 255F,
            B = blendConstants.B / 255F,
            A = blendConstants.A / 255F,
        };

        Sdl.SetGpuBlendConstants(Handle, nativeBlendConstants);
    }

    /// <summary>
    /// Sets the stencil reference value for the GPU render pass.
    /// </summary>
    /// <param name="reference">The stencil reference value to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void SetStencilReference(byte reference)
    {
        ThrowIfDisposed();
        Sdl.SetGpuStencilReference(Handle, reference);
    }

    /// <summary>
    /// Binds the specified vertex buffers to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the vertex buffers to.</param>
    /// <param name="bufferBindings">The vertex buffer bindings.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if bufferBindings is <see langword="null"/>.</exception>
    public void BindVertexBuffers(uint firstSlot, IReadOnlyCollection<BufferBinding> bufferBindings)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(bufferBindings);
        var nativeBufferBindings = new Sdl.GpuBufferBinding[bufferBindings.Count];
        for (var i = 0; i < bufferBindings.Count; i++)
        {
            var binding = bufferBindings.ElementAt(i);
            nativeBufferBindings[i] = new Sdl.GpuBufferBinding
            {
                Buffer = binding.Buffer.Handle,
                Offset = binding.Offset,
            };
        }

        fixed (Sdl.GpuBufferBinding* nativeBufferBindingsPtr = nativeBufferBindings)
        {
            Sdl.BindGpuVertexBuffers(
                Handle,
                firstSlot,
                nativeBufferBindingsPtr,
                (uint)bufferBindings.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified index buffer to the GPU render pass.
    /// </summary>
    /// <param name="binding">The index buffer to bind.</param>
    /// <param name="indexElementSize">The size of the index elements.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if binding is <see langword="null"/>.</exception>
    public void BindIndexBuffer(GpuBuffer binding, GpuIndexElementSize indexElementSize)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(binding);
        Sdl.BindGpuIndexBuffer(Handle, binding.Handle, indexElementSize);
    }

    /// <summary>
    /// Binds the specified vertex samplers to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the vertex samplers to.</param>
    /// <param name="textureSamplerBindings">The vertex texture sampler bindings.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if textureSamplerBindings is <see langword="null"/>.</exception>
    public void BindVertexSamplers(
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
            var binding = textureSamplerBindings.ElementAt(i);
            nativeTextureSamplerBindings[i] = new Sdl.GpuTextureSamplerBinding
            {
                Texture = binding.Texture.Handle,
                Sampler = binding.Sampler.Handle,
            };
        }

        fixed (
            Sdl.GpuTextureSamplerBinding* nativeTextureSamplerBindingsPtr =
                nativeTextureSamplerBindings
        )
        {
            Sdl.BindGpuVertexSamplers(
                Handle,
                firstSlot,
                nativeTextureSamplerBindingsPtr,
                (uint)textureSamplerBindings.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified vertex storage textures to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the vertex storage textures to.</param>
    /// <param name="storageTextures">The vertex storage textures.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if storageTextures is <see langword="null"/>.</exception>
    public void BindVertexStorageTextures(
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
            Sdl.BindGpuVertexStorageTextures(
                Handle,
                firstSlot,
                nativeStorageTexturesPtr,
                (uint)storageTextures.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified vertex storage buffers to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the vertex storage buffers to.</param>
    /// <param name="storageBuffers">The vertex storage buffers.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if storageBuffers is <see langword="null"/>.</exception>
    public void BindVertexStorageBuffers(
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
            Sdl.BindGpuVertexStorageBuffers(
                Handle,
                firstSlot,
                nativeStorageBuffersPtr,
                (uint)storageBuffers.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified fragment samplers to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the fragment samplers to.</param>
    /// <param name="textureSamplerBindings">The fragment texture sampler bindings.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if textureSamplerBindings is <see langword="null"/>.</exception>
    public void BindFragmentSamplers(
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
            var binding = textureSamplerBindings.ElementAt(i);
            nativeTextureSamplerBindings[i] = new Sdl.GpuTextureSamplerBinding
            {
                Texture = binding.Texture.Handle,
                Sampler = binding.Sampler.Handle,
            };
        }

        fixed (
            Sdl.GpuTextureSamplerBinding* nativeTextureSamplerBindingsPtr =
                nativeTextureSamplerBindings
        )
        {
            Sdl.BindGpuFragmentSamplers(
                Handle,
                firstSlot,
                nativeTextureSamplerBindingsPtr,
                (uint)textureSamplerBindings.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified fragment storage textures to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the fragment storage textures to.</param>
    /// <param name="storageTextures">The fragment storage textures.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if storageTextures is <see langword="null"/>.</exception>
    public void BindFragmentStorageTextures(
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
            Sdl.BindGpuFragmentStorageTextures(
                Handle,
                firstSlot,
                nativeStorageTexturesPtr,
                (uint)storageTextures.Count
            );
        }
    }

    /// <summary>
    /// Binds the specified fragment storage buffers to the GPU render pass.
    /// </summary>
    /// <param name="firstSlot">The first slot to bind the fragment storage buffers to.</param>
    /// <param name="storageBuffers">The fragment storage buffers.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if storageBuffers is <see langword="null"/>.</exception>
    public void BindFragmentStorageBuffers(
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
            Sdl.BindGpuFragmentStorageBuffers(
                Handle,
                firstSlot,
                nativeStorageBuffersPtr,
                (uint)storageBuffers.Count
            );
        }
    }

    /// <summary>
    /// Draws indexed primitives using the specified GPU indexed primitives.
    /// </summary>
    /// <param name="indexedPrimitives">The GPU indexed primitives to draw.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void DrawIndexedPrimitives(GpuIndexedPrimitives indexedPrimitives)
    {
        ThrowIfDisposed();
        Sdl.DrawGpuIndexedPrimitives(
            Handle,
            indexedPrimitives.IndicesCount,
            indexedPrimitives.InstancesCount,
            indexedPrimitives.FirstIndex,
            indexedPrimitives.VertexOffset,
            indexedPrimitives.FirstInstance
        );
    }

    /// <summary>
    /// Draws primitives using the specified GPU primitives.
    /// </summary>
    /// <param name="primitives">The GPU primitives to draw.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    public void DrawPrimitives(GpuPrimitives primitives)
    {
        ThrowIfDisposed();
        Sdl.DrawGpuPrimitives(
            Handle,
            primitives.VerticesCount,
            primitives.InstancesCount,
            primitives.FirstVertex,
            primitives.FirstInstance
        );
    }

    /// <summary>
    /// Draws primitives indirectly using the specified GPU buffer.
    /// </summary>
    /// <param name="buffer">The GPU buffer containing the indirect draw commands.</param>
    /// <param name="offset">The offset into the buffer where the draw commands start.</param>
    /// <param name="drawCount">The number of draws to execute.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if buffer is <see langword="null"/>.</exception>
    public void DrawPrimitivesIndirect(GpuBuffer buffer, uint offset, uint drawCount)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(buffer);
        Sdl.DrawGpuPrimitivesIndirect(Handle, buffer.Handle, offset, drawCount);
    }

    /// <summary>
    /// Draws indexed primitives indirectly using the specified GPU buffer.
    /// </summary>
    /// <param name="buffer">The GPU buffer containing the indirect draw commands.</param>
    /// <param name="offset">The offset into the buffer where the draw commands start.</param>
    /// <param name="drawCount">The number of draws to execute.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the render pass has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if buffer is <see langword="null"/>.</exception>
    public void DrawIndexedPrimitivesIndirect(GpuBuffer buffer, uint offset, uint drawCount)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(buffer);
        Sdl.DrawGpuIndexedPrimitivesIndirect(Handle, buffer.Handle, offset, drawCount);
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
