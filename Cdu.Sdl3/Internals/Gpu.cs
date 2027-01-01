using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Gpu;
using Cdu.Sdl3.Utilities;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GpuDevice;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBuffer;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTransferBuffer;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTexture;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuSampler;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuShader;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuComputePipeline;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuGraphicsPipeline;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuCommandBuffer;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuRenderPass;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuComputePass;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuCopyPass;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuFence;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuViewport
    {
        public float X;
        public float Y;
        public float W;
        public float H;
        public float MinDepth;
        public float MaxDepth;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTextureTransferInfo
    {
        public GpuTransferBuffer* TransferBuffer;
        public uint Offset;
        public uint PixelsPerRow;
        public uint RowsPerLayer;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTransferBufferLocation
    {
        public GpuTransferBuffer* TransferBuffer;
        public uint Offset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTextureLocation
    {
        public GpuTexture* Texture;
        public uint MipLevel;
        public uint Layer;
        public uint X;
        public uint Y;
        public uint Z;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTextureRegion
    {
        public GpuTexture* Texture;
        public uint MipLevel;
        public uint Layer;
        public uint X;
        public uint Y;
        public uint Z;
        public uint W;
        public uint H;
        public uint D;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBlitRegion
    {
        public GpuTexture* Texture;
        public uint MipLevel;
        public uint LayerOrDepthPlane;
        public uint X;
        public uint Y;
        public uint W;
        public uint H;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBufferLocation
    {
        public GpuBuffer* Buffer;
        public uint Offset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBufferRegion
    {
        public GpuBuffer* Buffer;
        public uint Offset;
        public uint Size;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuIndirectDrawCommand
    {
        public uint NumVertices;
        public uint NumInstances;
        public uint FirstVertex;
        public uint FirstInstance;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuIndexedIndirectDrawCommand
    {
        public uint NumIndices;
        public uint NumInstances;
        public uint FirstIndex;
        public int VertexOffset;
        public uint FirstInstance;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuIndirectDispatchCommand
    {
        public uint GroupCountX;
        public uint GroupCountY;
        public uint GroupCountZ;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuSamplerCreateInfo
    {
        public GpuFilter MinFilter;
        public GpuFilter MagFilter;
        public GpuSamplerMipmapMode MipmapMode;
        public GpuSamplerAddressMode AddressModeU;
        public GpuSamplerAddressMode AddressModeV;
        public GpuSamplerAddressMode AddressModeW;
        public float MipLodBias;
        public float MaxAnisotropy;
        public GpuCompareOperation CompareOperation;
        public float MinLod;
        public float MaxLod;
        public sbyte EnableAnisotropy; // sbyte is bool
        public sbyte EnableCompare; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuVertexBufferDescription
    {
        public uint Slot;
        public uint Pitch;
        public GpuVertexInputRate InputRate;
        public uint InstanceStepRate;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuVertexAttribute
    {
        public uint Location;
        public uint BufferSlot;
        public GpuVertexElementFormat Format;
        public uint Offset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuVertexInputState
    {
        public GpuVertexBufferDescription* VertexBufferDescriptions;
        public uint NumVertexBuffers;
        public GpuVertexAttribute* VertexAttributes;
        public uint NumVertexAttributes;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuStencilOperationState
    {
        public GpuStencilOperation FailOperation;
        public GpuStencilOperation PassOperation;
        public GpuStencilOperation DepthFailOperation;
        public GpuCompareOperation CompareOperation;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuColorTargetBlendState
    {
        public GpuBlendFactor SrcColorBlendFactor;
        public GpuBlendFactor DstColorBlendFactor;
        public GpuBlendOperation ColorBlendOperation;
        public GpuBlendFactor SrcAlphaBlendFactor;
        public GpuBlendFactor DstAlphaBlendFactor;
        public GpuBlendOperation AlphaBlendOperation;
        public GpuColorComponentOptions ColorWriteMask;
        public sbyte EnableBlend; // sbyte is bool
        public sbyte EnableColorWriteMask; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuShaderCreateInfo
    {
        public nuint CodeSize;
        public byte* Code;
        public byte* EntryPoint;
        public GpuShaderFormats Format;
        public GpuShaderStage Stage;
        public uint NumSamplers;
        public uint NumStorageTextures;
        public uint NumStorageBuffers;
        public uint NumUniformBuffers;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTextureCreateInfo
    {
        public GpuTextureType Type;
        public GpuTextureFormat Format;
        public GpuTextureUsageOptions Usage;
        public uint Width;
        public uint Height;
        public uint LayerCountOrDepth;
        public uint NumLevels;
        public GpuSampleCount SampleCount;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBufferCreateInfo
    {
        public GpuBufferUsageOptions Usage;
        public uint Size;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTransferBufferCreateInfo
    {
        public GpuTransferBufferUsage Usage;
        public uint Size;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuRasterizerState
    {
        public GpuFillMode FillMode;
        public GpuCullMode CullMode;
        public GpuFrontFace FrontFace;
        public float DepthBiasConstantFactor;
        public float DepthBiasClamp;
        public float DepthBiasSlopeFactor;
        public sbyte EnableDepthBias; // sbyte is bool
        public sbyte EnableDepthClip; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuMultisampleState
    {
        public GpuSampleCount SampleCount;
        public uint SampleMask;
        public sbyte EnableMask; // sbyte is bool
        public sbyte EnableAlphaToCoverage; // sbyte is bool
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuDepthStencilState
    {
        public GpuCompareOperation CompareOperation;
        public GpuStencilOperationState BackStencilState;
        public GpuStencilOperationState FrontStencilState;
        public byte CompareMask;
        public byte WriteMask;
        public sbyte EnableDepthTest; // sbyte is bool
        public sbyte EnableDepthWrite; // sbyte is bool
        public sbyte EnableStencilTest; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuColorTargetDescription
    {
        public GpuTextureFormat Format;
        public GpuColorTargetBlendState BlendState;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuGraphicsPipelineTargetInfo
    {
        public GpuColorTargetDescription* ColorTargetDescriptions;
        public uint NumColorTargets;
        public GpuTextureFormat DepthStencilFormat;
        public sbyte HasDepthStenctilTarget; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuGraphicsPipelineCreateInfo
    {
        public GpuShader* VertexShader;
        public GpuShader* FragmentShader;
        public GpuVertexInputState VertexInputState;
        public GpuPrimitiveType PrimitiveType;
        public GpuRasterizerState RasterizerState;
        public GpuMultisampleState MultisampleState;
        public GpuDepthStencilState DepthStencilState;
        public GpuGraphicsPipelineTargetInfo TargetInfo;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuComputePipelineCreateInfo
    {
        public nuint CodeSize;
        public byte* Code;
        public byte* EntryPoint;
        public GpuShaderFormats Format;
        public uint NumSamplers;
        public uint NumReadOnlyStorageTextures;
        public uint NumReadOnlyStorageBuffers;
        public uint NumReadWriteStorageTextures;
        public uint NumReadWriteStorageBuffers;
        public uint NumUniformBuffers;
        public uint ThreadCountX;
        public uint ThreadCountY;
        public uint ThreadCountZ;
        public PropertiesID Props;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuColorTargetInfo
    {
        public GpuTexture* Texture;
        public uint MipLevel;
        public uint LayerOrDepthPlane;
        public FColor ClearColor;
        public GpuLoadOperation LoadOperation;
        public GpuStoreOperation StoreOperation;
        public GpuTexture* ResolveTexture;
        public uint ResolveMipLevel;
        public uint ResolveLayer;
        public sbyte Cycle; // sbyte is bool
        public sbyte CycleResolveTexture; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuDepthStencilTargetInfo
    {
        public GpuTexture* Texture;
        public float ClearDepth;
        public GpuLoadOperation LoadOperation;
        public GpuStoreOperation StoreOperation;
        public GpuLoadOperation StencilLoadOperation;
        public GpuStoreOperation StencilStoreOperation;
        public sbyte Cycle; // sbyte is bool
        public byte ClearStencil;
        public byte MipLevel;
        public byte Layer;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBlitInfo
    {
        public GpuBlitRegion Source;
        public GpuBlitRegion Destination;
        public GpuLoadOperation LoadOperation;
        public FColor ClearColor;
        public FlipMode FlipMode;
        public GpuFilter Filter;
        public sbyte Cycle; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuBufferBinding
    {
        public GpuBuffer* Buffer;
        public uint Offset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuTextureSamplerBinding
    {
        public GpuTexture* Texture;
        public GpuSampler* Sampler;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuStorageBufferReadWriteBinding
    {
        public GpuBuffer* Buffer;
        public sbyte Cycle; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuStorageTextureReadWriteBinding
    {
        public GpuTexture* Texture;
        public uint MipLevel;
        public uint Layer;
        public sbyte Cycle; // sbyte is bool
        private readonly byte _padding1;
        private readonly byte _padding2;
        private readonly byte _padding3;
    }

    [LibraryImport(DllName, EntryPoint = "SDL_GPUSupportsShaderFormats")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GpuSupportsShaderFormats(GpuShaderFormats formatFlags, byte* name);

    [LibraryImport(DllName, EntryPoint = "SDL_GPUSupportsProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GpuSupportsProperties(PropertiesID props);

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUDevice")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Sdl.GpuDevice* CreateGpuDevice(
        GpuShaderFormats formatFlags,
        [MarshalAs(UnmanagedType.I1)] bool debugMode,
        byte* name
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUDeviceWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Sdl.GpuDevice* CreateGpuDeviceWithProperties(PropertiesID props);

    public static ReadOnlySpan<byte> PropGpuDeviceCreateDebugModeBoolean =>
        "SDL.gpu.device.create.debugmode\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreatePreferLowPowerBoolean =>
        "SDL.gpu.device.create.preferlowpower\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateVerboseBoolean =>
        "SDL.gpu.device.create.verbose\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateNameString =>
        "SDL.gpu.device.create.name\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateFeatureClipDistanceBoolean =>
        "SDL.gpu.device.create.feature.clip_distance\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateFeatureDepthClampingBoolean =>
        "SDL.gpu.device.create.feature.depth_clamping\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateFeatureIndirectDrawFirstInstanceBoolean =>
        "SDL.gpu.device.create.feature.indirect_draw_first_instance\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateFeatureAnisotropyBoolean =>
        "SDL.gpu.device.create.feature.anisotropy\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersPrivateBoolean =>
        "SDL.gpu.device.create.shaders.private\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersSpirVBoolean =>
        "SDL.gpu.device.create.shaders.spirv\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersDxbcBoolean =>
        "SDL.gpu.device.create.shaders.dxbc\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersDxilBoolean =>
        "SDL.gpu.device.create.shaders.dxil\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersMslBoolean =>
        "SDL.gpu.device.create.shaders.msl\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateShadersMetalLibBoolean =>
        "SDL.gpu.device.create.shaders.metallib\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateD3D12AllowFewerResourceSlotsBoolean =>
        "SDL.gpu.device.create.d3d12.allowtier1resourcebinding\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateD3D12SemanticNameString =>
        "SDL.gpu.device.create.d3d12.semantic\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateD3D12AgilitySdkVersionNumber =>
        "SDL.gpu.device.create.d3d12.agility_sdk_version\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateD3D12AgilitySdkPathString =>
        "SDL.gpu.device.create.d3d12.agility_sdk_path\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateVulkanRequireHardwareAccelerationBoolean =>
        "SDL.gpu.device.create.vulkan.requirehardwareacceleration\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateVulkanOptionsPointer =>
        "SDL.gpu.device.create.vulkan.options\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceCreateMetalAllowMacFamily1Boolean =>
        "SDL.gpu.device.create.metal.allowmacfamily1\0"u8;

    [StructLayout(LayoutKind.Sequential)]
    public struct GpuVulkanOptions
    {
        public uint VulkanApiVersion;
        public void* FeatureList;
        public void* Vulkan10PhysicalDeviceFeatures;
        public uint DeviceExtensionCount;
        public byte** DeviceExtensionNames;
        public uint InstanceExtensionCount;
        public byte** InstanceExtensionNames;
    }

    [LibraryImport(DllName, EntryPoint = "SDL_DestroyGPUDevice")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyGpuDevice(GpuDevice* device);

    [LibraryImport(DllName, EntryPoint = "SDL_GetNumGPUDrivers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int GetNumGpuDrivers();

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUDriver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetGpuDriver(int index);

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUDeviceDriver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetGpuDeviceDriver(GpuDevice* device);

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUShaderFormats")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuShaderFormats GetGpuShaderFormats(GpuDevice* device);

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUDeviceProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PropertiesID GetGpuDeviceProperties(GpuDevice* device);

    public static ReadOnlySpan<byte> PropGpuDeviceNameString => "SDL.gpu.device.name\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceDriverNameString =>
        "SDL.gpu.device.driver_name\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceDriverVersionString =>
        "SDL.gpu.device.driver_version\0"u8;
    public static ReadOnlySpan<byte> PropGpuDeviceDriverInfoString =>
        "SDL.gpu.device.driver_info\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUComputePipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuComputePipeline* CreateGpuComputePipeline(
        GpuDevice* device,
        in GpuComputePipelineCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuComputePipelineCreateNameString =>
        "SDL.gpu.computepipeline.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUGraphicsPipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuGraphicsPipeline* CreateGpuGraphicsPipeline(
        GpuDevice* device,
        in GpuGraphicsPipelineCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuGraphicsPipelineCreateNameString =>
        "SDL.gpu.graphicspipeline.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUSampler")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuSampler* CreateGpuSampler(
        GpuDevice* device,
        in GpuSamplerCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuSamplerCreateNameString =>
        "SDL.gpu.sampler.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUShader")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuShader* CreateGpuShader(
        GpuDevice* device,
        in GpuShaderCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuShaderCreateNameString =>
        "SDL.gpu.shader.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuTexture* CreateGpuTexture(
        GpuDevice* device,
        in GpuTextureCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearRFloat =>
        "SDL.gpu.texture.create.d3d12.clear.r\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearGFloat =>
        "SDL.gpu.texture.create.d3d12.clear.g\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearBFloat =>
        "SDL.gpu.texture.create.d3d12.clear.b\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearAFloat =>
        "SDL.gpu.texture.create.d3d12.clear.a\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearDepthFloat =>
        "SDL.gpu.texture.create.d3d12.clear.depth\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateD3D12ClearStencilNumber =>
        "SDL.gpu.texture.create.d3d12.clear.stencil\0"u8;
    public static ReadOnlySpan<byte> PropGpuTextureCreateNameString =>
        "SDL.gpu.texture.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuBuffer* CreateGpuBuffer(
        GpuDevice* device,
        in GpuBufferCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuBufferCreateNameString =>
        "SDL.gpu.buffer.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_CreateGPUTransferBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuTransferBuffer* CreateGpuTransferBuffer(
        GpuDevice* device,
        in GpuTransferBufferCreateInfo info
    );

    public static ReadOnlySpan<byte> PropGpuTransferBufferCreateNameString =>
        "SDL.gpu.transferbuffer.create.name\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUBufferName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuBufferName(GpuDevice* device, GpuBuffer* buffer, byte* text);

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUTextureName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuTextureName(
        GpuDevice* device,
        GpuTexture* texture,
        byte* text
    );

    [LibraryImport(DllName, EntryPoint = "SDL_InsertGPUDebugLabel")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void InsertGpuDebugLabel(GpuCommandBuffer* commandBuffer, byte* text);

    [LibraryImport(DllName, EntryPoint = "SDL_PushGPUDebugGroup")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void PushGpuDebugGroup(GpuCommandBuffer* commandBuffer, byte* text);

    [LibraryImport(DllName, EntryPoint = "SDL_PopGPUDebugGroup")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void PopGpuDebugGroup(GpuCommandBuffer* commandBuffer);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuTexture(GpuDevice* device, GpuTexture* texture);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUSampler")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuSampler(GpuDevice* device, GpuSampler* sampler);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuBuffer(GpuDevice* device, GpuBuffer* buffer);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUTransferBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuTransferBuffer(
        GpuDevice* device,
        GpuTransferBuffer* buffer
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUComputePipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuComputePipeline(
        GpuDevice* device,
        GpuComputePipeline* pipeline
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUShader")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuShader(GpuDevice* device, GpuShader* shader);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUGraphicsPipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuGraphicsPipeline(
        GpuDevice* device,
        GpuGraphicsPipeline* pipeline
    );

    [LibraryImport(DllName, EntryPoint = "SDL_AcquireGPUCommandBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuCommandBuffer* AcquireGpuCommandBuffer(GpuDevice* device);

    [LibraryImport(DllName, EntryPoint = "SDL_PushGPUVertexUniformData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void PushGpuVertexUniformData(
        GpuCommandBuffer* commandBuffer,
        uint slotIndex,
        void* data,
        uint length
    );

    [LibraryImport(DllName, EntryPoint = "SDL_PushGPUFragmentUniformData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void PushGpuFragmentUniformData(
        GpuCommandBuffer* commandBuffer,
        uint slotIndex,
        void* data,
        uint length
    );

    [LibraryImport(DllName, EntryPoint = "SDL_PushGPUComputeUniformData")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void PushGpuComputeUniformData(
        GpuCommandBuffer* commandBuffer,
        uint slotIndex,
        void* data,
        uint length
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BeginGPURenderPass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuRenderPass* BeginGpuRenderPass(
        GpuCommandBuffer* commandBuffer,
        GpuColorTargetInfo* colorTargetInfos,
        uint numColorTargets,
        GpuDepthStencilTargetInfo* depthStencilTargetInfo
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUGraphicsPipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuGraphicsPipeline(
        GpuRenderPass* renderPass,
        GpuGraphicsPipeline* pipeline
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUViewport")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuViewport(GpuRenderPass* renderPass, in GpuViewport viewport);

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUScissor")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuScissor(GpuRenderPass* renderPass, in Rect scissor);

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUBlendConstants")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuBlendConstants(
        GpuRenderPass* renderPass,
        FColor blendConstants
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUStencilReference")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void SetGpuStencilReference(GpuRenderPass* renderPass, byte reference);

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUVertexBuffers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuVertexBuffers(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuBufferBinding* bufferBindings,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUIndexBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuIndexBuffer(
        GpuRenderPass* renderPass,
        GpuBuffer* binding,
        GpuIndexElementSize indexElementSize
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUVertexSamplers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuVertexSamplers(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuTextureSamplerBinding* textureSamplerBindings,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUVertexStorageTextures")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuVertexStorageTextures(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuTexture** storageTextures,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUVertexStorageBuffers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuVertexStorageBuffers(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuBuffer** storageBuffers,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUFragmentSamplers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuFragmentSamplers(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuTextureSamplerBinding* textureSamplerBindings,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUFragmentStorageTextures")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuFragmentStorageTextures(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuTexture** storageTextures,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUFragmentStorageBuffers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuFragmentStorageBuffers(
        GpuRenderPass* renderPass,
        uint firstSlot,
        GpuBuffer** storageBuffers,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DrawGPUIndexedPrimitives")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DrawGpuIndexedPrimitives(
        GpuRenderPass* renderPass,
        uint numIndices,
        uint numInstances,
        uint firstIndex,
        int vertexOffset,
        uint firstInstance
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DrawGPUPrimitives")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DrawGpuPrimitives(
        GpuRenderPass* renderPass,
        uint numVertices,
        uint numInstances,
        uint firstVertex,
        uint firstInstance
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DrawGPUPrimitivesIndirect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DrawGpuPrimitivesIndirect(
        GpuRenderPass* renderPass,
        GpuBuffer* buffer,
        uint offset,
        uint drawCount
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DrawGPUIndexedPrimitivesIndirect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DrawGpuIndexedPrimitivesIndirect(
        GpuRenderPass* renderPass,
        GpuBuffer* buffer,
        uint offset,
        uint drawCount
    );

    [LibraryImport(DllName, EntryPoint = "SDL_EndGPURenderPass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void EndGpuRenderPass(GpuRenderPass* renderPass);

    [LibraryImport(DllName, EntryPoint = "SDL_BeginGPUComputePass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuComputePass* BeginGpuComputePass(
        GpuCommandBuffer* commandBuffer,
        GpuStorageTextureReadWriteBinding* storageTextureBindings,
        uint numStorageTextureBindings,
        GpuStorageBufferReadWriteBinding* storageBufferBindings,
        uint numStorageBufferBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUComputePipeline")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuComputePipeline(
        GpuComputePass* computePass,
        GpuComputePipeline* pipeline
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUComputeSamplers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuComputeSamplers(
        GpuComputePass* computePass,
        uint firstSlot,
        GpuTextureSamplerBinding* textureSamplerBindings,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUComputeStorageTextures")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuComputeStorageTextures(
        GpuComputePass* computePass,
        uint firstSlot,
        GpuTexture** storageTextures,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BindGPUComputeStorageBuffers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BindGpuComputeStorageBuffers(
        GpuComputePass* computePass,
        uint firstSlot,
        GpuBuffer** storageBuffers,
        uint numBindings
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DispatchGPUCompute")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DispatchGpuCompute(
        GpuComputePass* computePass,
        uint groupCountX,
        uint groupCountY,
        uint groupCountZ
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DispatchGPUComputeIndirect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DispatchGpuComputeIndirect(
        GpuComputePass* computePass,
        GpuBuffer* buffer,
        uint offset
    );

    [LibraryImport(DllName, EntryPoint = "SDL_EndGPUComputePass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void EndGpuComputePass(GpuComputePass* computePass);

    [LibraryImport(DllName, EntryPoint = "SDL_MapGPUTransferBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* MapGpuTransferBuffer(
        GpuDevice* gpu,
        GpuTransferBuffer* transferBuffer,
        [MarshalAs(UnmanagedType.I1)] bool cycle
    );

    [LibraryImport(DllName, EntryPoint = "SDL_UnmapGPUTransferBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UnmapGpuTransferBuffer(
        GpuDevice* gpu,
        GpuTransferBuffer* transferBuffer
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BeginGPUCopyPass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuCopyPass* BeginGpuCopyPass(GpuCommandBuffer* commandBuffer);

    [LibraryImport(DllName, EntryPoint = "SDL_UploadToGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UploadToGpuTexture(
        GpuCopyPass* copyPass,
        in GpuTextureTransferInfo source,
        in GpuTextureRegion destination,
        [MarshalAs(UnmanagedType.I1)] bool cycle
    );

    [LibraryImport(DllName, EntryPoint = "SDL_UploadToGPUBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void UploadToGpuBuffer(
        GpuCopyPass* copyPass,
        in GpuTransferBufferLocation source,
        in GpuBufferRegion destination,
        [MarshalAs(UnmanagedType.I1)] bool cycle
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CopyGPUTextureToTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void CopyGpuTextureToTexture(
        GpuCopyPass* copyPass,
        in GpuTextureRegion source,
        in GpuTextureRegion destination,
        uint w,
        uint h,
        uint d,
        [MarshalAs(UnmanagedType.I1)] bool cycle
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CopyGPUBufferToBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void CopyGpuBufferToBuffer(
        GpuCopyPass* copyPass,
        in GpuBufferRegion source,
        in GpuBufferRegion destination,
        uint size,
        [MarshalAs(UnmanagedType.I1)] bool cycle
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DownloadFromGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DownloadFromGpuTexture(
        GpuCopyPass* copyPass,
        in GpuTextureRegion source,
        ref GpuTextureTransferInfo destination
    );

    [LibraryImport(DllName, EntryPoint = "SDL_DownloadFromGPUBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DownloadFromGpuBuffer(
        GpuCopyPass* copyPass,
        in GpuBufferRegion source,
        ref GpuTransferBufferLocation destination
    );

    [LibraryImport(DllName, EntryPoint = "SDL_EndGPUCopyPass")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void EndGpuCopyPass(GpuCopyPass* copyPass);

    [LibraryImport(DllName, EntryPoint = "SDL_GenerateMipmapsForGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GenerateMipmapsForGpuTexture(
        GpuCommandBuffer* commandBuffer,
        GpuTexture* texture
    );

    [LibraryImport(DllName, EntryPoint = "SDL_BlitGPUTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void BlitGpuTexture(GpuCommandBuffer* commandBuffer, in GpuBlitInfo info);

    [LibraryImport(DllName, EntryPoint = "SDL_WindowSupportsGPUSwapchainComposition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WindowSupportsGpuSwapchainComposition(
        GpuDevice* device,
        Window* window,
        GpuSwapchainComposition swapchainComposition
    );

    [LibraryImport(DllName, EntryPoint = "SDL_WindowSupportsGPUPresentMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WindowSupportsGpuPresentMode(
        GpuDevice* device,
        Window* window,
        GpuPresentMode presentMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ClaimWindowForGPUDevice")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ClaimWindowForGpuDevice(GpuDevice* device, Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseWindowFromGPUDevice")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ReleaseWindowFromGpuDevice(GpuDevice* device, Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUSwapchainParameters")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetGpuSwapchainParameters(
        GpuDevice* device,
        Window* window,
        GpuSwapchainComposition swapchainComposition,
        GpuPresentMode presentMode
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetGPUAllowedFramesInFlight")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetGpuAllowedFramesInFlight(
        GpuDevice* device,
        uint allowedFramesInFlight
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUSwapchainTextureFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuTextureFormat GetGpuSwapchainTextureFormat(
        GpuDevice* device,
        Window* window
    );

    [LibraryImport(DllName, EntryPoint = "SDL_AcquireGPUSwapchainTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool AcquireGpuSwapchainTexture(
        GpuDevice* device,
        Window* window,
        out GpuTexture* texture,
        out uint swapchainTextureWidth,
        out uint swapchainTextureHeight
    );

    [LibraryImport(DllName, EntryPoint = "SDL_WaitForGPUSwapchain")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WaitForGpuSwapchain(GpuDevice* device, Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_WaitAndAcquireGPUSwapchainTexture")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WaitAndAcquireGpuSwapchainTexture(
        GpuDevice* device,
        Window* window,
        out GpuTexture* texture,
        out uint swapchainTextureWidth,
        out uint swapchainTextureHeight
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SubmitGPUCommandBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SubmitGpuCommandBuffer(GpuCommandBuffer* commandBuffer);

    [LibraryImport(DllName, EntryPoint = "SDL_SubmitGPUCommandBufferAndAcquireFence")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuFence* SubmitGpuCommandBufferAndAcquireFence(
        GpuCommandBuffer* commandBuffer
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CancelGPUCommandBuffer")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool CancelGpuCommandBuffer(GpuCommandBuffer* commandBuffer);

    [LibraryImport(DllName, EntryPoint = "SDL_WaitForGPUIdle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WaitForGpuIdle();

    [LibraryImport(DllName, EntryPoint = "SDL_WaitForGPUFences")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WaitForGpuFences(
        GpuDevice* device,
        [MarshalAs(UnmanagedType.I1)] bool waitAll,
        GpuFence** fences,
        uint numFences
    );

    [LibraryImport(DllName, EntryPoint = "SDL_QueryGPUFence")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool QueryGpuFence(GpuDevice* device, GpuFence* fence);

    [LibraryImport(DllName, EntryPoint = "SDL_ReleaseGPUFence")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void ReleaseGpuFence(GpuDevice* device, GpuFence* fence);

    [LibraryImport(DllName, EntryPoint = "SDL_GPUTextureFormatTexelBlockSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint GpuTextureFormatTexelBlockSize(GpuTextureFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_GPUTextureSupportsFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GpuTextureSupportsFormat(
        GpuDevice* device,
        GpuTextureFormat format,
        GpuTextureType type,
        GpuTextureUsageOptions usage
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GPUTextureSupportsSampleCount")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GpuTextureSupportsSampleCount(
        GpuDevice* device,
        GpuTextureFormat format,
        GpuSampleCount sampleCount
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CalculateGPUTextureFormatSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint CalculateGpuTextureFormatSize(
        GpuTextureFormat format,
        uint width,
        uint height,
        uint depthOrLayerCount
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetPixelFormatFromGPUTextureFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelFormat GetPixelFormatFromGpuTextureFormat(GpuTextureFormat format);

    [LibraryImport(DllName, EntryPoint = "SDL_GetGPUTextureFormatFromPixelFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial GpuTextureFormat GetGpuTextureFormatFromPixelFormat(PixelFormat format);
}
