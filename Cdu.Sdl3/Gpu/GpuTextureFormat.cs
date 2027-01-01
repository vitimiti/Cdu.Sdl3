namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the possible formats for a GPU texture.
/// </summary>
public enum GpuTextureFormat
{
    /// <summary>
    /// Invalid format.
    /// </summary>
    Invalid,

    /// <summary>
    /// 8-bit alpha format.
    /// </summary>
    A8UNorm,

    /// <summary>
    /// 8-bit red format.
    /// </summary>
    R8UNorm,

    /// <summary>
    /// 8-bit red-green format.
    /// </summary>
    R8G8UNorm,

    /// <summary>
    /// 8-bit red-green-blue-alpha format.
    /// </summary>
    R8G8B8A8UNorm,

    /// <summary>
    /// 16-bit red format.
    /// </summary>
    R16Unorm,

    /// <summary>
    /// 16-bit red-green format.
    /// </summary>
    R16G16Unorm,

    /// <summary>
    /// 16-bit red-green-blue-alpha format.
    /// </summary>
    R16G16B16A16Unorm,

    /// <summary>
    /// 10-bit red-green-blue with 2-bit alpha format.
    /// </summary>
    R10G10B10A2UNorm,

    /// <summary>
    /// 5-bit blue, 6-bit green, 5-bit red format.
    /// </summary>
    B5G6R5UNorm,

    /// <summary>
    /// 5-bit blue, 5-bit green, 5-bit red, 1-bit alpha format.
    /// </summary>
    B5G5R5A1UNorm,

    /// <summary>
    /// 4-bit blue, 4-bit green, 4-bit red, 4-bit alpha format.
    /// </summary>
    B4G4R4A4UNorm,

    /// <summary>
    /// 8-bit blue, 8-bit green, 8-bit red, 8-bit alpha format.
    /// </summary>
    B8G8R8A8UNorm,

    /// <summary>
    /// BC1 compressed RGBA format.
    /// </summary>
    BC1RgbaUNorm,

    /// <summary>
    /// BC2 compressed RGBA format.
    /// </summary>
    BC2RgbaUNorm,

    /// <summary>
    /// BC3 compressed RGBA format.
    /// </summary>
    BC3RgbaUNorm,

    /// <summary>
    /// BC4 compressed red format.
    /// </summary>
    BC4RUnorm,

    /// <summary>
    /// BC5 compressed red-green format.
    /// </summary>
    BC5RGUnorm,

    /// <summary>
    /// BC7 compressed RGBA format.
    /// </summary>
    BC7RgbaUNorm,

    /// <summary>
    /// BC6H compressed RGB float format.
    /// </summary>
    BC6HRgbFloat,

    /// <summary>
    /// BC6H compressed RGB unsigned float format.
    /// </summary>
    BC6HRgbUFloat,

    /// <summary>
    /// 8-bit red signed normalized format.
    /// </summary>
    R8SNorm,

    /// <summary>
    /// 8-bit red-green signed normalized format.
    /// </summary>
    R8G8SNorm,

    /// <summary>
    /// 8-bit red-green-blue-alpha signed normalized format.
    /// </summary>
    R8G8B8A8SNorm,

    /// <summary>
    /// 16-bit red signed normalized format.
    /// </summary>
    R16SNorm,

    /// <summary>
    /// 16-bit red-green signed normalized format.
    /// </summary>
    R16G16SNorm,

    /// <summary>
    /// 16-bit red-green-blue-alpha signed normalized format.
    /// </summary>
    R16G16B16A16SNorm,

    /// <summary>
    /// 16-bit red float format.
    /// </summary>
    R16Float,

    /// <summary>
    /// 16-bit red-green float format.
    /// </summary>
    R16G16Float,

    /// <summary>
    /// 16-bit red-green-blue-alpha float format.
    /// </summary>
    R16G16B16A16Float,

    /// <summary>
    /// 32-bit red float format.
    /// </summary>
    R32Float,

    /// <summary>
    /// 32-bit red-green float format.
    /// </summary>
    R32G32Float,

    /// <summary>
    /// 32-bit red-green-blue-alpha float format.
    /// </summary>
    R32G32B32A32Float,

    /// <summary>
    /// 11-bit red, 11-bit green, 10-bit blue unsigned float format.
    /// </summary>
    R11G11B10UFloat,

    /// <summary>
    /// 8-bit red unsigned integer format.
    /// </summary>
    R8UInt,

    /// <summary>
    /// 8-bit red-green unsigned integer format.
    /// </summary>
    R8G8UInt,

