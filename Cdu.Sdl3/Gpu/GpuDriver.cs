using System.Drawing;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Provides methods for querying and interacting with GPU drivers.
/// </summary>
public static unsafe class GpuDriver
{
    /// <summary>
    /// Gets the number of available GPU drivers.
    /// </summary>
    public static int Count => Sdl.GetNumGpuDrivers();

    /// <summary>
    /// Determines whether the specified GPU driver supports the given shader formats.
    /// </summary>
    /// <param name="formatFlags">The shader format flags to check.</param>
    /// <param name="name">The name of the GPU driver, or <see langword="null"/> to check the default driver.</param>
    /// <returns><see langword="true"/> if the driver supports the shader formats; otherwise, <see langword="false"/>.</returns>
    public static bool SupportsShaderFormats(GpuShaderFormats formatFlags, string? name)
    {
        if (name is null)
        {
            return Sdl.GpuSupportsShaderFormats(formatFlags, null);
        }

        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.GpuSupportsShaderFormats(formatFlags, namePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Determines whether the specified GPU driver supports the given property group.
    /// </summary>
    /// <param name="properties">The property group to check.</param>
    /// <returns><see langword="true"/> if the driver supports the property group; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the property group is <see langword="null"/>.</exception>
    public static bool SupportsProperties(PropertyGroup properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return Sdl.GpuSupportsProperties(properties.ID);
    }

    /// <summary>
    /// Gets the names of all available GPU drivers.
    /// </summary>
    /// <returns>An array of GPU driver names, or <see langword="null"/> if no drivers are available.</returns>
    public static string[]? GetNames()
    {
        var count = Count;
        if (count == 0)
        {
            return null;
        }

        var names = new string[count];
        for (var i = 0; i < count; i++)
        {
            var namePtr = Sdl.GetGpuDriver(i);
            names[i] = Marshal.PtrToStringUTF8((nint)namePtr) ?? string.Empty;
        }

        return names;
    }

    /// <summary>
    /// Gets the texel block size of the specified GPU texture format.
    /// </summary>
    /// <param name="format">The GPU texture format.</param>
    /// <returns>The texel block size.</returns>
    public static uint GetTextureFormatTexelBlockSize(GpuTextureFormat format) =>
        Sdl.GpuTextureFormatTexelBlockSize(format);

    /// <summary>
    /// Calculates the size of a GPU texture with the specified format, dimensions, and depth or layer count.
    /// </summary>
    /// <param name="format">The GPU texture format.</param>
    /// <param name="size">The dimensions of the texture.</param>
    /// <param name="depthOrLayerCount">The depth or layer count of the texture.</param>
    /// <returns>The calculated texture size.</returns>
    public static uint CalculateTextureFormatSize(
        GpuTextureFormat format,
        Size size,
        uint depthOrLayerCount
    ) =>
        Sdl.CalculateGpuTextureFormatSize(
            format,
            (uint)size.Width,
            (uint)size.Height,
            depthOrLayerCount
        );
}
