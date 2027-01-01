using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a command buffer used to record GPU commands.
/// </summary>
public sealed unsafe class GpuCommandBuffer
{
    private readonly GpuDevice _device;

    /// <summary>
    /// Gets the native handle for the GPU command buffer.
    /// </summary>
    internal Sdl.GpuCommandBuffer* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuCommandBuffer"/> class.
    /// </summary>
    /// <param name="device">The GPU device associated with the command buffer.</param>
    /// <param name="handle">The native handle for the GPU command buffer.</param>
    internal GpuCommandBuffer(GpuDevice device, Sdl.GpuCommandBuffer* handle)
    {
        _device = device;
        Handle = handle;
    }

    /// <summary>
    /// Inserts a debug label into the command buffer.
    /// </summary>
    /// <param name="text">The text for the debug label.</param>
    /// <exception cref="ArgumentException">Thrown if the text is <see langword="null"/> or whitespace.</exception>
    public void InsertDebugLabel(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        var textPtr = Marshal.StringToCoTaskMemUTF8(text);
        try
        {
            Sdl.InsertGpuDebugLabel(Handle, (byte*)textPtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(textPtr);
        }
    }

    /// <summary>
    /// Pushes a debug group onto the command buffer.
    /// </summary>
    /// <param name="text">The text for the debug group.</param>
    /// <exception cref="ArgumentException">Thrown if the text is <see langword="null"/> or whitespace.</exception>
    public IDisposable PushDebugGroup(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        var textPtr = Marshal.StringToCoTaskMemUTF8(text);
        try
        {
            Sdl.PushGpuDebugGroup(Handle, (byte*)textPtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(textPtr);
        }

        return new DebugGroup(this);
    }

    /// <summary>
    /// Pushes vertex uniform data to the command buffer.
    /// </summary>
    /// <typeparam name="TUnmanaged">The type of the uniform data.</typeparam>
    /// <param name="slotIndex">The slot index for the uniform data.</param>
    /// <param name="data">The uniform data to push.</param>
    public void PushVertexUniformData<TUnmanaged>(uint slotIndex, ReadOnlySpan<TUnmanaged> data)
        where TUnmanaged : unmanaged
    {
        fixed (TUnmanaged* dataPtr = data)
        {
            Sdl.PushGpuVertexUniformData(
                Handle,
                slotIndex,
                dataPtr,
                (uint)(data.Length * sizeof(TUnmanaged))
            );
        }
    }

    /// <summary>
    /// Pushes fragment uniform data to the command buffer.
    /// </summary>
    /// <typeparam name="TUnmanaged">The type of the uniform data.</typeparam>
    /// <param name="slotIndex">The slot index for the uniform data.</param>
    /// <param name="data">The uniform data to push.</param>
    public void PushFragmentUniformData<TUnmanaged>(uint slotIndex, ReadOnlySpan<TUnmanaged> data)
        where TUnmanaged : unmanaged
    {
        fixed (TUnmanaged* dataPtr = data)
        {
            Sdl.PushGpuFragmentUniformData(
                Handle,
                slotIndex,
                dataPtr,
                (uint)(data.Length * sizeof(TUnmanaged))
            );
        }
    }

    /// <summary>
    /// Pushes compute uniform data to the command buffer.
    /// </summary>
    /// <typeparam name="TUnmanaged">The type of the uniform data.</typeparam>
    /// <param name="slotIndex">The slot index for the uniform data.</param>
    /// <param name="data">The uniform data to push.</param>
    public void PushComputeUniformData<TUnmanaged>(uint slotIndex, ReadOnlySpan<TUnmanaged> data)
        where TUnmanaged : unmanaged
    {
        fixed (TUnmanaged* dataPtr = data)
        {
            Sdl.PushGpuComputeUniformData(
                Handle,
                slotIndex,
                dataPtr,
                (uint)(data.Length * sizeof(TUnmanaged))
            );
        }
    }

    /// <summary>
    /// Begins a render pass with the specified color and depth-stencil target information.
    /// </summary>
    /// <param name="colorTargetInfos">The color target information for the render pass.</param>
    /// <param name="depthStencilTargetInfo">The depth-stencil target information for the render pass, if any.</param>
    /// <returns>A <see cref="GpuRenderPass"/> representing the begun render pass.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colorTargetInfos"/> is <see langword="null"/>.</exception>
    public GpuRenderPass BeginRenderPass(
        IReadOnlyCollection<GpuColorTargetInfo> colorTargetInfos,
        GpuDepthStencilTargetInfo? depthStencilTargetInfo = null
    )
    {
        ArgumentNullException.ThrowIfNull(colorTargetInfos);
        var nativeColorTargetInfos = new Sdl.GpuColorTargetInfo[colorTargetInfos.Count];
        for (var i = 0; i < colorTargetInfos.Count; i++)
        {
            var colorTargetInfo = colorTargetInfos.ElementAt(i);
            nativeColorTargetInfos[i] = new Sdl.GpuColorTargetInfo
            {
                Texture = colorTargetInfo.Texture.Handle,
                ClearColor = new Sdl.FColor
                {
                    R = colorTargetInfo.ClearColor.R / 255F,
                    G = colorTargetInfo.ClearColor.G / 255F,
                    B = colorTargetInfo.ClearColor.B / 255F,
                    A = colorTargetInfo.ClearColor.A / 255F,
                },
                LoadOperation = colorTargetInfo.LoadOperation,
                StoreOperation = colorTargetInfo.StoreOperation,
                MipLevel = colorTargetInfo.MipLevel,
                LayerOrDepthPlane = colorTargetInfo.LayerOrDepthPlane,
                Cycle = colorTargetInfo.Cycle ? (sbyte)1 : (sbyte)0,
                CycleResolveTexture = colorTargetInfo.CycleResolveTexture ? (sbyte)1 : (sbyte)0,
                ResolveLayer = colorTargetInfo.ResolveLayer,
                ResolveMipLevel = colorTargetInfo.ResolveMipLevel,
                ResolveTexture = colorTargetInfo.ResolveTexture is null
                    ? null
                    : colorTargetInfo.ResolveTexture.Handle,
            };
        }

        fixed (Sdl.GpuColorTargetInfo* nativeColorTargetInfosPtr = nativeColorTargetInfos)
        {
            if (depthStencilTargetInfo is null)
            {
                return new GpuRenderPass(
                    Sdl.BeginGpuRenderPass(
                        Handle,
                        nativeColorTargetInfosPtr,
                        (uint)nativeColorTargetInfos.Length,
                        null
                    )
                );
            }
            else
            {
                var nativeDepthStencilTargetInfo = new Sdl.GpuDepthStencilTargetInfo
                {
                    Texture = depthStencilTargetInfo.Texture.Handle,
                    ClearDepth = depthStencilTargetInfo.ClearDepth,
                    ClearStencil = depthStencilTargetInfo.ClearStencil,
                    LoadOperation = depthStencilTargetInfo.Operation.Load,
                    StoreOperation = depthStencilTargetInfo.Operation.Store,
                    MipLevel = depthStencilTargetInfo.MipLevel,
                    Cycle = depthStencilTargetInfo.Cycle ? (sbyte)1 : (sbyte)0,
                    Layer = depthStencilTargetInfo.Layer,
                    StencilLoadOperation = depthStencilTargetInfo.StencilOperation.Load,
                    StencilStoreOperation = depthStencilTargetInfo.StencilOperation.Store,
                };

                return new GpuRenderPass(
                    Sdl.BeginGpuRenderPass(
                        Handle,
                        nativeColorTargetInfosPtr,
                        (uint)nativeColorTargetInfos.Length,
                        &nativeDepthStencilTargetInfo
                    )
                );
            }
        }
    }

    /// <summary>
    /// Begins a compute pass with the specified storage texture and buffer bindings.
    /// </summary>
    /// <param name="storageTextureBindings">The storage texture bindings for the compute pass.</param>
    /// <param name="storageBufferBindings">The storage buffer bindings for the compute pass.</param>
    /// <returns>A <see cref="GpuComputePass"/> representing the begun compute pass.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="storageTextureBindings"/> or <paramref name="storageBufferBindings"/> is <see langword="null"/>.</exception>
    public GpuComputePass BeginComputePass(
        IReadOnlyCollection<GpuStorageTextureReadWriteBinding> storageTextureBindings,
        IReadOnlyCollection<GpuStorageBufferReadWriteBinding> storageBufferBindings
    )
    {
        ArgumentNullException.ThrowIfNull(storageTextureBindings);
        ArgumentNullException.ThrowIfNull(storageBufferBindings);
        var nativeStorageTextureBindings = new Sdl.GpuStorageTextureReadWriteBinding[
            storageTextureBindings.Count
        ];

        for (var i = 0; i < storageTextureBindings.Count; i++)
        {
            var binding = storageTextureBindings.ElementAt(i);
            nativeStorageTextureBindings[i] = new Sdl.GpuStorageTextureReadWriteBinding
            {
                Texture = binding.Texture.Handle,
                MipLevel = binding.MipLevel,
                Layer = binding.Layer,
                Cycle = binding.Cycle ? (sbyte)1 : (sbyte)0,
            };
        }
        var nativeStorageBufferBindings = new Sdl.GpuStorageBufferReadWriteBinding[
            storageBufferBindings.Count
        ];

        for (var i = 0; i < storageBufferBindings.Count; i++)
        {
            var binding = storageBufferBindings.ElementAt(i);
            nativeStorageBufferBindings[i] = new Sdl.GpuStorageBufferReadWriteBinding
            {
                Buffer = binding.Buffer.Handle,
                Cycle = binding.Cycle ? (sbyte)1 : (sbyte)0,
            };
        }

        fixed (
            Sdl.GpuStorageTextureReadWriteBinding* nativeStorageTextureBindingsPtr =
                nativeStorageTextureBindings
        )
        fixed (
            Sdl.GpuStorageBufferReadWriteBinding* nativeStorageBufferBindingsPtr =
                nativeStorageBufferBindings
        )
        {
            return new GpuComputePass(
                Sdl.BeginGpuComputePass(
                    Handle,
                    nativeStorageTextureBindingsPtr,
                    (uint)storageTextureBindings.Count,
                    nativeStorageBufferBindingsPtr,
                    (uint)storageBufferBindings.Count
                )
            );
        }
    }

    /// <summary>
    /// Begins a copy pass.
    /// </summary>
    /// <returns>A <see cref="GpuCopyPass"/> representing the begun copy pass.</returns>
    public GpuCopyPass BeginCopyPass() => new(Sdl.BeginGpuCopyPass(Handle));

    /// <summary>
    /// Generates mipmaps for the specified texture.
    /// </summary>
    /// <param name="texture">The texture for which to generate mipmaps.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="texture"/> is <see langword="null"/>.</exception>
    public void GenerateMipmapsForTexture(GpuTexture texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        Sdl.GenerateMipmapsForGpuTexture(Handle, texture.Handle);
    }

    /// <summary>
    /// Blits a texture according to the specified blit information.
    /// </summary>
    /// <param name="info">The blit information.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="info"/> is <see langword="null"/>.</exception>
    public void BlitTexture(GpuBlitInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);
        var nativeBlitRegionSource = new Sdl.GpuBlitRegion
        {
            Texture = info.Source.Texture.Handle,
            MipLevel = info.Source.MipLevel,
            LayerOrDepthPlane = info.Source.LayerOrDepthPlane,
            X = (uint)info.Source.Position.X,
            Y = (uint)info.Source.Position.Y,
            W = (uint)info.Source.Size.Width,
            H = (uint)info.Source.Size.Height,
        };

        var nativeBlitRegionDestination = new Sdl.GpuBlitRegion
        {
            Texture = info.Destination.Texture.Handle,
            MipLevel = info.Destination.MipLevel,
            LayerOrDepthPlane = info.Destination.LayerOrDepthPlane,
            X = (uint)info.Destination.Position.X,
            Y = (uint)info.Destination.Position.Y,
            W = (uint)info.Destination.Size.Width,
            H = (uint)info.Destination.Size.Height,
        };

        var nativeInfo = new Sdl.GpuBlitInfo
        {
            Source = nativeBlitRegionSource,
            Destination = nativeBlitRegionDestination,
            LoadOperation = info.LoadOperation,
            Filter = info.Filter,
            FlipMode = info.FlipMode,
            ClearColor = new Sdl.FColor
            {
                R = info.ClearColor.R / 255F,
                G = info.ClearColor.G / 255F,
                B = info.ClearColor.B / 255F,
                A = info.ClearColor.A / 255F,
            },
            Cycle = info.Cycle ? (sbyte)1 : (sbyte)0,
        };

        Sdl.BlitGpuTexture(Handle, in nativeInfo);
    }

    /// <summary>
    /// Submits the GPU command buffer for execution.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if submission fails.</exception>
    public void Submit()
    {
        if (!Sdl.SubmitGpuCommandBuffer(Handle))
        {
            throw new InvalidOperationException(
                $"Failed to submit GPU command buffer: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to submit the GPU command buffer for execution.
    /// </summary>
    /// <param name="error">The error message if submission fails.</param>
    /// <returns><see langword="true"/> if submission succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TrySubmit(out string? error)
    {
        try
        {
            Submit();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Submits the GPU command buffer and acquires a fence for synchronization.
    /// </summary>
    /// <returns>A <see cref="GpuFence"/> representing the acquired fence.</returns>
    /// <exception cref="InvalidOperationException">Thrown if submission or fence acquisition fails.</exception>
    public GpuFence SubmitAndAcquireFence()
    {
        var fenceHandle = Sdl.SubmitGpuCommandBufferAndAcquireFence(Handle);
        return fenceHandle is null
            ? throw new InvalidOperationException(
                $"Failed to submit GPU command buffer and acquire fence: {Sdl.GetError()}."
            )
            : new GpuFence(_device, fenceHandle);
    }

    /// <summary>
    /// Attempts to submit the GPU command buffer and acquire a fence for synchronization.
    /// </summary>
    /// <param name="fence">The acquired fence if submission succeeds.</param>
    /// <param name="error">The error message if submission fails.</param>
    /// <returns><see langword="true"/> if submission and fence acquisition succeed; otherwise, <see langword="false"/>.</returns>
    public bool TrySubmitAndAcquireFence(out GpuFence? fence, out string? error)
    {
        try
        {
            fence = SubmitAndAcquireFence();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            fence = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Cancels the GPU command buffer.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if cancellation fails.</exception>
    public void Cancel()
    {
        if (!Sdl.CancelGpuCommandBuffer(Handle))
        {
            throw new InvalidOperationException(
                $"Failed to cancel GPU command buffer: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to cancel the GPU command buffer.
    /// </summary>
    /// <param name="error">The error message if cancellation fails.</param>
    /// <returns><see langword="true"/> if cancellation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryCancel(out string? error)
    {
        try
        {
            Cancel();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private sealed class DebugGroup(GpuCommandBuffer commandBuffer) : IDisposable
    {
        private readonly GpuCommandBuffer _commandBuffer = commandBuffer;

        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Sdl.PopGpuDebugGroup(_commandBuffer.Handle);
        }
    }
}