    /// <summary>
    /// 8-bit red-green-blue-alpha unsigned integer format.
    /// </summary>
    R8G8B8A8UInt,

    /// <summary>
    /// 16-bit red unsigned integer format.
    /// </summary>
    R16UInt,

    /// <summary>
    /// 16-bit red-green unsigned integer format.
    /// </summary>
    R16G16UInt,

    /// <summary>
    /// 16-bit red-green-blue-alpha unsigned integer format.
    /// </summary>
    R16G16B16A16UInt,

    /// <summary>
    /// 32-bit red unsigned integer format.
    /// </summary>
    R32UInt,

    /// <summary>
    /// 32-bit red-green unsigned integer format.
    /// </summary>
    R32G32UInt,

    /// <summary>
    /// 32-bit red-green-blue-alpha unsigned integer format.
    /// </summary>
    R32G32B32A32UInt,

    /// <summary>
    /// 8-bit red signed integer format.
    /// </summary>
    R8Int,

    /// <summary>
    /// 8-bit red-green signed integer format.
    /// </summary>
    R8G8Int,

    /// <summary>
    /// 8-bit red-green-blue-alpha signed integer format.
    /// </summary>
    R8G8B8A8Int,

    /// <summary>
    /// 16-bit red signed integer format.
    /// </summary>
    R16Int,

    /// <summary>
    /// 16-bit red-green signed integer format.
    /// </summary>
    R16G16Int,

    /// <summary>
    /// 16-bit red-green-blue-alpha signed integer format.
    /// </summary>
    R16G16B16A16Int,

    /// <summary>
    /// 32-bit red signed integer format.
    /// </summary>
    R32Int,

    /// <summary>
    /// 32-bit red-green signed integer format.
    /// </summary>
    R32G32Int,

    /// <summary>
    /// 32-bit red-green-blue-alpha signed integer format.
    /// </summary>
    R32G32B32A32Int,

    /// <summary>
    /// 8-bit red-green-blue-alpha unsigned normalized sRGB format.
    /// </summary>
    R8G8B8A8UNormSrgb,

    /// <summary>
    /// 8-bit blue-green-red-alpha unsigned normalized sRGB format.
    /// </summary>
    B8G8R8A8UNormSrgb,

    /// <summary>
    /// BC1 compressed red-green-blue-alpha unsigned normalized sRGB format.
    /// </summary>
    BC1RgbaUNormSrgb,

    /// <summary>
    /// BC2 compressed red-green-blue-alpha unsigned normalized sRGB format.
    /// </summary>
    BC2RgbaUNormSrgb,

    /// <summary>
    /// BC3 compressed red-green-blue-alpha unsigned normalized sRGB format.
    /// </summary>
    BC3RgbaUNormSrgb,

    /// <summary>
    /// BC7 compressed red-green-blue-alpha unsigned normalized sRGB format.
    /// </summary>
    BC7RgbaUNormSrgb,

    /// <summary>
    /// 16-bit depth unsigned normalized format.
    /// </summary>
    D16UNorm,

    /// <summary>
    /// 24-bit depth unsigned normalized format.
    /// </summary>
    D24UNorm,

    /// <summary>
    /// 32-bit depth floating-point format.
    /// </summary>
    D32Float,

    /// <summary>
    /// 24-bit depth unsigned normalized with 8-bit stencil unsigned integer format.
    /// </summary>
    D24UNormS8UInt,

    /// <summary>
    /// 32-bit depth floating-point with 8-bit stencil unsigned integer format.
    /// </summary>
    D32FloatS8UInt,

    /// <summary>
    /// ASTC 4x4 unsigned normalized format.
    /// </summary>
    Astc4x4UNorm,

    /// <summary>
    /// ASTC 5x4 unsigned normalized format.
    /// </summary>
    Astc5x4UNorm,

    /// <summary>
    /// ASTC 5x5 unsigned normalized format.
    /// </summary>
    Astc5x5UNorm,

    /// <summary>
    /// ASTC 6x5 unsigned normalized format.
    /// </summary>
    Astc6x5UNorm,

    /// <summary>
    /// ASTC 6x6 unsigned normalized format.
    /// </summary>
    Astc6x6UNorm,

    /// <summary>
    /// ASTC 8x5 unsigned normalized format.
    /// </summary>
    Astc8x5UNorm,

    /// <summary>
    /// ASTC 8x6 unsigned normalized format.
    /// </summary>
    Astc8x6UNorm,

