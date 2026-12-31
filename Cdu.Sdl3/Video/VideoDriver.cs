using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Provides access to video driver information and screen saver control.
/// </summary>
public static unsafe class VideoDriver
{
    /// <summary>
    /// Gets the number of available video drivers.
    /// </summary>
    public static int Count => Sdl.GetNumVideoDrivers();

    /// <summary>
    /// Gets the name of the current video driver.
    /// </summary>
    public static string? Current => Marshal.PtrToStringUTF8((nint)Sdl.GetCurrentVideoDriver());

    /// <summary>
    /// Gets the current system theme.
    /// </summary>
    public static SystemTheme SystemTheme => Sdl.GetSystemTheme();

    /// <summary>
    /// Gets a value indicating whether the screen saver is enabled.
    /// </summary>
    public static bool IsScreenSaverEnabled => Sdl.ScreenSaverEnabled();

    /// <summary>
    /// Enumerates the available video drivers.
    /// </summary>
    public static string[]? Enumerate()
    {
        var count = Count;
        if (count == 0)
        {
            return null;
        }

        var drivers = new string[count];
        for (var i = 0; i < count; i++)
        {
            var result = Sdl.GetVideoDriver(i);
            drivers[i] = Marshal.PtrToStringUTF8((nint)result) ?? string.Empty;
        }

        return drivers;
    }

    /// <summary>
    /// Enables or disables the screen saver.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable, <see langword="false"/> to disable.</param>
    public static void EnableScreenSaver(bool enabled)
    {
        bool result = enabled ? Sdl.EnableScreenSaver() : Sdl.DisableScreenSaver();
        if (!result)
        {
            throw new InvalidOperationException(
                $"Failed to {(enabled ? "enable" : "disable")} screen saver: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to enable or disable the screen saver.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable, <see langword="false"/> to disable.</param>
    /// <param name="error">The error message if the operation fails, otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the operation succeeds, otherwise <see langword="false"/>.</returns>
    public static bool TryEnableScreenSaver(bool enabled, out string? error)
    {
        try
        {
            EnableScreenSaver(enabled);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }
}
