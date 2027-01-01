using System.Drawing;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU device used for rendering and compute operations.
/// </summary>
public sealed unsafe class GpuDevice : IDisposable
{
    private Window? _claimedWindow;
    private bool _disposed;

    /// <summary>
    /// Gets the supported shader formats for the GPU device.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    public GpuShaderFormats ShaderFormats
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetGpuShaderFormats(Handle);
        }
    }

    /// <summary>
    /// Gets the native handle of the GPU device.
    /// </summary>
    internal Sdl.GpuDevice* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuDevice"/> class with the specified native handle.
    /// </summary>
    /// <param name="handle">The native handle of the GPU device.</param>
    internal GpuDevice(Sdl.GpuDevice* handle) => Handle = handle;

    /// <summary>
    /// Creates a new GPU device with the specified shader formats, debug mode, and optional name.
    /// </summary>
    /// <param name="formats">The shader formats supported by the GPU device.</param>
    /// <param name="debugMode">Indicates whether the GPU device should be created in debug mode.</param>
    /// <param name="name">The optional name of the GPU device.</param>
    /// <returns>The created <see cref="GpuDevice"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU device cannot be created.</exception>
    public static GpuDevice Create(GpuShaderFormats formats, bool debugMode, string? name = null)
    {
        Sdl.GpuDevice* handle;
        if (name is null)
        {
            handle = Sdl.CreateGpuDevice(formats, debugMode, null);
        }
        else
        {
            var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
            try
            {
                handle = Sdl.CreateGpuDevice(formats, debugMode, namePtr);
            }
            finally
            {
                Marshal.FreeCoTaskMem((nint)namePtr);
            }
        }

        return handle is null
            ? throw new InvalidOperationException($"Unable to create GPU device: {Sdl.GetError()}.")
            : new GpuDevice(handle);
    }

    /// <summary>
    /// Tries to create a new GPU device with the specified shader formats, debug mode, and optional name.
    /// </summary>
    /// <param name="formats">The shader formats supported by the GPU device.</param>
    /// <param name="debugMode">Indicates whether the GPU device should be created in debug mode.</param>
    /// <param name="name">The optional name of the GPU device.</param>
    /// <param name="device">The created GPU device if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the GPU device was successfully created; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(
        GpuShaderFormats formats,
        bool debugMode,
        string? name,
        out GpuDevice? device,
        out string? error
    )
    {
        try
        {
            device = Create(formats, debugMode, name);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            device = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Disposes the GPU device and releases any associated resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_claimedWindow is not null)
        {
            Sdl.ReleaseWindowFromGpuDevice(Handle, _claimedWindow.Handle);
            _claimedWindow = null;
        }

        Sdl.DestroyGpuDevice(Handle);
    }

    /// <summary>
    /// Gets the name of the GPU device.
    /// </summary>
    /// <returns>The name of the GPU device.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GPU device name cannot be retrieved.</exception>
    public string GetName()
    {
        ThrowIfDisposed();
        var namePtr = Sdl.GetGpuDeviceDriver(Handle);
        return namePtr is null
            ? throw new InvalidOperationException(
                $"Unable to get GPU device name: {Sdl.GetError()}."
            )
            : Marshal.PtrToStringUTF8((nint)namePtr) ?? string.Empty;
    }

    /// <summary>
    /// Tries to get the name of the GPU device.
    /// </summary>
    /// <param name="name">The name of the GPU device if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if retrieval fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the GPU device name was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetName(out string? name, out string? error)
    {
        try
        {
            name = GetName();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            name = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the property group associated with the GPU device.
    /// </summary>
    /// <returns>The property group associated with the GPU device.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GPU device properties cannot be retrieved.</exception>
    public GpuDevicePropertyGroup GetProperties()
    {
        ThrowIfDisposed();
        var id = Sdl.GetGpuDeviceProperties(Handle);
        return id == 0
            ? throw new InvalidOperationException(
                $"Unable to get GPU device properties: {Sdl.GetError()}."
            )
            : new GpuDevicePropertyGroup(id);
    }

    /// <summary>
    /// Tries to get the property group associated with the GPU device.
    /// </summary>
    /// <param name="properties">The GPU device property group if retrieval succeeds; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if retrieval fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the properties were retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProperties(out GpuDevicePropertyGroup? properties, out string? error)
    {
        try
        {
            properties = GetProperties();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            properties = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a compute pipeline for the GPU device.
    /// </summary>
    /// <param name="info">The compute pipeline creation information.</param>
    /// <returns>The created <see cref="GpuComputePipeline"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the compute pipeline cannot be created.</exception>
    public GpuComputePipeline CreateComputePipeline(GpuComputePipelineCreateInfo info)
    {
        ThrowIfDisposed();
        var entryPointPtr = (byte*)Marshal.StringToCoTaskMemUTF8(info.EntryPoint);
        try
        {
            fixed (byte* codePtr = info.Code.ToArray())
            {
                var nativeInfo = new Sdl.GpuComputePipelineCreateInfo
                {
                    CodeSize = (uint)info.Code.Count,
                    Code = codePtr,
                    EntryPoint = entryPointPtr,
                    Format = info.Format,
                    NumSamplers = info.SamplersCount,
                    NumReadOnlyStorageTextures = info.ReadOnlyStorageTexturesCount,
                    NumReadWriteStorageTextures = info.ReadWriteStorageTexturesCount,
                    NumReadWriteStorageBuffers = info.ReadWriteStorageBuffersCount,
                    NumUniformBuffers = info.UniformBuffersCount,
                    ThreadCountX = info.ThreadCount.X,
                    ThreadCountY = info.ThreadCount.Y,
                    ThreadCountZ = info.ThreadCount.Z,
                    Props = info.Properties is null ? 0 : info.Properties.ID,
                };

                var handle = Sdl.CreateGpuComputePipeline(Handle, in nativeInfo);
                return handle is null
                    ? throw new InvalidOperationException(
                        $"Failed to create GPU compute pipeline: {Sdl.GetError()}."
                    )
                    : new GpuComputePipeline(this, handle);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)entryPointPtr);
        }
    }

    /// <summary>
    /// Tries to create a compute pipeline for the GPU device.
    /// </summary>
    /// <param name="info">The compute pipeline creation information.</param>
    /// <param name="pipeline">The created compute pipeline if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the compute pipeline was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateComputePipeline(
        GpuComputePipelineCreateInfo info,
        out GpuComputePipeline? pipeline,
        out string? error
    )
    {
        try
        {
            pipeline = CreateComputePipeline(info);
            error = null;
            return true;
        }
        catch (InvalidOperationException ex)
        {
            pipeline = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a graphics pipeline for the GPU device.
    /// </summary>
    /// <param name="info">The graphics pipeline creation information.</param>
    /// <returns>The created <see cref="GpuGraphicsPipeline"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the graphics pipeline cannot be created.</exception>
    public GpuGraphicsPipeline CreateGraphicsPipeline(GpuGraphicsPipelineCreateInfo info)
    {
        ThrowIfDisposed();
        var nativeVertexBufferDescriptions = new Sdl.GpuVertexBufferDescription[
            info.VertexInputState.VertexBufferDescriptions.Count
        ];

        for (int i = 0; i < nativeVertexBufferDescriptions.Length; i++)
        {
            nativeVertexBufferDescriptions[i].Slot = info
                .VertexInputState.VertexBufferDescriptions.ElementAt(i)
                .Slot;
            nativeVertexBufferDescriptions[i].Pitch = info
                .VertexInputState.VertexBufferDescriptions.ElementAt(i)
                .Pitch;
            nativeVertexBufferDescriptions[i].InputRate = info
                .VertexInputState.VertexBufferDescriptions.ElementAt(i)
                .InputRate;
            nativeVertexBufferDescriptions[i].InstanceStepRate = info
                .VertexInputState.VertexBufferDescriptions.ElementAt(i)
                .InstanceStepRate;
        }

        var nativeVertexAttributes = new Sdl.GpuVertexAttribute[
            info.VertexInputState.VertexAttributes.Count
        ];

        for (var i = 0; i < info.VertexInputState.VertexAttributes.Count; i++)
        {
            nativeVertexAttributes[i] = new Sdl.GpuVertexAttribute
            {
                Format = info.VertexInputState.VertexAttributes.ElementAt(i).Format,
                Offset = info.VertexInputState.VertexAttributes.ElementAt(i).Offset,
                Location = info.VertexInputState.VertexAttributes.ElementAt(i).Location,
            };
        }

        var nativeRasterizerState = new Sdl.GpuRasterizerState
        {
            FillMode = info.RasterizerState.FillMode,
            CullMode = info.RasterizerState.CullMode,
            FrontFace = info.RasterizerState.FrontFace,
            DepthBiasConstantFactor = info.RasterizerState.DepthBiasConstantFactor,
            DepthBiasClamp = info.RasterizerState.DepthBiasClamp,
            DepthBiasSlopeFactor = info.RasterizerState.DepthBiasSlopeFactor,
            EnableDepthBias = info.RasterizerState.EnableDepthBias ? (sbyte)1 : (sbyte)0,
            EnableDepthClip = info.RasterizerState.EnableDepthClip ? (sbyte)1 : (sbyte)0,
        };

        var nativeMultisampleState = new Sdl.GpuMultisampleState
        {
            SampleCount = info.MultisampleState.SampleCount,
            SampleMask = info.MultisampleState.SampleMask,
            EnableMask = info.MultisampleState.EnableMask ? (sbyte)1 : (sbyte)0,
            EnableAlphaToCoverage = info.MultisampleState.EnableAlphaToCoverage
                ? (sbyte)1
                : (sbyte)0,
        };

        var nativeBackStencilState = new Sdl.GpuStencilOperationState
        {
            FailOperation = info.DepthStencilState.BackStencilState.FailOperation,
            PassOperation = info.DepthStencilState.BackStencilState.PassOperation,
            DepthFailOperation = info.DepthStencilState.BackStencilState.DepthFailOperation,
            CompareOperation = info.DepthStencilState.BackStencilState.CompareOperation,
        };

        var nativeFrontStencilState = new Sdl.GpuStencilOperationState
        {
            FailOperation = info.DepthStencilState.FrontStencilState.FailOperation,
            PassOperation = info.DepthStencilState.FrontStencilState.PassOperation,
            DepthFailOperation = info.DepthStencilState.FrontStencilState.DepthFailOperation,
            CompareOperation = info.DepthStencilState.FrontStencilState.CompareOperation,
        };

        var nativeDepthStencilState = new Sdl.GpuDepthStencilState
        {
            CompareOperation = info.DepthStencilState.CompareOperation,
            BackStencilState = nativeBackStencilState,
            FrontStencilState = nativeFrontStencilState,
            CompareMask = info.DepthStencilState.CompareMask,
            WriteMask = info.DepthStencilState.WriteMask,
            EnableDepthTest = info.DepthStencilState.EnableDepthTest ? (sbyte)1 : (sbyte)0,
            EnableDepthWrite = info.DepthStencilState.EnableDepthWrite ? (sbyte)1 : (sbyte)0,
            EnableStencilTest = info.DepthStencilState.EnableStencilTest ? (sbyte)1 : (sbyte)0,
        };

        var nativeColorTargetDescriptions = new Sdl.GpuColorTargetDescription[
            info.TargetInfo.ColorTargetDescriptions.Count
        ];

        for (var i = 0; i < info.TargetInfo.ColorTargetDescriptions.Count; i++)
        {
            var nativeBlendState = new Sdl.GpuColorTargetBlendState
            {
                SrcColorBlendFactor = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.ColorBlend.Source,
                DstColorBlendFactor = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.ColorBlend.Destination,
                ColorBlendOperation = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.ColorBlend.Operation,
                SrcAlphaBlendFactor = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.AlphaBlend.Source,
                DstAlphaBlendFactor = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.AlphaBlend.Destination,
                AlphaBlendOperation = info
                    .TargetInfo.ColorTargetDescriptions.ElementAt(i)
                    .BlendState.AlphaBlend.Operation,
            };

            nativeColorTargetDescriptions[i] = new Sdl.GpuColorTargetDescription
            {
                Format = info.TargetInfo.ColorTargetDescriptions.ElementAt(i).Format,
                BlendState = nativeBlendState,
            };
        }

        fixed (
            Sdl.GpuVertexBufferDescription* nativeVertexBufferDescriptionsPtr =
                nativeVertexBufferDescriptions
        )
        fixed (Sdl.GpuVertexAttribute* nativeVertexAttributesPtr = nativeVertexAttributes)
        fixed (
            Sdl.GpuColorTargetDescription* nativeColorTargetDescriptionsPtr =
                nativeColorTargetDescriptions
        )
        {
            var nativeVertexInputState = new Sdl.GpuVertexInputState
            {
                VertexBufferDescriptions = nativeVertexBufferDescriptionsPtr,
                NumVertexBuffers = (uint)nativeVertexBufferDescriptions.Length,
                VertexAttributes = nativeVertexAttributesPtr,
                NumVertexAttributes = (uint)nativeVertexAttributes.Length,
            };

            var nativeTargetInfo = new Sdl.GpuGraphicsPipelineTargetInfo
            {
                ColorTargetDescriptions = nativeColorTargetDescriptionsPtr,
                NumColorTargets = (uint)nativeColorTargetDescriptions.Length,
                DepthStencilFormat = info.TargetInfo.DepthStencilFormat,
                HasDepthStenctilTarget = info.TargetInfo.HasDepthStencilTarget
                    ? (sbyte)1
                    : (sbyte)0,
            };

            var nativeInfo = new Sdl.GpuGraphicsPipelineCreateInfo
            {
                VertexShader = info.VertexShader.Handle,
                FragmentShader = info.FragmentShader.Handle,
                VertexInputState = nativeVertexInputState,
                PrimitiveType = info.PrimitiveType,
                RasterizerState = nativeRasterizerState,
                MultisampleState = nativeMultisampleState,
                DepthStencilState = nativeDepthStencilState,
                TargetInfo = nativeTargetInfo,
                Props = info.Properties is null ? 0 : info.Properties.ID,
            };

            var handle = Sdl.CreateGpuGraphicsPipeline(Handle, in nativeInfo);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Failed to create GPU graphics pipeline: {Sdl.GetError()}."
                )
                : new GpuGraphicsPipeline(this, handle);
        }
    }

    /// <summary>
    /// Tries to create a graphics pipeline for the GPU device.
    /// </summary>
    /// <param name="info">The graphics pipeline creation information.</param>
    /// <param name="pipeline">The created graphics pipeline if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the graphics pipeline was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateGraphicsPipeline(
        GpuGraphicsPipelineCreateInfo info,
        out GpuGraphicsPipeline? pipeline,
        out string? errorMessage
    )
    {
        try
        {
            pipeline = CreateGraphicsPipeline(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            pipeline = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a sampler for the GPU device.
    /// </summary>
    /// <param name="info">The sampler creation information.</param>
    /// <returns>The created <see cref="GpuSampler"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the sampler cannot be created.</exception>
    public GpuSampler CreateSampler(GpuSamplerCreateInfo info)
    {
        ThrowIfDisposed();
        var nativeInfo = new Sdl.GpuSamplerCreateInfo
        {
            MinFilter = info.MinFilter,
            MagFilter = info.MagFilter,
            MipmapMode = info.MipmapMode,
            CompareOperation = info.CompareOperation,
            AddressModeU = info.AddressMode.U,
            AddressModeV = info.AddressMode.V,
            AddressModeW = info.AddressMode.W,
            MipLodBias = info.MipLodBias,
            MaxAnisotropy = info.MaxAnisotropy,
            MinLod = info.MinLod,
            MaxLod = info.MaxLod,
            EnableAnisotropy = info.EnableAnisotropy ? (sbyte)1 : (sbyte)0,
            EnableCompare = info.EnableCompare ? (sbyte)1 : (sbyte)0,
            Props = info.Properties is null ? 0 : info.Properties.ID,
        };

        var handle = Sdl.CreateGpuSampler(Handle, in nativeInfo);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to create GPU sampler: {Sdl.GetError()}."
            )
            : new GpuSampler(this, handle);
    }

    /// <summary>
    /// Tries to create a sampler for the GPU device.
    /// </summary>
    /// <param name="info">The sampler creation information.</param>
    /// <param name="sampler">The created sampler if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the sampler was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateSampler(
        GpuSamplerCreateInfo info,
        out GpuSampler? sampler,
        out string? errorMessage
    )
    {
        try
        {
            sampler = CreateSampler(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            sampler = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a shader for the GPU device.
    /// </summary>
    /// <param name="info">The shader creation information.</param>
    /// <returns>The created <see cref="GpuShader"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the shader cannot be created.</exception>
    public GpuShader CreateShader(GpuShaderCreateInfo info)
    {
        ThrowIfDisposed();
        var entryPointPtr = (byte*)Marshal.StringToCoTaskMemUTF8(info.EntryPoint);
        try
        {
            fixed (byte* codePtr = info.Code.ToArray())
            {
                var nativeInfo = new Sdl.GpuShaderCreateInfo
                {
                    Code = codePtr,
                    CodeSize = (uint)info.Code.Count,
                    EntryPoint = entryPointPtr,
                    Format = info.Format,
                    Stage = info.Stage,
                    NumSamplers = info.SamplersCount,
                    NumStorageTextures = info.StorageTexturesCount,
                    NumStorageBuffers = info.StorageBuffersCount,
                    NumUniformBuffers = info.UniformBuffersCount,
                    Props = info.Properties is null ? 0 : info.Properties.ID,
                };

                var handle = Sdl.CreateGpuShader(Handle, in nativeInfo);
                return handle is null
                    ? throw new InvalidOperationException(
                        $"Failed to create GPU shader: {Sdl.GetError()}."
                    )
                    : new GpuShader(this, handle);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)entryPointPtr);
        }
    }

    /// <summary>
    /// Tries to create a shader for the GPU device.
    /// </summary>
    /// <param name="info">The shader creation information.</param>
    /// <param name="shader">The created shader if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the shader was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateShader(
        GpuShaderCreateInfo info,
        out GpuShader? shader,
        out string? errorMessage
    )
    {
        try
        {
            shader = CreateShader(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            shader = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a texture for the GPU device.
    /// </summary>
    /// <param name="info">The texture creation information.</param>
    /// <returns>The created <see cref="GpuTexture"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the texture cannot be created.</exception>
    public GpuTexture CreateTexture(GpuTextureCreateInfo info)
    {
        ThrowIfDisposed();
        var nativeInfo = new Sdl.GpuTextureCreateInfo
        {
            Type = info.Type,
            Format = info.Format,
            Usage = info.Usage,
            Width = (uint)info.Size.Width,
            Height = (uint)info.Size.Height,
            LayerCountOrDepth = info.LayerCountOrDepth,
            NumLevels = info.LevelsCount,
            SampleCount = info.SampleCount,
            Props = info.Properties is null ? 0 : info.Properties.ID,
        };

        var handle = Sdl.CreateGpuTexture(Handle, in nativeInfo);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to create GPU texture: {Sdl.GetError()}."
            )
            : new GpuTexture(this, handle);
    }

    /// <summary>
    /// Tries to create a texture for the GPU device.
    /// </summary>
    /// <param name="info">The texture creation information.</param>
    /// <param name="texture">The created texture if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the texture was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateTexture(
        GpuTextureCreateInfo info,
        out GpuTexture? texture,
        out string? errorMessage
    )
    {
        try
        {
            texture = CreateTexture(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            texture = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a buffer for the GPU device.
    /// </summary>
    /// <param name="info">The buffer creation information.</param>
    /// <returns>The created <see cref="GpuBuffer"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the buffer cannot be created.</exception>
    public GpuBuffer CreateBuffer(GpuBufferCreateInfo info)
    {
        ThrowIfDisposed();
        var nativeInfo = new Sdl.GpuBufferCreateInfo
        {
            Size = info.Size,
            Usage = info.Usage,
            Props = info.Properties is null ? 0 : info.Properties.ID,
        };

        var handle = Sdl.CreateGpuBuffer(Handle, in nativeInfo);
        return handle is null
            ? throw new InvalidOperationException($"Failed to create GPU buffer: {Sdl.GetError()}.")
            : new GpuBuffer(this, handle);
    }

    /// <summary>
    /// Tries to create a buffer for the GPU device.
    /// </summary>
    /// <param name="info">The buffer creation information.</param>
    /// <param name="buffer">The created buffer if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the buffer was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateBuffer(
        GpuBufferCreateInfo info,
        out GpuBuffer? buffer,
        out string? errorMessage
    )
    {
        try
        {
            buffer = CreateBuffer(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            buffer = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a transfer buffer for the GPU device.
    /// </summary>
    /// <param name="info">The transfer buffer creation information.</param>
    /// <returns>The created <see cref="GpuTransferBuffer"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the transfer buffer cannot be created.</exception>
    public GpuTransferBuffer CreateTransferBuffer(GpuTransferBufferCreateInfo info)
    {
        ThrowIfDisposed();
        var nativeInfo = new Sdl.GpuTransferBufferCreateInfo
        {
            Usage = info.Usage,
            Size = info.Size,
            Props = info.Properties is null ? 0 : info.Properties.ID,
        };

        var handle = Sdl.CreateGpuTransferBuffer(Handle, in nativeInfo);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to create GPU transfer buffer: {Sdl.GetError()}."
            )
            : new GpuTransferBuffer(this, handle);
    }

    /// <summary>
    /// Tries to create a transfer buffer for the GPU device.
    /// </summary>
    /// <param name="info">The transfer buffer creation information.</param>
    /// <param name="buffer">The created transfer buffer if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if creation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the transfer buffer was created; otherwise, <see langword="false"/>.</returns>
    public bool TryCreateTransferBuffer(
        GpuTransferBufferCreateInfo info,
        out GpuTransferBuffer? buffer,
        out string? errorMessage
    )
    {
        try
        {
            buffer = CreateTransferBuffer(info);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            buffer = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the name of a GPU buffer.
    /// </summary>
    /// <param name="buffer">The GPU buffer whose name should be set.</param>
    /// <param name="name">The name to assign to the GPU buffer.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="name"/> is <see langword="null"/> or whitespace.</exception>
    public void SetBufferName(GpuBuffer buffer, string name)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            Sdl.SetGpuBufferName(Handle, buffer.Handle, (byte*)namePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(namePtr);
        }
    }

    /// <summary>
    /// Sets the name of a GPU texture.
    /// </summary>
    /// <param name="texture">The GPU texture whose name should be set.</param>
    /// <param name="name">The name to assign to the GPU texture.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="texture"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="name"/> is <see langword="null"/> or whitespace.</exception>
    public void SetTextureName(GpuTexture texture, string name)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(texture);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            Sdl.SetGpuTextureName(Handle, texture.Handle, (byte*)namePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(namePtr);
        }
    }

    /// <summary>
    /// Acquires a command buffer from the GPU device.
    /// </summary>
    /// <returns>The acquired <see cref="GpuCommandBuffer"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a command buffer cannot be acquired.</exception>
    public GpuCommandBuffer AcquireCommandBuffer()
    {
        ThrowIfDisposed();
        var handle = Sdl.AcquireGpuCommandBuffer(Handle);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to acquire GPU command buffer: {Sdl.GetError()}."
            )
            : new GpuCommandBuffer(this, handle);
    }

    /// <summary>
    /// Tries to acquire a command buffer from the GPU device.
    /// </summary>
    /// <param name="commandBuffer">The acquired command buffer if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="errorMessage">The error message if acquisition fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if a command buffer was acquired; otherwise, <see langword="false"/>.</returns>
    public bool TryAcquireCommandBuffer(
        out GpuCommandBuffer? commandBuffer,
        out string? errorMessage
    )
    {
        try
        {
            commandBuffer = AcquireCommandBuffer();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            commandBuffer = null;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Maps a transfer buffer into CPU-accessible memory.
    /// </summary>
    /// <typeparam name="TUnmanaged">The type of data stored in the transfer buffer.</typeparam>
    /// <param name="transferBuffer">The transfer buffer to map.</param>
    /// <param name="cycle">Whether the transfer buffer may be cycled if it is in use.</param>
    /// <returns>The map for accessing the transfer buffer memory.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="transferBuffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the transfer buffer cannot be mapped.</exception>
    public GpuMap MapTransferBuffer<TUnmanaged>(GpuTransferBuffer transferBuffer, bool cycle)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(transferBuffer);
        var ptr = Sdl.MapGpuTransferBuffer(Handle, transferBuffer.Handle, cycle);
        return ptr is null
            ? throw new InvalidOperationException(
                $"Failed to map GPU transfer buffer: {Sdl.GetError()}."
            )
            : new GpuMap(this, transferBuffer, ptr);
    }

    /// <summary>
    /// Checks whether a claimed window supports the specified swapchain composition.
    /// </summary>
    /// <param name="swapchainComposition">The swapchain composition to check.</param>
    /// <returns><see langword="true"/> if the composition is supported; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed for the GPU device.</exception>
    public bool WindowSupportsSwapchainComposition(GpuSwapchainComposition swapchainComposition)
    {
        ThrowIfDisposed();
        return _claimedWindow is null
            ? throw new InvalidOperationException("No window has been claimed for this GPU device.")
            : Sdl.WindowSupportsGpuSwapchainComposition(
                Handle,
                _claimedWindow.Handle,
                swapchainComposition
            );
    }

    /// <summary>
    /// Tries to determine whether a claimed window supports the specified swapchain composition.
    /// </summary>
    /// <param name="swapchainComposition">The swapchain composition to check.</param>
    /// <param name="result"><see langword="true"/> if the composition is supported; otherwise, <see langword="false"/>.</param>
    /// <param name="errorMessage">The error message if the check fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the check succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryWindowSupportsSwapchainComposition(
        GpuSwapchainComposition swapchainComposition,
        out bool result,
        out string? errorMessage
    )
    {
        try
        {
            result = WindowSupportsSwapchainComposition(swapchainComposition);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            result = false;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Checks whether a claimed window supports the specified present mode.
    /// </summary>
    /// <param name="presentMode">The present mode to check.</param>
    /// <returns><see langword="true"/> if the present mode is supported; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed for the GPU device.</exception>
    public bool WindowSupportsPresentMode(GpuPresentMode presentMode)
    {
        ThrowIfDisposed();
        return _claimedWindow is null
            ? throw new InvalidOperationException("No window has been claimed for this GPU device.")
            : Sdl.WindowSupportsGpuPresentMode(Handle, _claimedWindow.Handle, presentMode);
    }

    /// <summary>
    /// Tries to determine whether a claimed window supports the specified present mode.
    /// </summary>
    /// <param name="presentMode">The present mode to check.</param>
    /// <param name="result"><see langword="true"/> if the present mode is supported; otherwise, <see langword="false"/>.</param>
    /// <param name="errorMessage">The error message if the check fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the check succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryWindowSupportsPresentMode(
        GpuPresentMode presentMode,
        out bool result,
        out string? errorMessage
    )
    {
        try
        {
            result = WindowSupportsPresentMode(presentMode);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            result = false;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Claims a window for use by the GPU device.
    /// </summary>
    /// <param name="window">The window to claim.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="window"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be claimed.</exception>
    public void ClaimWindow(Window window)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(window);
        if (!Sdl.ClaimWindowForGpuDevice(Handle, window.Handle))
        {
            throw new InvalidOperationException(
                $"Failed to claim window for GPU device: {Sdl.GetError()}."
            );
        }

        _claimedWindow = window;
    }

    /// <summary>
    /// Tries to claim a window for use by the GPU device.
    /// </summary>
    /// <param name="window">The window to claim.</param>
    /// <param name="errorMessage">The error message if claiming fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the window was claimed; otherwise, <see langword="false"/>.</returns>
    public bool TryClaimWindow(Window window, out string? errorMessage)
    {
        try
        {
            ClaimWindow(window);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the composition and present mode for the claimed window swapchain.
    /// </summary>
    /// <param name="swapchainComposition">The swapchain composition to use.</param>
    /// <param name="presentMode">The present mode to use.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed or the parameters cannot be set.</exception>
    public void SetSwapchainParameters(
        GpuSwapchainComposition swapchainComposition,
        GpuPresentMode presentMode
    )
    {
        ThrowIfDisposed();
        if (_claimedWindow is null)
        {
            throw new InvalidOperationException("No window has been claimed for this GPU device.");
        }

        if (
            !Sdl.SetGpuSwapchainParameters(
                Handle,
                _claimedWindow.Handle,
                swapchainComposition,
                presentMode
            )
        )
        {
            throw new InvalidOperationException(
                $"Failed to set swapchain parameters for GPU device: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the composition and present mode for the claimed window swapchain.
    /// </summary>
    /// <param name="swapchainComposition">The swapchain composition to use.</param>
    /// <param name="presentMode">The present mode to use.</param>
    /// <param name="errorMessage">The error message if setting the parameters fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the parameters were set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetSwapchainParameters(
        GpuSwapchainComposition swapchainComposition,
        GpuPresentMode presentMode,
        out string? errorMessage
    )
    {
        try
        {
            SetSwapchainParameters(swapchainComposition, presentMode);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the number of frames in flight allowed for the GPU device.
    /// </summary>
    /// <param name="allowedFramesInFlight">The maximum number of frames in flight.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the allowed frame count cannot be set.</exception>
    public void SetAllowedFramesInFlight(uint allowedFramesInFlight)
    {
        ThrowIfDisposed();
        if (!Sdl.SetGpuAllowedFramesInFlight(Handle, allowedFramesInFlight))
        {
            throw new InvalidOperationException(
                $"Failed to set allowed frames in flight for GPU device: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the number of frames in flight allowed for the GPU device.
    /// </summary>
    /// <param name="allowedFramesInFlight">The maximum number of frames in flight.</param>
    /// <param name="errorMessage">The error message if setting the frame count fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the frame count was set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetAllowedFramesInFlight(uint allowedFramesInFlight, out string? errorMessage)
    {
        try
        {
            SetAllowedFramesInFlight(allowedFramesInFlight);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the texture format of the claimed window swapchain.
    /// </summary>
    /// <returns>The swapchain texture format.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed for the GPU device.</exception>
    public GpuTextureFormat GetSwapchainTextureFormat()
    {
        ThrowIfDisposed();
        return _claimedWindow is null
            ? throw new InvalidOperationException("No window has been claimed for this GPU device.")
            : Sdl.GetGpuSwapchainTextureFormat(Handle, _claimedWindow.Handle);
    }

    /// <summary>
    /// Tries to get the texture format of the claimed window swapchain.
    /// </summary>
    /// <param name="format">The swapchain texture format if successful; otherwise, the default value.</param>
    /// <param name="errorMessage">The error message if getting the format fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the format was retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetSwapchainTextureFormat(out GpuTextureFormat format, out string? errorMessage)
    {
        try
        {
            format = GetSwapchainTextureFormat();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            format = default;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Acquires the current swapchain texture for the claimed window.
    /// </summary>
    /// <returns>The acquired swapchain texture and its size.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed or the swapchain texture cannot be acquired.</exception>
    public (GpuTexture SwapchainTexture, Size SwapchainTextureSize) AcquireSwapchainTexture()
    {
        ThrowIfDisposed();
        return _claimedWindow is null
                ? throw new InvalidOperationException(
                    "No window has been claimed for this GPU device."
                )
            : !Sdl.AcquireGpuSwapchainTexture(
                Handle,
                _claimedWindow.Handle,
                out var swapchainTexture,
                out var swapchainTextureWidth,
                out var swapchainTextureHeight
            )
                ? throw new InvalidOperationException(
                    $"Failed to acquire swapchain texture for GPU device: {Sdl.GetError()}."
                )
            : ((GpuTexture SwapchainTexture, Size SwapchainTextureSize))
                (
                    new GpuTexture(this, swapchainTexture),
                    new Size(
                        unchecked((int)swapchainTextureWidth),
                        unchecked((int)swapchainTextureHeight)
                    )
                );
    }

    /// <summary>
    /// Tries to acquire the current swapchain texture for the claimed window.
    /// </summary>
    /// <param name="result">The acquired swapchain texture and size if successful; otherwise, the default tuple.</param>
    /// <param name="errorMessage">The error message if acquisition fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the swapchain texture was acquired; otherwise, <see langword="false"/>.</returns>
    public bool TryAcquireSwapchainTexture(
        out (GpuTexture SwapchainTexture, Size SwapchainTextureSize) result,
        out string? errorMessage
    )
    {
        try
        {
            result = AcquireSwapchainTexture();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            result = default;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Waits until the claimed window swapchain is available.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed or the swapchain cannot be awaited.</exception>
    public void WaitForSwapchain()
    {
        ThrowIfDisposed();
        if (_claimedWindow is null)
        {
            throw new InvalidOperationException("No window has been claimed for this GPU device.");
        }

        if (!Sdl.WaitForGpuSwapchain(Handle, _claimedWindow.Handle))
        {
            throw new InvalidOperationException(
                $"Failed to wait for swapchain for GPU device: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to wait until the claimed window swapchain is available.
    /// </summary>
    /// <param name="errorMessage">The error message if waiting fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the swapchain became available; otherwise, <see langword="false"/>.</returns>
    public bool TryWaitForSwapchain(out string? errorMessage)
    {
        try
        {
            WaitForSwapchain();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Waits for and acquires the current swapchain texture for the claimed window.
    /// </summary>
    /// <returns>The acquired swapchain texture and its size.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no window has been claimed or the swapchain texture cannot be acquired.</exception>
    public (GpuTexture SwapchainTexture, Size SwapchainTextureSize) WaitAndAcquireSwapchainTexture()
    {
        ThrowIfDisposed();
        return _claimedWindow is null
                ? throw new InvalidOperationException(
                    "No window has been claimed for this GPU device."
                )
            : !Sdl.WaitAndAcquireGpuSwapchainTexture(
                Handle,
                _claimedWindow.Handle,
                out var swapchainTexture,
                out var swapchainTextureWidth,
                out var swapchainTextureHeight
            )
                ? throw new InvalidOperationException(
                    $"Failed to wait and acquire swapchain texture for GPU device: {Sdl.GetError()}."
                )
            : ((GpuTexture SwapchainTexture, Size SwapchainTextureSize))
                (
                    new GpuTexture(this, swapchainTexture),
                    new Size(
                        unchecked((int)swapchainTextureWidth),
                        unchecked((int)swapchainTextureHeight)
                    )
                );
    }

    /// <summary>
    /// Tries to wait for and acquire the current swapchain texture for the claimed window.
    /// </summary>
    /// <param name="result">The acquired swapchain texture and size if successful; otherwise, the default tuple.</param>
    /// <param name="errorMessage">The error message if acquisition fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the swapchain texture was acquired; otherwise, <see langword="false"/>.</returns>
    public bool TryWaitAndAcquireSwapchainTexture(
        out (GpuTexture SwapchainTexture, Size SwapchainTextureSize) result,
        out string? errorMessage
    )
    {
        try
        {
            result = WaitAndAcquireSwapchainTexture();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            result = default;
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Waits for all GPU work on the device to finish.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GPU device cannot finish waiting for idle.</exception>
    public void WaitForIdle()
    {
        ThrowIfDisposed();
        if (!Sdl.WaitForGpuIdle())
        {
            throw new InvalidOperationException($"Failed to wait for GPU idle: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to wait for all GPU work on the device to finish.
    /// </summary>
    /// <param name="errorMessage">The error message if waiting fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the GPU device became idle; otherwise, <see langword="false"/>.</returns>
    public bool TryWaitForIdle(out string? errorMessage)
    {
        try
        {
            WaitForIdle();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Waits for GPU fences to be completed.
    /// </summary>
    /// <param name="fences">The fences to wait for.</param>
    /// <param name="waitAll">Whether to wait for all fences; if <see langword="false"/>, wait for any fence.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GPU device cannot wait for the fences.</exception>
    public void WaitForFences(IReadOnlyCollection<GpuFence> fences, bool waitAll)
    {
        ThrowIfDisposed();
        var nativeFences = new Sdl.GpuFence*[fences.Count];
        for (var i = 0; i < fences.Count; i++)
        {
            nativeFences[i] = fences.ElementAt(i).Handle;
        }

        fixed (Sdl.GpuFence** fencesPtr = nativeFences)
        {
            if (!Sdl.WaitForGpuFences(Handle, waitAll, fencesPtr, (uint)fences.Count))
            {
                throw new InvalidOperationException(
                    $"Failed to wait for GPU fences: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Tries to wait for GPU fences to be completed.
    /// </summary>
    /// <param name="fences">The fences to wait for.</param>
    /// <param name="waitAll">Whether to wait for all fences; if <see langword="false"/>, wait for any fence.</param>
    /// <param name="errorMessage">The error message if waiting fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the wait succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryWaitForFences(
        IReadOnlyCollection<GpuFence> fences,
        bool waitAll,
        out string? errorMessage
    )
    {
        try
        {
            WaitForFences(fences, waitAll);
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Queries whether a GPU fence has been completed.
    /// </summary>
    /// <param name="fence">The GPU fence to query.</param>
    /// <returns><see langword="true"/> if the fence has been completed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    public bool QueryFence(GpuFence fence)
    {
        ThrowIfDisposed();
        return Sdl.QueryGpuFence(Handle, fence.Handle);
    }

    /// <summary>
    /// Queries whether the GPU device supports a texture format for a texture type and usage.
    /// </summary>
    /// <param name="format">The texture format to query.</param>
    /// <param name="type">The texture type to query.</param>
    /// <param name="usage">The texture usage options to query.</param>
    /// <returns><see langword="true"/> if the format is supported; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    public bool TextureSupportsFormat(
        GpuTextureFormat format,
        GpuTextureType type,
        GpuTextureUsageOptions usage
    )
    {
        ThrowIfDisposed();
        return Sdl.GpuTextureSupportsFormat(Handle, format, type, usage);
    }

    /// <summary>
    /// Queries whether the GPU device supports a sample count for a texture format.
    /// </summary>
    /// <param name="format">The texture format to query.</param>
    /// <param name="sampleCount">The sample count to query.</param>
    /// <returns><see langword="true"/> if the sample count is supported; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU device has already been disposed.</exception>
    public bool TextureSupportsSampleCount(GpuTextureFormat format, GpuSampleCount sampleCount)
    {
        ThrowIfDisposed();
        return Sdl.GpuTextureSupportsSampleCount(Handle, format, sampleCount);
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