    /// <summary>
    /// ASTC 8x8 unsigned normalized format.
    /// </summary>
    Astc8x8UNorm,

    /// <summary>
    /// ASTC 10x5 unsigned normalized format.
    /// </summary>
    Astc10x5UNorm,

    /// <summary>
    /// ASTC 10x6 unsigned normalized format.
    /// </summary>
    Astc10x6UNorm,

    /// <summary>
    /// ASTC 10x8 unsigned normalized format.
    /// </summary>
    Astc10x8UNorm,

    /// <summary>
    /// ASTC 10x10 unsigned normalized format.
    /// </summary>
    Astc10x10UNorm,

    /// <summary>
    /// ASTC 12x10 unsigned normalized format.
    /// </summary>
    Astc12x10UNorm,

    /// <summary>
    /// ASTC 12x12 unsigned normalized format.
    /// </summary>
    Astc12x12UNorm,

    /// <summary>
    /// ASTC 4x4 unsigned normalized sRGB format.
    /// </summary>
    Astc4x4UNormSrgb,

    /// <summary>
    /// ASTC 5x4 unsigned normalized sRGB format.
    /// </summary>
    Astc5x4UNormSrgb,

    /// <summary>
    /// ASTC 5x5 unsigned normalized sRGB format.
    /// </summary>
    Astc5x5UNormSrgb,

    /// <summary>
    /// ASTC 6x5 unsigned normalized sRGB format.
    /// </summary>
    Astc6x5UNormSrgb,

    /// <summary>
    /// ASTC 6x6 unsigned normalized sRGB format.
    /// </summary>
    Astc6x6UNormSrgb,

    /// <summary>
    /// ASTC 8x5 unsigned normalized sRGB format.
    /// </summary>
    Astc8x5UNormSrgb,

    /// <summary>
    /// ASTC 8x6 unsigned normalized sRGB format.
    /// </summary>
    Astc8x6UNormSrgb,

    /// <summary>
    /// ASTC 8x8 unsigned normalized sRGB format.
    /// </summary>
    Astc8x8UNormSrgb,

    /// <summary>
    /// ASTC 10x5 unsigned normalized sRGB format.
    /// </summary>
    Astc10x5UNormSrgb,

    /// <summary>
    /// ASTC 10x6 unsigned normalized sRGB format.
    /// </summary>
    Astc10x6UNormSrgb,

    /// <summary>
    /// ASTC 10x8 unsigned normalized sRGB format.
    /// </summary>
    Astc10x8UNormSrgb,

    /// <summary>
    /// ASTC 10x10 unsigned normalized sRGB format.
    /// </summary>
    Astc10x10UNormSrgb,

    /// <summary>
    /// ASTC 12x10 unsigned normalized sRGB format.
    /// </summary>
    Astc12x10UNormSrgb,

    /// <summary>
    /// ASTC 12x12 unsigned normalized sRGB format.
    /// </summary>
    Astc12x12UNormSrgb,

    /// <summary>
    /// ASTC 4x4 floating point format.
    /// </summary>
    Astc4x4Float,

    /// <summary>
    /// ASTC 5x4 floating point format.
    /// </summary>
    Astc5x4Float,

    /// <summary>
    /// ASTC 5x5 floating point format.
    /// </summary>
    Astc5x5Float,

    /// <summary>
    /// ASTC 6x5 floating point format.
    /// </summary>
    Astc6x5Float,

    /// <summary>
    /// ASTC 6x6 floating point format.
    /// </summary>
    Astc6x6Float,

    /// <summary>
    /// ASTC 8x5 floating point format.
    /// </summary>
    Astc8x5Float,

    /// <summary>
    /// ASTC 8x6 floating point format.
    /// </summary>
    Astc8x6Float,

    /// <summary>
    /// ASTC 8x8 floating point format.
    /// </summary>
    Astc8x8Float,

    /// <summary>
    /// ASTC 10x5 floating point format.
    /// </summary>
    Astc10x5Float,

    /// <summary>
    /// ASTC 10x6 floating point format.
    /// </summary>
    Astc10x6Float,

    /// <summary>
    /// ASTC 10x8 floating point format.
    /// </summary>
    Astc10x8Float,

    /// <summary>
    /// ASTC 10x10 floating point format.
    /// </summary>
    Astc10x10Float,

    /// <summary>
    /// ASTC 12x10 floating point format.
    /// </summary>
    Astc12x10Float,

    /// <summary>
    /// ASTC 12x12 floating point format.
    /// </summary>
    Astc12x12Float,
}
