using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU sampler used in texture sampling.
/// </summary>
/// <param name="MinFilter">The minification filter for the sampler.</param>
/// <param name="MagFilter">The magnification filter for the sampler.</param>
/// <param name="MipmapMode">The mipmap mode for the sampler.</param>
/// <param name="CompareOperation">The comparison operation for the sampler.</param>
/// <param name="AddressMode">The addressing mode for the sampler in U, V, and W directions.</param>
/// <param name="MipLodBias">The mip level of detail bias.</param>
/// <param name="MaxAnisotropy">The maximum anisotropy value.</param>
/// <param name="MinLod">The minimum level of detail.</param>
/// <param name="MaxLod">The maximum level of detail.</param>
/// <param name="EnableAnisotropy">Indicates whether anisotropic filtering is enabled.</param>
/// <param name="EnableCompare">Indicates whether comparison is enabled.</param>
/// <param name="Properties">Additional sampler properties.</param>
public readonly record struct GpuSamplerCreateInfo(
    GpuFilter MinFilter,
    GpuFilter MagFilter,
    GpuSamplerMipmapMode MipmapMode,
    GpuCompareOperation CompareOperation,
    (GpuSamplerAddressMode U, GpuSamplerAddressMode V, GpuSamplerAddressMode W) AddressMode =
        default,
    float MipLodBias = 0,
    float MaxAnisotropy = 1,
    float MinLod = 0,
    float MaxLod = float.MaxValue,
    bool EnableAnisotropy = true,
    bool EnableCompare = false,
    GpuSamplerPropertyGroup? Properties = null
);
