namespace Vmc.Sdl3.Internals;

/// <summary>
/// A class with utility methods for internal use within the Vmc.Sdl3 library.
/// </summary>
internal static class Utilities
{
    /// <summary>
    /// Converts a time value from nanoseconds to ticks.
    /// </summary>
    /// <param name="nanoseconds">The time value in nanoseconds.</param>
    /// <returns>The equivalent time value in ticks.</returns>
    public static long NanosecondsToTicks(long nanoseconds) => nanoseconds / 100;
}
