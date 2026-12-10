using Cdu.Sdl3.IO;

namespace Cdu.Sdl3.Internals;

/// <summary>
/// A class with utility methods for internal use within the Cdu.Sdl3 library.
/// </summary>
internal static class InternalUtilities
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

    private static long NanosecondsToTicks(long nanoseconds) => nanoseconds / 100;

    private static long TicksToNanoseconds(long ticks) => ticks * 100;
}
