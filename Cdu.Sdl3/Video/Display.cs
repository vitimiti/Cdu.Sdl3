using System.Drawing;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Extensions;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents a display connected to the system.
/// </summary>
public sealed unsafe class Display
{
    private readonly DisplayID _id;

    /// <summary>
    /// Gets the natural orientation of the display.
    /// </summary>
    public DisplayOrientation NaturalOrientation => Sdl.GetNaturalDisplayOrientation(_id);

    /// <summary>
    /// Gets the current orientation of the display.
    /// </summary>
    public DisplayOrientation CurrentOrientation => Sdl.GetCurrentDisplayOrientation(_id);

    /// <summary>
    /// Initializes a new instance of the <see cref="Display"/> class with the specified display ID.
    /// </summary>
    /// <param name="id">The display ID.</param>
    internal Display(DisplayID id) => _id = id;

    /// <summary>
    /// Enumerates all displays connected to the system.
    /// </summary>
    /// <returns>An array of <see cref="Display"/> objects representing the connected displays.</returns>
    public static Display[] Enumerate()
    {
        var ptr = Sdl.GetDisplays(out var count);
        if (ptr is null)
        {
            throw new InvalidOperationException($"Failed to enumerate displays: {Sdl.GetError()}.");
        }
        try
        {
            var displays = new Display[count];
            for (var i = 0; i < count; i++)
            {
                displays[i] = new Display(ptr[i]);
            }

            return displays;
        }
        finally
        {
            Sdl.Free(ptr);
        }
    }

