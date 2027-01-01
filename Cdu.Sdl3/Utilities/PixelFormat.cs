using System.Runtime.InteropServices;
using Cdu.Sdl3.Gpu;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents a pixel format.
/// </summary>
public readonly record struct PixelFormat(uint Value)
{
    /// <summary>
    /// Represents an unknown pixel format.
    /// </summary>
    public static PixelFormat Unknown => 0U;

    /// <summary>
    /// Represents a 1-bit indexed pixel format with least significant bit first.
    /// </summary>
    public static PixelFormat Index1Lsb => 0x1110_0100U;

    /// <summary>
    /// Represents a 1-bit indexed pixel format with most significant bit first.
    /// </summary>
    public static PixelFormat Index1Msb => 0x1120_0100U;

    /// <summary>
    /// Represents a 2-bit indexed pixel format with least significant bit first.
    /// </summary>
    public static PixelFormat Index2Lsb => 0x1C10_0200U;

    /// <summary>
    /// Represents a 2-bit indexed pixel format with most significant bit first.
    /// </summary>
    public static PixelFormat Index2Msb => 0x1C20_0200U;

    /// <summary>
    /// Represents a 4-bit indexed pixel format with least significant bit first.
    /// </summary>
    public static PixelFormat Index4Lsb => 0x1210_0400U;

    /// <summary>
    /// Represents a 4-bit indexed pixel format with most significant bit first.
    /// </summary>
    public static PixelFormat Index4Msb => 0x1220_0400U;

    /// <summary>
    /// Represents an 8-bit indexed pixel format.
    /// </summary>
    public static PixelFormat Index8 => 0x1300_0801U;

    /// <summary>
    /// Represents an 8-bit RGB pixel format with 3 bits for red, 3 bits for green, and 2 bits for blue.
    /// </summary>
    public static PixelFormat Rgb332 => 0x1411_0801U;

    /// <summary>
    /// Represents a 16-bit RGB pixel format with 4 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xrgb4444 => 0x1512_0C02U;

    /// <summary>
    /// Represents a 16-bit BGR pixel format with 4 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xbgr4444 => 0x1552_0C02U;

    /// <summary>
    /// Represents a 16-bit RGB pixel format with 5 bits for red, 5 bits for green, and 5 bits for blue, and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xrgb1555 => 0x1513_0F02U;

    /// <summary>
    /// Represents a 16-bit BGR pixel format with 5 bits for blue, 5 bits for green, and 5 bits for red, and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xbgr1555 => 0x1553_0F02U;

    /// <summary>
    /// Represents a 16-bit ARGB pixel format with 4 bits for each color.
    /// </summary>
    public static PixelFormat Argb4444 => 0x1532_1002U;

    /// <summary>
    /// Represents a 16-bit RGBA pixel format with 4 bits for each color.
    /// </summary>
    public static PixelFormat Rgba4444 => 0x1542_1002U;

    /// <summary>
    /// Represents a 16-bit ABGR pixel format with 4 bits for each color.
    /// </summary>
    public static PixelFormat Abgr4444 => 0x1572_1002U;

    /// <summary>
    /// Represents a 16-bit BGRA pixel format with 4 bits for each color.
    /// </summary>
    public static PixelFormat Bgra4444 => 0x1582_1002U;

    /// <summary>
    /// Represents a 16-bit ARGB pixel format with 5 bits for each color and 1 bit for alpha.
    /// </summary>
    public static PixelFormat Argb1555 => 0x1533_1002U;

    /// <summary>
    /// Represents a 16-bit RGBA pixel format with 5 bits for each color and 1 bit for alpha.
    /// </summary>
    public static PixelFormat Rgba5551 => 0x1544_1002U;

    /// <summary>
    /// Represents a 16-bit ABGR pixel format with 5 bits for each color and 1 bit for alpha.
    /// </summary>
    public static PixelFormat Abgr1555 => 0x1573_1002U;

    /// <summary>
    /// Represents a 16-bit BGRA pixel format with 5 bits for each color and 1 bit for alpha.
    /// </summary>
    public static PixelFormat Bgra5551 => 0x1584_1002U;

    /// <summary>
    /// Represents a 16-bit RGB pixel format with 5 bits for red, 6 bits for green, and 5 bits for blue.
    /// </summary>
    public static PixelFormat Rgb565 => 0x1515_1002U;

    /// <summary>
    /// Represents a 16-bit BGR pixel format with 5 bits for blue, 6 bits for green, and 5 bits for red.
    /// </summary>
    public static PixelFormat Bgr565 => 0x1555_1002U;

    /// <summary>
    /// Represents a 24-bit RGB pixel format with 8 bits for each color.
    /// </summary>
    public static PixelFormat Rgb24 => 0x1710_1803U;

    /// <summary>
    /// Represents a 24-bit BGR pixel format with 8 bits for each color.
    /// </summary>
    public static PixelFormat Bgr24 => 0x1740_1803U;

    /// <summary>
    /// Represents a 32-bit XRGB pixel format with 8 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xrgb8888 => 0x1616_1804U;

    /// <summary>
    /// Represents a 32-bit RGBX pixel format with 8 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Rgbx8888 => 0x1626_1804U;

    /// <summary>
    /// Represents a 32-bit XBGR pixel format with 8 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Xbgr8888 => 0x1656_1804U;

    /// <summary>
    /// Represents a 32-bit BGRX pixel format with 8 bits for each color and an unused alpha channel.
    /// </summary>
    public static PixelFormat Bgrx8888 => 0x1666_1804U;

    /// <summary>
    /// Represents a 32-bit ARGB pixel format with 8 bits for each color and 8 bits for alpha.
    /// </summary>
    public static PixelFormat Argb8888 => 0x1636_2004U;

    /// <summary>
    /// Represents a 32-bit RGBA pixel format with 8 bits for each color and 8 bits for alpha.
    /// </summary>
    public static PixelFormat Rgba8888 => 0x1646_2004U;

    /// <summary>
    /// Represents a 32-bit ABGR pixel format with 8 bits for each color and 8 bits for alpha.
    /// </summary>
    public static PixelFormat Abgr8888 => 0x1676_2004U;

    /// <summary>
    /// Represents a 32-bit BGRA pixel format with 8 bits for each color and 8 bits for alpha.
    /// </summary>
    public static PixelFormat Bgra8888 => 0x1686_2004U;

    /// <summary>
    /// Represents a 32-bit XRGB pixel format with 10 bits for each color and 2 bits unused.
    /// </summary>
    public static PixelFormat Xrgb2101010 => 0x1617_2004U;

    /// <summary>
    /// Represents a 32-bit XBGR pixel format with 10 bits for each color and 2 bits unused.
    /// </summary>
    public static PixelFormat Xbgr2101010 => 0x1657_2004U;

    /// <summary>
    /// Represents a 32-bit ARGB pixel format with 10 bits for each color and 2 bits for alpha.
    /// </summary>
    public static PixelFormat Argb2101010 => 0x1637_2004U;

    /// <summary>
    /// Represents a 32-bit ABGR pixel format with 10 bits for each color and 2 bits for alpha.
    /// </summary>
    public static PixelFormat Abgr2101010 => 0x1677_2004U;

    /// <summary>
    /// Represents a 48-bit RGB pixel format with 16 bits for each color.
    /// </summary>
    public static PixelFormat Rgb48 => 0x1810_3006U;

    /// <summary>
    /// Represents a 48-bit BGR pixel format with 16 bits for each color.
    /// </summary>
    public static PixelFormat Bgr48 => 0x1840_3006U;

    /// <summary>
    /// Represents a 64-bit RGBA pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Rgba64 => 0x1820_4008U;

    /// <summary>
    /// Represents a 64-bit ARGB pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Argb64 => 0x1830_4008U;

    /// <summary>
    /// Represents a 64-bit BGRA pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Bgra64 => 0x1850_4008U;

    /// <summary>
    /// Represents a 64-bit ABGR pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Abgr64 => 0x1860_4008U;

    /// <summary>
    /// Represents a 48-bit RGB floating-point pixel format with 16 bits for each color.
    /// </summary>
    public static PixelFormat Rgb48Float => 0x1A10_3006U;

    /// <summary>
    /// Represents a 48-bit BGR floating-point pixel format with 16 bits for each color.
    /// </summary>
    public static PixelFormat Bgr48Float => 0x1A40_3006U;

    /// <summary>
    /// Represents a 64-bit RGBA floating-point pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Rgba64Float => 0x1A20_4008U;

    /// <summary>
    /// Represents a 64-bit ARGB floating-point pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Argb64Float => 0x1A30_4008U;

    /// <summary>
    /// Represents a 64-bit BGRA floating-point pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Bgra64Float => 0x1A50_4008U;

    /// <summary>
    /// Represents a 64-bit ABGR floating-point pixel format with 16 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Abgr64Float => 0x1A60_4008U;

    /// <summary>
    /// Represents a 96-bit RGB floating-point pixel format with 32 bits for each color.
    /// </summary>
    public static PixelFormat Rgb96Float => 0x1B10_600CU;

    /// <summary>
    /// Represents a 96-bit BGR floating-point pixel format with 32 bits for each color.
    /// </summary>
    public static PixelFormat Bgr96Float => 0x1B40_600CU;

    /// <summary>
    /// Represents a 128-bit RGBA floating-point pixel format with 32 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Rgba128Float => 0x1B20_8010U;

    /// <summary>
    /// Represents a 128-bit ARGB floating-point pixel format with 32 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Argb128Float => 0x1B30_8010U;

    /// <summary>
    /// Represents a 128-bit BGRA floating-point pixel format with 32 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Bgra128Float => 0x1B50_8010U;

    /// <summary>
    /// Represents a 128-bit ABGR floating-point pixel format with 32 bits for each color and alpha.
    /// </summary>
    public static PixelFormat Abgr128Float => 0x1B60_8010U;

    /// <summary>
    /// Represents the YV12 pixel format.
    /// </summary>
    public static PixelFormat YV12 => 0x3231_5659U;

    /// <summary>
    /// Represents the IYUV pixel format.
    /// </summary>
    public static PixelFormat Iyuv => 0x5655_5949U;

    /// <summary>
    /// Represents the YUY2 pixel format.
    /// </summary>
    public static PixelFormat Yuy2 => 0x3259_5559U;

    /// <summary>
    /// Represents the UYVY pixel format.
    /// </summary>
    public static PixelFormat Uyvy => 0x5956_5955U;

    /// <summary>
    /// Represents the YVYU pixel format.
    /// </summary>
    public static PixelFormat Yvyu => 0x5559_5659U;

    /// <summary>
    /// Represents the NV12 pixel format.
    /// </summary>
    public static PixelFormat NV12 => 0x3231_564EU;

    /// <summary>
    /// Represents the NV21 pixel format.
    /// </summary>
    public static PixelFormat NV21 => 0x3132_564EU;

    /// <summary>
    /// Represents the P010 pixel format.
    /// </summary>
    public static PixelFormat P010 => 0x3031_3050U;

    /// <summary>
    /// Represents the ExternalOES pixel format.
    /// </summary>
    public static PixelFormat ExternalOes => 0x2053_454FU;

    /// <summary>
    /// Represents the MJPG pixel format.
    /// </summary>
    public static PixelFormat Mjpg => 0x4750_4A4DU;

    /// <summary>
    /// Represents the 32-bit RGBA pixel format.
    /// </summary>
    public static PixelFormat Rgba32 => BitConverter.IsLittleEndian ? Abgr8888 : Rgba8888;

    /// <summary>
    /// Represents the 32-bit ARGB pixel format.
    /// </summary>
    public static PixelFormat Argb32 => BitConverter.IsLittleEndian ? Bgra8888 : Argb8888;

    /// <summary>
    /// Represents the 32-bit BGRA pixel format.
    /// </summary>
    public static PixelFormat Bgra32 => BitConverter.IsLittleEndian ? Argb8888 : Bgra8888;

    /// <summary>
    /// Represents the 32-bit ABGR pixel format.
    /// </summary>
    public static PixelFormat Abgr32 => BitConverter.IsLittleEndian ? Rgba8888 : Abgr8888;

    /// <summary>
    /// Represents the 32-bit RGBX pixel format.
    /// </summary>
    public static PixelFormat Rgbx32 => BitConverter.IsLittleEndian ? Xbgr8888 : Rgbx8888;

    /// <summary>
    /// Represents the 32-bit XRGB pixel format.
    /// </summary>
    public static PixelFormat Xrgb32 => BitConverter.IsLittleEndian ? Bgrx8888 : Xrgb8888;

    /// <summary>
    /// Represents the 32-bit BGRX pixel format.
    /// </summary>
    public static PixelFormat Bgrx32 => BitConverter.IsLittleEndian ? Xrgb8888 : Bgrx8888;

    /// <summary>
    /// Represents the 32-bit XBGR pixel format.
    /// </summary>
    public static PixelFormat Xbgr32 => BitConverter.IsLittleEndian ? Rgbx8888 : Xbgr8888;

    /// <summary>
    /// Gets the pixel flag.
    /// </summary>
    public byte PixelFlag => (byte)((Value >> 28) & 0x0F);

    /// <summary>
    /// Gets the pixel type.
    /// </summary>
    public PixelType PixelType => (PixelType)((Value >> 24) & 0x0F);

    /// <summary>
    /// Gets the array order.
    /// </summary>
    public ArrayOrder ArrayOrder => IsArray ? (ArrayOrder)PixelOrder : ArrayOrder.None;

    /// <summary>
    /// Gets the bitmap order.
    /// </summary>
    public BitmapOrder BitmapOrder =>
        !IsArray && !IsPacked ? (BitmapOrder)PixelOrder : BitmapOrder.None;

    /// <summary>
    /// Gets the packed order.
    /// </summary>
    public PackedOrder PackedOrder => IsPacked ? (PackedOrder)PixelOrder : PackedOrder.None;

    /// <summary>
    /// Gets the pixel layout.
    /// </summary>
    public PackedLayout PixelLayout => (PackedLayout)((Value >> 16) & 0x0F);

    /// <summary>
    /// Gets the number of bits per pixel.
    /// </summary>
    public byte BitsPerPixel => IsFourCC ? (byte)0 : (byte)((Value >> 8) & 0xFF);

    /// <summary>
    /// Gets the number of bytes per pixel.
    /// </summary>
    public byte BytesPerPixel =>
        IsFourCC
            ? (this == Yuy2 || this == Uyvy || this == Yvyu || this == P010 ? (byte)2 : (byte)1)
            : (byte)(Value & 0xFF);

    /// <summary>
    /// Gets a value indicating whether the pixel format is indexed.
    /// </summary>
    public bool IsIndexed =>
        !IsFourCC
        && PixelType
            is PixelType.Index1
                or PixelType.Index2
                or PixelType.Index4
                or PixelType.Index8;

    /// <summary>
    /// Gets a value indicating whether the pixel format is packed.
    /// </summary>
    public bool IsPacked =>
        !IsFourCC && PixelType is PixelType.Packed8 or PixelType.Packed16 or PixelType.Packed32;

    /// <summary>
    /// Gets a value indicating whether the pixel format is an array.
    /// </summary>
    public bool IsArray =>
        !IsFourCC
        && PixelType
            is PixelType.ArrayU8
                or PixelType.ArrayU16
                or PixelType.ArrayU32
                or PixelType.ArrayF16
                or PixelType.ArrayF32;

    /// <summary>
    /// Gets a value indicating whether the pixel format is 10-bit.
    /// </summary>
    public bool Is10Bit =>
        !IsFourCC && PixelType is PixelType.Packed32 && PixelLayout is PackedLayout.Layout2101010;

    /// <summary>
    /// Gets a value indicating whether the pixel format is floating-point.
    /// </summary>
    public bool IsFloat => !IsFourCC && PixelType is PixelType.ArrayF16 or PixelType.ArrayF32;

    /// <summary>
    /// Gets a value indicating whether the pixel format has an alpha channel.
    /// </summary>
    public bool IsAlpha =>
        (
            IsPacked
            && (PackedOrder)PixelOrder
                is PackedOrder.Argb
                    or PackedOrder.Rgba
                    or PackedOrder.Abgr
                    or PackedOrder.Bgra
        )
        || (
            IsArray
            && (ArrayOrder)PixelOrder
                is ArrayOrder.Argb
                    or ArrayOrder.Rgba
                    or ArrayOrder.Abgr
                    or ArrayOrder.Bgra
        );

    /// <summary>
    /// Gets a value indicating whether the pixel format is a FourCC format.
    /// </summary>
    public bool IsFourCC => Value != 0 && PixelFlag != 1;

    /// <summary>
    /// Gets the corresponding GPU texture format for this pixel format.
    /// </summary>
    public GpuTextureFormat GpuTextureFormat => Sdl.GetGpuTextureFormatFromPixelFormat(this);

    private uint PixelOrder => (Value >> 20) & 0x0F;

    /// <summary>
    /// Defines a FourCC pixel format using the specified characters.
    /// </summary>
    /// <param name="a">The first character of the FourCC code.</param>
    /// <param name="b">The second character of the FourCC code.</param>
    /// <param name="c">The third character of the FourCC code.</param>
    /// <param name="d">The fourth character of the FourCC code.</param>
    /// <returns>A PixelFormat representing the specified FourCC code.</returns>
    public static PixelFormat Define(char a, char b, char c, char d) => Sdl.FourCC(a, b, c, d);

    /// <summary>
    /// Defines a pixel format with the specified array order and layout.
    /// </summary>
    /// <param name="type">The pixel type.</param>
    /// <param name="order">The array order.</param>
    /// <param name="layout">The packed layout.</param>
    /// <param name="bits">The number of bits per pixel.</param>
    /// <param name="bytes">The number of bytes per pixel.</param>
    /// <returns>A PixelFormat representing the specified configuration.</returns>
    public static PixelFormat Define(
        PixelType type,
        ArrayOrder order,
        PackedLayout layout,
        byte bits,
        byte bytes
    ) => Define(type, (uint)order, layout, bits, bytes);

    /// <summary>
    /// Defines a pixel format with the specified bitmap order and layout.
    /// </summary>
    /// <param name="type">The pixel type.</param>
    /// <param name="order">The bitmap order.</param>
    /// <param name="layout">The packed layout.</param>
    /// <param name="bits">The number of bits per pixel.</param>
    /// <param name="bytes">The number of bytes per pixel.</param>
    /// <returns>A PixelFormat representing the specified configuration.</returns>
    public static PixelFormat Define(
        PixelType type,
        BitmapOrder order,
        PackedLayout layout,
        byte bits,
        byte bytes
    ) => Define(type, (uint)order, layout, bits, bytes);

    /// <summary>
    /// Defines a pixel format with the specified packed order and layout.
    /// </summary>
    /// <param name="type">The pixel type.</param>
    /// <param name="order">The packed order.</param>
    /// <param name="layout">The packed layout.</param>
    /// <param name="bits">The number of bits per pixel.</param>
    /// <param name="bytes">The number of bytes per pixel.</param>
    /// <returns>A PixelFormat representing the specified configuration.</returns>
    public static PixelFormat Define(
        PixelType type,
        PackedOrder order,
        PackedLayout layout,
        byte bits,
        byte bytes
    ) => Define(type, (uint)order, layout, bits, bytes);

    /// <summary>
    /// Defines a pixel format with the specified packed layout and no specific order.
    /// </summary>
    /// <param name="type">The pixel type.</param>
    /// <param name="layout">The packed layout.</param>
    /// <param name="bits">The number of bits per pixel.</param>
    /// <param name="bytes">The number of bytes per pixel.</param>
    /// <returns>A PixelFormat representing the specified configuration.</returns>
    public static PixelFormat Define(PixelType type, PackedLayout layout, byte bits, byte bytes) =>
        Define(type, 0U, layout, bits, bytes);

    private static PixelFormat Define(
        PixelType type,
        uint order,
        PackedLayout layout,
        byte bits,
        byte bytes
    ) => 1 << 28 | (uint)type << 24 | order << 20 | (uint)layout << 16 | (uint)bits << 8 | bytes;

    /// <summary>
    /// Converts a GPU texture format to the corresponding pixel format.
    /// </summary>
    /// <param name="format">The GPU texture format.</param>
    /// <returns>The corresponding pixel format.</returns>
    public static PixelFormat GetFromGpuTextureFormat(GpuTextureFormat format) =>
        Sdl.GetPixelFormatFromGpuTextureFormat(format);

    /// <summary>
    /// Defines a pixel format with the specified type, order, layout, bits, and bytes.
    /// </summary>
    /// <param name="type">The pixel type.</param>
    /// <param name="order">The packed order.</param>
    /// <param name="layout">The packed layout.</param>
    /// <param name="bits">The number of bits per pixel.</param>
    /// <param name="bytes">The number of bytes per pixel.</param>
    /// <returns>A PixelFormat representing the specified configuration.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the pixel format cannot be defined.</exception>
    public (int BitsPerPixel, ColorMasks Masks) GetMasks() =>
        !Sdl.GetMasksForPixelFormat(
            this,
            out var bpp,
            out var rMask,
            out var gMask,
            out var bMask,
            out var aMask
        )
            ? throw new InvalidOperationException(
                $"Unable to get the masks for the pixel format {this}: {Sdl.GetError()}"
            )
            : ((int BitsPerPixel, ColorMasks))(bpp, new ColorMasks(rMask, gMask, bMask, aMask));

    /// <summary>
    /// Tries to get the color masks for the pixel format.
    /// </summary>
    /// <param name="result">The resulting bits per pixel and color masks if successful.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true" /> the masks were successfully retrieved; otherwise, <see langword="false" />.</returns>
    public bool TryGetMasks(out (int BitsPerPixel, ColorMasks Masks) result, out string? error)
    {
        try
        {
            result = GetMasks();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            result = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the details of the pixel format.
    /// </summary>
    /// <returns>A <see cref="PixelFormatDetails"/> instance containing the details of the pixel format.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the pixel format details cannot be retrieved.</exception>
    public unsafe PixelFormatDetails GetDetails()
    {
        var ptr = Sdl.GetPixelFormatDetails(this);
        return ptr is null
            ? throw new InvalidOperationException(
                $"Unable to get the pixel format details for {this}: {Sdl.GetError()}"
            )
            : new PixelFormatDetails(ptr);
    }

    /// <summary>
    /// Tries to get the details of the pixel format.
    /// </summary>
    /// <param name="result">The resulting <see cref="PixelFormatDetails"/> instance if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the details were successfully retrieved; otherwise, <see langword="false" />.</returns>
    public bool TryGetDetails(out PixelFormatDetails? result, out string? error)
    {
        try
        {
            result = GetDetails();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            result = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the name of the pixel format.
    /// </summary>
    /// <returns>The name of the pixel format as a string.</returns>
    public override unsafe string ToString()
    {
        var ptr = Sdl.GetPixelFormatName(this);
        return Marshal.PtrToStringUTF8((nint)ptr) ?? string.Empty;
    }

    /// <summary>
    /// Implicitly converts a <see cref="uint"/> value to a <see cref="PixelFormat"/> instance.
    /// </summary>
    /// <param name="value">The <see cref="uint"/> value representing the pixel format.</param>
    /// <returns>A <see cref="PixelFormat"/> instance corresponding to the given value.</returns>
    public static implicit operator PixelFormat(uint value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="PixelFormat"/> instance to a <see cref="uint"/> value.
    /// </summary>
    /// <param name="format">The <see cref="PixelFormat"/> instance.</param>
    /// <returns>The <see cref="uint"/> value representing the pixel format.</returns>
    public static implicit operator uint(PixelFormat format) => format.Value;
}
