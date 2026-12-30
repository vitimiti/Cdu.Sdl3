using System.Drawing;
using Cdu.Sdl3.IO;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Internals;

/// <summary>
/// A class with utility methods for internal use within the Cdu.Sdl3 library.
/// </summary>
internal static unsafe class InternalUtilities
{
    /// <summary>
    /// Creates a <see cref="PathInfo"/> instance from a native SDL path info structure.
    /// </summary>
    /// <param name="nativePathInfo">The native SDL path info structure.</param>
    /// <returns>A <see cref="PathInfo"/> instance representing the path info.</returns>
    public static PathInfo CreatePathInfoFromNative(Sdl.PathInfo nativePathInfo) =>
        new(
            nativePathInfo.Type,
            nativePathInfo.Size,
            DateTimeOffset.UnixEpoch.AddTicks(NanosecondsToTicks(nativePathInfo.CreateTime)),
            DateTimeOffset.UnixEpoch.AddTicks(NanosecondsToTicks(nativePathInfo.ModifyTime)),
            DateTimeOffset.UnixEpoch.AddTicks(NanosecondsToTicks(nativePathInfo.AccessTime))
        );

    /// <summary>
    /// Creates a native SDL path info structure from a managed <see cref="PathInfo"/> instance.
    /// </summary>
    /// <param name="pathInfo">The managed <see cref="PathInfo"/> instance.</param>
    /// <returns>A native SDL path info structure representing the path info.</returns>
    public static Sdl.PathInfo CreateNativePathInfoFromManaged(PathInfo pathInfo) =>
        new()
        {
            Type = pathInfo.Type,
            Size = pathInfo.Size,
            CreateTime = TicksToNanoseconds(pathInfo.CreateTime.UtcTicks),
            ModifyTime = TicksToNanoseconds(pathInfo.ModifyTime.UtcTicks),
            AccessTime = TicksToNanoseconds(pathInfo.AccessTime.UtcTicks),
        };

    /// <summary>
    /// Converts an array of managed <see cref="Color"/> instances to an array of native SDL color structures.
    /// </summary>
    /// <param name="colors">The array of managed <see cref="Color"/> instances.</param>
    /// <returns>An array of native SDL color structures representing the colors.</returns>
    public static Sdl.Color[] CreateNativeColors(ReadOnlySpan<Color> colors)
    {
        var result = new Sdl.Color[colors.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            result[i] = new Sdl.Color
            {
                R = colors[i].R,
                G = colors[i].G,
                B = colors[i].B,
                A = colors[i].A,
            };
        }

        return result;
    }

    /// <summary>
    /// Converts an array of native SDL color structures to an array of managed <see cref="Color"/> instances.
    /// </summary>
    /// <param name="colors">The array of native SDL color structures.</param>
    /// <returns>An array of managed <see cref="Color"/> instances representing the colors.</returns>
    public static Color[] CreateManagedColors(ReadOnlySpan<Sdl.Color> colors)
    {
        var result = new Color[colors.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            result[i] = Color.FromArgb(colors[i].A, colors[i].R, colors[i].G, colors[i].B);
        }

        return result;
    }

    public static Sdl.DisplayMode GetNativeDisplayModeFromManaged(DisplayMode mode) =>
        new Sdl.DisplayMode
        {
            DisplayID = mode.DisplayID,
            Format = mode.Format,
            W = mode.Size.Width,
            H = mode.Size.Height,
            PixelDensity = mode.PixelDensity,
            RefreshRate = mode.RefreshRate,
            RefreshRateNumerator = mode.RefreshRateFraction.Numerator,
            RefreshRateDenominator = mode.RefreshRateFraction.Denominator,
            Internal = (Sdl.DisplayModeData*)mode.Internal,
        };

    public static DisplayMode CreateManagedDisplayModeFromNative(Sdl.DisplayMode* mode) =>
        new()
        {
            DisplayID = mode->DisplayID,
            Format = mode->Format,
            Size = new Size(mode->W, mode->H),
            PixelDensity = mode->PixelDensity,
            RefreshRate = mode->RefreshRate,
            RefreshRateFraction = (mode->RefreshRateNumerator, mode->RefreshRateDenominator),
            Internal = (nint)mode->Internal,
        };

    private static long NanosecondsToTicks(long nanoseconds) => nanoseconds / 100;

    private static long TicksToNanoseconds(long ticks) => ticks * 100;
}