    /// <summary>
    /// Tries to enumerate all displays connected to the system.
    /// </summary>
    /// <param name="displays">An array of <see cref="Display"/> objects representing the connected displays, or null if the operation fails.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool TryEnumerate(out Display[]? displays, out string? error)
    {
        try
        {
            displays = Enumerate();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            displays = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the primary display connected to the system.
    /// </summary>
    /// <returns>The primary <see cref="Display"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the primary display cannot be retrieved.</exception>
    public static Display GetPrimary()
    {
        var id = Sdl.GetPrimaryDisplay();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to get primary display: {Sdl.GetError()}."
            )
            : new Display(id);
    }

    /// <summary>
    /// Tries to get the primary display connected to the system.
    /// </summary>
    /// <param name="display">The primary <see cref="Display"/> if successful; otherwise, null.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetPrimary(out Display? display, out string? error)
    {
        try
        {
            display = GetPrimary();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            display = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the name of the display.
    /// </summary>
    /// <returns>The name of the display.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the display name cannot be retrieved.</exception>
    public string GetName()
    {
        var name = Sdl.GetDisplayName(_id);
        return name is null
            ? throw new InvalidOperationException($"Failed to get display name: {Sdl.GetError()}.")
            : Marshal.PtrToStringUTF8((nint)name) ?? string.Empty;
    }

    /// <summary>
    /// Tries to get the name of the display.
    /// </summary>
    /// <param name="name">The name of the display if successful; otherwise, null.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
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
    /// Gets the bounds of the display.
    /// </summary>
    /// <returns>A <see cref="Rectangle"/> representing the display bounds.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the display bounds cannot be retrieved.</exception>
    public Rectangle GetBounds() =>
        !Sdl.GetDisplayBounds(_id, out var rect)
            ? throw new InvalidOperationException(
                $"Failed to get display bounds: {Sdl.GetError()}."
            )
            : Rectangle.FromRect(rect);

    /// <summary>
    /// Tries to get the bounds of the display.
    /// </summary>
    /// <param name="bounds">The display bounds if successful; otherwise, null.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBounds(out Rectangle? bounds, out string? error)
    {
        try
        {
            bounds = GetBounds();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            bounds = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the usable bounds of the display.
    /// </summary>
    /// <returns>A <see cref="Rectangle"/> representing the usable display bounds.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the usable display bounds cannot be retrieved.</exception>
    public Rectangle GetUsableBounds() =>
        !Sdl.GetDisplayUsableBounds(_id, out var rect)
            ? throw new InvalidOperationException(
                $"Failed to get display usable bounds: {Sdl.GetError()}."
            )
            : Rectangle.FromRect(rect);

    /// <summary>
    /// Tries to get the usable bounds of the display.
    /// </summary>
    /// <param name="bounds">The usable display bounds if successful; otherwise, null.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetUsableBounds(out Rectangle? bounds, out string? error)
    {
        try
        {
            bounds = GetUsableBounds();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            bounds = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the content scale of the display.
    /// </summary>
    /// <returns>The content scale of the display.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the display content scale cannot be retrieved.</exception>
    public float GetContentScale()
    {
        var scale = Sdl.GetDisplayContentScale(_id);
        return scale is 0
            ? throw new InvalidOperationException(
                $"Failed to get display content scale: {Sdl.GetError()}."
            )
            : scale;
    }

    /// <summary>
    /// Tries to get the content scale of the display.
    /// </summary>
    /// <param name="scale">The content scale of the display if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetContentScale(out float scale, out string? error)
    {
        try
        {
            scale = GetContentScale();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            scale = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets all available fullscreen display modes for the display.
    /// </summary>
    /// <returns>An array of <see cref="DisplayMode"/> representing the fullscreen display modes.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the fullscreen display modes cannot be retrieved.</exception>
    public DisplayMode[] GetFullScreenModes()
    {
        var ptr = Sdl.GetFullscreenDisplayModes(_id, out var count);
        if (ptr is null)
        {
            throw new InvalidOperationException(
                $"Failed to get fullscreen display modes: {Sdl.GetError()}."
            );
        }

        try
        {
            var modes = new DisplayMode[count];
            for (var i = 0; i < count; i++)
            {
                modes[i] = InternalUtilities.CreateManagedDisplayModeFromNative(ptr[i]);
            }

            return modes;
        }
        finally
        {
            Sdl.Free(ptr);
        }
    }

    /// <summary>
    /// Tries to get all available fullscreen display modes for the display.
    /// </summary>
    /// <param name="modes">An array of <see cref="DisplayMode"/> representing the fullscreen display modes if successful; otherwise, null.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetFullScreenModes(out DisplayMode[]? modes, out string? error)
    {
        try
        {
            modes = GetFullScreenModes();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            modes = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the closest fullscreen display mode for the display.
    /// </summary>
    /// <param name="size">The desired display size.</param>
    /// <param name="refreshRate">The desired refresh rate.</param>
    /// <param name="includeHighDensityModes">Whether to include high-density modes.</param>
    /// <returns>The closest <see cref="DisplayMode"/> matching the specified criteria.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the closest fullscreen display mode cannot be retrieved.</exception>
    public DisplayMode GetClosestFullScreenMode(
        Size size,
        float refreshRate,
        bool includeHighDensityModes
    ) =>
        !Sdl.GetClosestFullscreenDisplayMode(
            _id,
            size.Width,
            size.Height,
            refreshRate,
            includeHighDensityModes,
            out var mode
        )
            ? throw new InvalidOperationException(
                $"Failed to get closest fullscreen display mode: {Sdl.GetError()}."
            )
            : InternalUtilities.CreateManagedDisplayModeFromNative(&mode);

    /// <summary>
    /// Tries to get the closest fullscreen display mode for the display.
    /// </summary>
    /// <param name="size">The desired display size.</param>
    /// <param name="refreshRate">The desired refresh rate.</param>
    /// <param name="includeHighDensityModes">Whether to include high-density modes.</param>
    /// <param name="mode">The closest <see cref="DisplayMode"/> matching the specified criteria if successful; otherwise, default.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetClosestFullScreenMode(
        Size size,
        float refreshRate,
        bool includeHighDensityModes,
        out DisplayMode mode,
        out string? error
    )
    {
        try
        {
            mode = GetClosestFullScreenMode(size, refreshRate, includeHighDensityModes);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            mode = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the desktop display mode for the display.
    /// </summary>
    /// <returns>The current desktop <see cref="DisplayMode"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the desktop display mode cannot be retrieved.</exception>
    public DisplayMode GetDesktopMode()
    {
        var mode = Sdl.GetDesktopDisplayMode(_id);
        return mode is null
            ? throw new InvalidOperationException(
                $"Failed to get desktop display mode: {Sdl.GetError()}."
            )
            : InternalUtilities.CreateManagedDisplayModeFromNative(mode);
    }

    /// <summary>
    /// Tries to get the desktop display mode for the display.
    /// </summary>
    /// <param name="mode">The current desktop <see cref="DisplayMode"/> if successful; otherwise, default.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetDesktopMode(out DisplayMode mode, out string? error)
    {
        try
        {
            mode = GetDesktopMode();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            mode = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the current display mode for the display.
    /// </summary>
    /// <returns>The current <see cref="DisplayMode"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the current display mode cannot be retrieved.</exception>
    public DisplayMode GetCurrentMode()
    {
        var mode = Sdl.GetCurrentDisplayMode(_id);
        return mode is null
            ? throw new InvalidOperationException(
                $"Failed to get current display mode: {Sdl.GetError()}."
            )
            : InternalUtilities.CreateManagedDisplayModeFromNative(mode);
    }

    /// <summary>
    /// Tries to get the current display mode for the display.
    /// </summary>
    /// <param name="mode">The current <see cref="DisplayMode"/> if successful; otherwise, default.</param>
    /// <param name="error">The error message if the operation fails, or null if it succeeds.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetCurrentMode(out DisplayMode mode, out string? error)
    {
        try
        {
            mode = GetCurrentMode();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            mode = default;
            error = ex.Message;
            return false;
        }
    }
}
