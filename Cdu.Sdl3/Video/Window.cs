using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Extensions;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the hit test callback for a window.
/// </summary>
/// <param name="window">The window for which the hit test is performed.</param>
/// <param name="area">The area of the window to test.</param>
/// <returns>The result of the hit test.</returns>
public delegate HitTestResult HitTestCallback(Window window, Point area);

/// <summary>
/// Represents a window in the SDL3 video subsystem.
/// </summary>
public sealed unsafe class Window : IDisposable
{
    private static readonly WindowCallbacks Callbacks = new();

    private readonly bool _ownsHandle;

    private bool _disposed;
    private GCHandle _callbacksHandle;

    /// <summary>
    /// Gets the handle to the underlying SDL window.
    /// </summary>
    internal Sdl.Window* Handle { get; }

    /// <summary>
    /// Gets the parent window of this window, if any.
    /// </summary>
    public Window? Parent
    {
        get
        {
            ThrowIfDisposed();
            var parentHandle = Sdl.GetWindowParent(Handle);
            return parentHandle is null ? null : new Window(parentHandle, ownsHandle: false);
        }
    }

    /// <summary>
    /// Gets the window options (flags) for this window.
    /// </summary>
    public WindowOptions Flags
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetWindowFlags(Handle);
        }
    }

    /// <summary>
    /// Gets the title of the window.
    /// </summary>
    public string Title
    {
        get
        {
            ThrowIfDisposed();
            return Marshal.PtrToStringUTF8((nint)Sdl.GetWindowTitle(Handle)) ?? string.Empty;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the window has a surface.
    /// </summary>
    public bool HasSurface
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.WindowHasSurface(Handle);
        }
    }

    /// <summary>
    /// Gets a value indicating whether the keyboard is grabbed for this window.
    /// </summary>
    public bool KeyboardGrabbed
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetWindowKeyboardGrab(Handle);
        }
    }

    /// <summary>
    /// Gets a value indicating whether the mouse is grabbed for this window.
    /// </summary>
    public bool MouseGrabbed
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetWindowMouseGrab(Handle);
        }
    }

    /// <summary>
    /// Gets the mouse rectangle for this window, if any.
    /// </summary>
    public Rectangle? MouseRectangle
    {
        get
        {
            ThrowIfDisposed();
            var rect = Sdl.GetWindowMouseRect(Handle);
            return rect is null ? null : Rectangle.FromRect(*rect);
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Window"/> class with the specified handle and ownership flag.
    /// </summary>
    /// <param name="handle">The handle to the SDL window.</param>
    /// <param name="ownsHandle">A value indicating whether this instance owns the handle.</param>
    internal Window(Sdl.Window* handle, bool ownsHandle = true)
    {
        Handle = handle;
        _ownsHandle = ownsHandle;
    }

    /// <summary>
    /// Enumerates all windows currently managed by SDL.
    /// </summary>
    /// <returns>An array of <see cref="Window"/> instances representing the currently managed windows.</returns>
    /// <exception cref="InvalidOperationException">Thrown if SDL fails to enumerate the windows.</exception>
    public static Window[] Enumerate()
    {
        var ptr = Sdl.GetWindows(out var count);
        if (ptr is null)
        {
            throw new InvalidOperationException($"Failed to enumerate windows: {Sdl.GetError()}.");
        }

        try
        {
            var windows = new Window[count];
            for (var i = 0; i < count; i++)
            {
                windows[i] = new Window(ptr[i], ownsHandle: false);
            }

            return windows;
        }
        finally
        {
            Sdl.Free(ptr);
        }
    }

    /// <summary>
    /// Tries to enumerate all windows currently managed by SDL.
    /// </summary>
    /// <param name="windows">When this method returns, contains an array of <see cref="Window"/> instances representing the currently managed windows, or <see langword="null"/> if the enumeration failed.</param>
    /// <param name="error">When this method returns, contains the error message if the enumeration failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the enumeration succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryEnumerate(out Window[]? windows, out string? error)
    {
        try
        {
            windows = Enumerate();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            windows = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets a <see cref="Window"/> instance corresponding to the specified window ID.
    /// </summary>
    /// <param name="id">The ID of the window.</param>
    /// <returns>A <see cref="Window"/> instance representing the window with the specified ID.</returns>
    /// <exception cref="InvalidOperationException">Thrown if SDL fails to get the window from the ID.</exception>
    public static Window FromID(WindowID id)
    {
        var handle = Sdl.GetWindowFromID(id);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to get window from ID: {Sdl.GetError()}."
            )
            : new Window(handle, ownsHandle: false);
    }

    /// <summary>
    /// Tries to get a <see cref="Window"/> instance corresponding to the specified window ID.
    /// </summary>
    /// <param name="id">The ID of the window.</param>
    /// <param name="window">When this method returns, contains a <see cref="Window"/> instance representing the window with the specified ID, or <see langword="null"/> if the operation failed.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the operation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryFromID(WindowID id, out Window? window, out string? error)
    {
        try
        {
            window = FromID(id);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            window = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the currently grabbed window, if any.
    /// </summary>
    /// <returns>A <see cref="Window"/> instance representing the currently grabbed window, or <see langword="null"/> if no window is grabbed.</returns>
    public static Window? GetGrabbed()
    {
        var handle = Sdl.GetGrabbedWindow();
        return handle is null ? null : new Window(handle, ownsHandle: false);
    }

    /// <summary>
    /// Gets the current OpenGL window.
    /// </summary>
    /// <returns>A <see cref="Window"/> instance representing the current OpenGL window.</returns>
    /// <exception cref="InvalidOperationException">Thrown if SDL fails to get the current OpenGL window.</exception>
    public static Window GetCurrentOpenGL()
    {
        var handle = Sdl.GLGetCurrentWindow();
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to get current OpenGL window: {Sdl.GetError()}."
            )
            : new Window(handle, ownsHandle: false);
    }

    /// <summary>
    /// Tries to get the current OpenGL window.
    /// </summary>
    /// <param name="window">When this method returns, contains a <see cref="Window"/> instance representing the current OpenGL window, or <see langword="null"/> if the operation failed.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the operation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetCurrentOpenGL(out Window? window, out string? error)
    {
        try
        {
            window = GetCurrentOpenGL();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            window = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Disposes the window and releases its resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed || !_ownsHandle)
        {
            return;
        }

        _disposed = true;
        if (_callbacksHandle.IsAllocated)
        {
            _callbacksHandle.Free();
        }

        Sdl.DestroyWindow(Handle);
    }

    /// <summary>
    /// Gets the display associated with the window.
    /// </summary>
    /// <returns>A <see cref="Display"/> instance representing the display for the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if SDL fails to get the display for the window.</exception>
    public Display GetDisplay()
    {
        ThrowIfDisposed();
        var id = Sdl.GetDisplayForWindow(Handle);
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to get display for window: {Sdl.GetError()}."
            )
            : new Display(id);
    }

    /// <summary>
    /// Tries to get the display associated with the window.
    /// </summary>
    /// <param name="display">When this method returns, contains a <see cref="Display"/> instance representing the display for the window, or <see langword="null"/> if the operation failed.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the operation succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryGetDisplay(out Display? display, out string? error)
    {
        try
        {
            display = GetDisplay();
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
    /// Gets the pixel density of the window.
    /// </summary>
    /// <returns>The pixel density of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the pixel density cannot be retrieved.</exception>
    public float GetPixelDensity()
    {
        ThrowIfDisposed();
        var density = Sdl.GetWindowPixelDensity(Handle);
        return density is 0
            ? throw new InvalidOperationException(
                $"Failed to get window pixel density: {Sdl.GetError()}."
            )
            : density;
    }

    /// <summary>
    /// Tries to get the pixel density of the window.
    /// </summary>
    /// <param name="density">When this method returns, contains the pixel density if successful; otherwise, 0.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the pixel density was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetPixelDensity(out float density, out string? error)
    {
        try
        {
            density = GetPixelDensity();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            density = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the display scale of the window.
    /// </summary>
    /// <returns>The display scale of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the display scale cannot be retrieved.</exception>
    public float GetDisplayScale()
    {
        ThrowIfDisposed();
        var scale = Sdl.GetWindowDisplayScale(Handle);
        return scale is 0
            ? throw new InvalidOperationException(
                $"Failed to get window display scale: {Sdl.GetError()}."
            )
            : scale;
    }

    /// <summary>
    /// Tries to get the display scale of the window.
    /// </summary>
    /// <param name="scale">When this method returns, contains the display scale if successful; otherwise, 0.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the display scale was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetDisplayScale(out float scale, out string? error)
    {
        try
        {
            scale = GetDisplayScale();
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
    /// Sets the fullscreen display mode for the window.
    /// </summary>
    /// <param name="mode">The fullscreen display mode, or <see langword="null"/> to use the native fullscreen mode.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the fullscreen mode cannot be set.</exception>
    public void SetFullScreenMode(DisplayMode? mode)
    {
        ThrowIfDisposed();
        if (mode is null)
        {
            if (!Sdl.SetWindowFullscreenMode(Handle, null))
            {
                throw new InvalidOperationException(
                    $"Failed to set window to fullscreen mode: {Sdl.GetError()}."
                );
            }
        }
        else
        {
            var sdlMode = InternalUtilities.GetNativeDisplayModeFromManaged(mode.Value);
            if (!Sdl.SetWindowFullscreenMode(Handle, &sdlMode))
            {
                throw new InvalidOperationException(
                    $"Failed to set window to fullscreen mode: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Tries to set the fullscreen display mode for the window.
    /// </summary>
    /// <param name="mode">The fullscreen display mode, or <see langword="null"/> to use the native fullscreen mode.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the fullscreen mode was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetFullScreenMode(DisplayMode? mode, out string? error)
    {
        try
        {
            SetFullScreenMode(mode);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the fullscreen display mode configured for the window.
    /// </summary>
    /// <returns>The configured fullscreen display mode.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the fullscreen mode cannot be retrieved.</exception>
    public DisplayMode GetFullScreenMode()
    {
        ThrowIfDisposed();
        var sdlMode = Sdl.GetWindowFullscreenMode(Handle);
        return sdlMode is null
            ? throw new InvalidOperationException(
                $"Failed to get window fullscreen mode: {Sdl.GetError()}."
            )
            : InternalUtilities.CreateManagedDisplayModeFromNative(sdlMode);
    }

    /// <summary>
    /// Tries to get the fullscreen display mode configured for the window.
    /// </summary>
    /// <param name="mode">When this method returns, contains the fullscreen display mode if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the fullscreen mode was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetFullScreenMode(out DisplayMode mode, out string? error)
    {
        try
        {
            mode = GetFullScreenMode();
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
    /// Gets the ICC profile associated with the window.
    /// </summary>
    /// <returns>A byte array containing the ICC profile.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the ICC profile cannot be retrieved.</exception>
    public byte[] GetIccProfile()
    {
        ThrowIfDisposed();
        var ptr = Sdl.GetWindowICCProfile(Handle, out var size);
        if (ptr is null)
        {
            throw new InvalidOperationException(
                $"Failed to get window ICC profile: {Sdl.GetError()}."
            );
        }

        try
        {
            var buffer = new byte[size];
            Marshal.Copy((nint)ptr, buffer, 0, (int)size);
            return buffer;
        }
        finally
        {
            Sdl.Free(ptr);
        }
    }

    /// <summary>
    /// Tries to get the ICC profile associated with the window.
    /// </summary>
    /// <param name="profile">When this method returns, contains the ICC profile if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the ICC profile was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetIccProfile(out byte[]? profile, out string? error)
    {
        try
        {
            profile = GetIccProfile();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            profile = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the pixel format used by the window.
    /// </summary>
    /// <returns>The pixel format used by the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the pixel format cannot be retrieved.</exception>
    public PixelFormat GetPixelFormat()
    {
        ThrowIfDisposed();
        var format = Sdl.GetWindowPixelFormat(Handle);
        return format == 0
            ? throw new InvalidOperationException(
                $"Failed to get window pixel format: {Sdl.GetError()}."
            )
            : format;
    }

    /// <summary>
    /// Tries to get the pixel format used by the window.
    /// </summary>
    /// <param name="format">When this method returns, contains the pixel format if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the pixel format was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetPixelFormat(out PixelFormat format, out string? error)
    {
        try
        {
            format = GetPixelFormat();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            format = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the unique ID of the window.
    /// </summary>
    /// <returns>The unique ID of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window ID cannot be retrieved.</exception>
    public WindowID GetWindowID()
    {
        ThrowIfDisposed();
        var id = Sdl.GetWindowID(Handle);
        return id == 0
            ? throw new InvalidOperationException($"Failed to get window ID: {Sdl.GetError()}.")
            : id;
    }

    /// <summary>
    /// Tries to get the unique ID of the window.
    /// </summary>
    /// <param name="id">When this method returns, contains the window ID if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window ID was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetWindowID(out WindowID id, out string? error)
    {
        try
        {
            id = GetWindowID();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            id = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the property group associated with the window.
    /// </summary>
    /// <returns>The property group associated with the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window properties cannot be retrieved.</exception>
    public WindowPropertyGroup GetProperties()
    {
        ThrowIfDisposed();
        var props = Sdl.GetWindowProperties(Handle);
        return props == 0
            ? throw new InvalidOperationException(
                $"Failed to get window properties: {Sdl.GetError()}."
            )
            : new WindowPropertyGroup(props);
    }

    /// <summary>
    /// Tries to get the property group associated with the window.
    /// </summary>
    /// <param name="properties">When this method returns, contains the window properties if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window properties were retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProperties(out WindowPropertyGroup properties, out string? error)
    {
        try
        {
            properties = GetProperties();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            properties = null!;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the title of the window.
    /// </summary>
    /// <param name="title">The new window title.</param>
    /// <exception cref="ArgumentException">Thrown if <paramref name="title"/> is <see langword="null"/> or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the title cannot be set.</exception>
    public void SetTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var titlePtr = (byte*)Marshal.StringToCoTaskMemUTF8(title);
        try
        {
            if (!Sdl.SetWindowTitle(Handle, titlePtr))
            {
                throw new InvalidOperationException(
                    $"Unable to set the window title to '{title}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)titlePtr);
        }
    }

    /// <summary>
    /// Tries to set the title of the window.
    /// </summary>
    /// <param name="title">The new window title.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the title was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetTitle(string title, out string? error)
    {
        try
        {
            SetTitle(title);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the icon of the window.
    /// </summary>
    /// <param name="icon">The surface to use as the window icon.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="icon"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the icon cannot be set.</exception>
    public void SetIcon(Surface icon)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(icon);
        if (!Sdl.SetWindowIcon(Handle, icon.Handle))
        {
            throw new InvalidOperationException(
                $"Unable to set the window icon: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the icon of the window.
    /// </summary>
    /// <param name="icon">The surface to use as the window icon.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the icon was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetIcon(Surface icon, out string? error)
    {
        try
        {
            SetIcon(icon);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the position of the window.
    /// </summary>
    /// <param name="position">The new window position.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the position cannot be set.</exception>
    public void SetPosition(Point position)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowPosition(Handle, position.X, position.Y))
        {
            throw new InvalidOperationException(
                $"Unable to set the window position to '{position}': {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the position of the window.
    /// </summary>
    /// <param name="position">The new window position.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the position was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetPosition(Point position, out string? error)
    {
        try
        {
            SetPosition(position);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the position of the window.
    /// </summary>
    /// <returns>The position of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the position cannot be retrieved.</exception>
    public Point GetPosition()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowPosition(Handle, out int x, out int y)
            ? throw new InvalidOperationException(
                $"Unable to get the window position: {Sdl.GetError()}."
            )
            : new Point(x, y);
    }

    /// <summary>
    /// Tries to get the position of the window.
    /// </summary>
    /// <param name="position">When this method returns, contains the window position if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the position was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetPosition(out Point position, out string? error)
    {
        try
        {
            position = GetPosition();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            position = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the window position to an undefined position.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the position cannot be set.</exception>
    public void SetPositionAsUndefined()
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowPosition(Handle, Sdl.WindowPosUndefined, Sdl.WindowPosUndefined))
        {
            throw new InvalidOperationException(
                $"Unable to set the window position as undefined: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the window position to an undefined position.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the position was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetPositionAsUndefined(out string? error)
    {
        try
        {
            SetPositionAsUndefined();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the window position to the platform-defined centered position.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the position cannot be set.</exception>
    public void SetPositionAsCentered()
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowPosition(Handle, Sdl.WindowPosCentered, Sdl.WindowPosCentered))
        {
            throw new InvalidOperationException(
                $"Unable to set the window position as centered: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the window position to the platform-defined centered position.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the position was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetPositionAsCentered(out string? error)
    {
        try
        {
            SetPositionAsCentered();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the size of the window.
    /// </summary>
    /// <param name="size">The new window size.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the size cannot be set.</exception>
    public void SetSize(Size size)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowSize(Handle, size.Width, size.Height))
        {
            throw new InvalidOperationException(
                $"Unable to set the window size: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the size of the window.
    /// </summary>
    /// <param name="size">The new window size.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the size was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetSize(Size size, out string? error)
    {
        try
        {
            SetSize(size);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the size of the window.
    /// </summary>
    /// <returns>The size of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the size cannot be retrieved.</exception>
    public Size GetSize()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowSize(Handle, out int width, out int height)
            ? throw new InvalidOperationException(
                $"Unable to get the window size: {Sdl.GetError()}."
            )
            : new Size(width, height);
    }

    /// <summary>
    /// Tries to get the size of the window.
    /// </summary>
    /// <param name="size">When this method returns, contains the window size if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the size was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetSize(out Size size, out string? error)
    {
        try
        {
            size = GetSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            size = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the usable safe area of the window.
    /// </summary>
    /// <returns>The usable safe area of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the safe area cannot be retrieved.</exception>
    public Rectangle GetSafeArea()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowSafeArea(Handle, out Sdl.Rect rect)
            ? throw new InvalidOperationException(
                $"Unable to get the window safe area: {Sdl.GetError()}."
            )
            : Rectangle.FromRect(rect);
    }

    /// <summary>
    /// Tries to get the usable safe area of the window.
    /// </summary>
    /// <param name="safeArea">When this method returns, contains the safe area if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the safe area was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetSafeArea(out Rectangle safeArea, out string? error)
    {
        try
        {
            safeArea = GetSafeArea();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            safeArea = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the minimum and maximum aspect ratios of the window.
    /// </summary>
    /// <param name="aspectRatio">The minimum and maximum aspect ratios.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the aspect ratio cannot be set.</exception>
    public void SetAspectRatio((float Minimum, float Maximum) aspectRatio)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowAspectRatio(Handle, aspectRatio.Minimum, aspectRatio.Maximum))
        {
            throw new InvalidOperationException(
                $"Unable to set the window aspect ratio: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the minimum and maximum aspect ratios of the window.
    /// </summary>
    /// <param name="aspectRatio">The minimum and maximum aspect ratios.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the aspect ratio was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetAspectRatio((float Minimum, float Maximum) aspectRatio, out string? error)
    {
        try
        {
            SetAspectRatio(aspectRatio);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the minimum and maximum aspect ratios of the window.
    /// </summary>
    /// <returns>The minimum and maximum aspect ratios of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the aspect ratio cannot be retrieved.</exception>
    public (float Minimum, float Maximum) GetAspectRatio()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowAspectRatio(Handle, out float minAspect, out float maxAspect)
            ? throw new InvalidOperationException(
                $"Unable to get the window aspect ratio: {Sdl.GetError()}."
            )
            : ((float Minimum, float Maximum))(minAspect, maxAspect);
    }

    /// <summary>
    /// Tries to get the minimum and maximum aspect ratios of the window.
    /// </summary>
    /// <param name="aspectRatio">When this method returns, contains the aspect ratio if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the aspect ratio was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetAspectRatio(out (float Minimum, float Maximum) aspectRatio, out string? error)
    {
        try
        {
            aspectRatio = GetAspectRatio();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            aspectRatio = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the thickness of each window border.
    /// </summary>
    /// <returns>A tuple containing the top, left, bottom, and right border thicknesses.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the border size cannot be retrieved.</exception>
    public (int Top, int Left, int Bottom, int Right) GetBorderSize()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowBorderSize(
            Handle,
            out int top,
            out int left,
            out int bottom,
            out int right
        )
            ? throw new InvalidOperationException(
                $"Unable to get the window border size: {Sdl.GetError()}."
            )
            : (top, left, bottom, right);
    }

    /// <summary>
    /// Tries to get the thickness of each window border.
    /// </summary>
    /// <param name="borderSize">When this method returns, contains the top, left, bottom, and right border thicknesses if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the border size was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBorderSize(
        out (int Top, int Left, int Bottom, int Right) borderSize,
        out string? error
    )
    {
        try
        {
            borderSize = GetBorderSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            borderSize = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the size of the window in pixels.
    /// </summary>
    /// <returns>The size of the window in pixels.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the pixel size cannot be retrieved.</exception>
    public Size GetSizeInPixels()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowSizeInPixels(Handle, out int width, out int height)
            ? throw new InvalidOperationException(
                $"Unable to get the window size in pixels: {Sdl.GetError()}."
            )
            : new Size(width, height);
    }

    /// <summary>
    /// Tries to get the size of the window in pixels.
    /// </summary>
    /// <param name="size">When this method returns, contains the pixel size if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the pixel size was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetSizeInPixels(out Size size, out string? error)
    {
        try
        {
            size = GetSizeInPixels();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            size = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the minimum size of the window.
    /// </summary>
    /// <param name="size">The minimum window size.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the minimum size cannot be set.</exception>
    public void SetMinimumSize(Size size)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowMinimumSize(Handle, size.Width, size.Height))
        {
            throw new InvalidOperationException(
                $"Unable to set the window minimum size: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the minimum size of the window.
    /// </summary>
    /// <param name="size">The minimum window size.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the minimum size was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetMinimumSize(Size size, out string? error)
    {
        try
        {
            SetMinimumSize(size);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the minimum size of the window.
    /// </summary>
    /// <returns>The minimum size of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the minimum size cannot be retrieved.</exception>
    public Size GetMinimumSize()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowMinimumSize(Handle, out int minWidth, out int minHeight)
            ? throw new InvalidOperationException(
                $"Unable to get the window minimum size: {Sdl.GetError()}."
            )
            : new Size(minWidth, minHeight);
    }

    /// <summary>
    /// Sets the maximum size of the window.
    /// </summary>
    /// <param name="size">The maximum window size.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the maximum size cannot be set.</exception>
    public void SetMaximumSize(Size size)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowMaximumSize(Handle, size.Width, size.Height))
        {
            throw new InvalidOperationException(
                $"Unable to set the window maximum size: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the maximum size of the window.
    /// </summary>
    /// <param name="size">The maximum window size.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the maximum size was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetMaximumSize(Size size, out string? error)
    {
        try
        {
            SetMaximumSize(size);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the maximum size of the window.
    /// </summary>
    /// <returns>The maximum size of the window.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the maximum size cannot be retrieved.</exception>
    public Size GetMaximumSize()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowMaximumSize(Handle, out int maxWidth, out int maxHeight)
            ? throw new InvalidOperationException(
                $"Unable to get the window maximum size: {Sdl.GetError()}."
            )
            : new Size(maxWidth, maxHeight);
    }

    /// <summary>
    /// Tries to get the maximum size of the window.
    /// </summary>
    /// <param name="size">When this method returns, contains the maximum size if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the maximum size was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetMaximumSize(out Size size, out string? error)
    {
        try
        {
            size = GetMaximumSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            size = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Tries to get the minimum size of the window.
    /// </summary>
    /// <param name="size">When this method returns, contains the minimum size if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the minimum size was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetMinimumSize(out Size size, out string? error)
    {
        try
        {
            size = GetMinimumSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            size = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window is decorated with a border.
    /// </summary>
    /// <param name="bordered"><see langword="true"/> to show a border; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the bordered state cannot be set.</exception>
    public void SetBordered(bool bordered)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowBordered(Handle, bordered))
        {
            throw new InvalidOperationException(
                $"Unable to set the window bordered state: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window is decorated with a border.
    /// </summary>
    /// <param name="bordered"><see langword="true"/> to show a border; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the bordered state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetBordered(bool bordered, out string? error)
    {
        try
        {
            SetBordered(bordered);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window is resizable.
    /// </summary>
    /// <param name="resizable"><see langword="true"/> to allow resizing; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the resizable state cannot be set.</exception>
    public void SetResizable(bool resizable)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowResizable(Handle, resizable))
        {
            throw new InvalidOperationException(
                $"Unable to set the window resizable state: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window is resizable.
    /// </summary>
    /// <param name="resizable"><see langword="true"/> to allow resizing; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the resizable state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetResizable(bool resizable, out string? error)
    {
        try
        {
            SetResizable(resizable);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window remains above other windows.
    /// </summary>
    /// <param name="alwaysOnTop"><see langword="true"/> to keep the window on top; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the always-on-top state cannot be set.</exception>
    public void SetAlwaysOnTop(bool alwaysOnTop)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowAlwaysOnTop(Handle, alwaysOnTop))
        {
            throw new InvalidOperationException(
                $"Unable to set the window always on top state: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window remains above other windows.
    /// </summary>
    /// <param name="alwaysOnTop"><see langword="true"/> to keep the window on top; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the always-on-top state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetAlwaysOnTop(bool alwaysOnTop, out string? error)
    {
        try
        {
            SetAlwaysOnTop(alwaysOnTop);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window fills the document area.
    /// </summary>
    /// <param name="fillDocument"><see langword="true"/> to fill the document area; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the fill-document state cannot be set.</exception>
    public void SetFillDocument(bool fillDocument)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowFillDocument(Handle, fillDocument))
        {
            throw new InvalidOperationException(
                $"Unable to set the window fill document state: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window fills the document area.
    /// </summary>
    /// <param name="fillDocument"><see langword="true"/> to fill the document area; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the fill-document state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetFillDocument(bool fillDocument, out string? error)
    {
        try
        {
            SetFillDocument(fillDocument);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Shows the window.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be shown.</exception>
    public void Show()
    {
        ThrowIfDisposed();
        if (!Sdl.ShowWindow(Handle))
        {
            throw new InvalidOperationException($"Unable to show the window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to show the window.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was shown successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryShow(out string? error)
    {
        try
        {
            Show();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Hides the window.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be hidden.</exception>
    public void Hide()
    {
        ThrowIfDisposed();
        if (!Sdl.HideWindow(Handle))
        {
            throw new InvalidOperationException($"Unable to hide the window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to hide the window.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was hidden successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryHide(out string? error)
    {
        try
        {
            Hide();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Raises the window above other windows.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be raised.</exception>
    public void Raise()
    {
        ThrowIfDisposed();
        if (!Sdl.RaiseWindow(Handle))
        {
            throw new InvalidOperationException($"Unable to raise the window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to raise the window above other windows.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was raised successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryRaise(out string? error)
    {
        try
        {
            Raise();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Maximizes the window.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be maximized.</exception>
    public void Maximize()
    {
        ThrowIfDisposed();
        if (!Sdl.MaximizeWindow(Handle))
        {
            throw new InvalidOperationException(
                $"Unable to maximize the window: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to maximize the window.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was maximized successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryMaximize(out string? error)
    {
        try
        {
            Maximize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Minimizes the window.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be minimized.</exception>
    public void Minimize()
    {
        ThrowIfDisposed();
        if (!Sdl.MinimizeWindow(Handle))
        {
            throw new InvalidOperationException(
                $"Unable to minimize the window: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to minimize the window.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was minimized successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryMinimize(out string? error)
    {
        try
        {
            Minimize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Restores the window to its previous state.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be restored.</exception>
    public void Restore()
    {
        ThrowIfDisposed();
        if (!Sdl.RestoreWindow(Handle))
        {
            throw new InvalidOperationException($"Unable to restore the window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to restore the window to its previous state.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was restored successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryRestore(out string? error)
    {
        try
        {
            Restore();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window uses fullscreen mode.
    /// </summary>
    /// <param name="fullScreen"><see langword="true"/> to enter fullscreen mode; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the fullscreen state cannot be set.</exception>
    public void SetAsFullScreen(bool fullScreen)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowFullscreen(Handle, fullScreen))
        {
            throw new InvalidOperationException(
                $"Unable to set fullscreen mode: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window uses fullscreen mode.
    /// </summary>
    /// <param name="fullScreen"><see langword="true"/> to enter fullscreen mode; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the fullscreen state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetAsFullScreen(bool fullScreen, out string? error)
    {
        try
        {
            SetAsFullScreen(fullScreen);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Synchronizes the window with the platform.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be synchronized.</exception>
    public void Sync()
    {
        ThrowIfDisposed();
        if (!Sdl.SyncWindow(Handle))
        {
            throw new InvalidOperationException($"Unable to sync the window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to synchronize the window with the platform.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was synchronized successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySync(out string? error)
    {
        try
        {
            Sync();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the window's SDL surface.
    /// </summary>
    /// <returns>The window surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the window surface cannot be retrieved.</exception>
    public Surface GetSurface()
    {
        var handle = Sdl.GetWindowSurface(Handle);
        return handle is null
            ? throw new InvalidOperationException(
                $"Unable to get the window surface: {Sdl.GetError()}."
            )
            : new Surface(handle, ownsHandle: false);
    }

    /// <summary>
    /// Tries to get the window's SDL surface.
    /// </summary>
    /// <param name="surface">When this method returns, contains the window surface if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window surface was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetSurface(out Surface? surface, out string? error)
    {
        try
        {
            surface = GetSurface();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            surface = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the VSync mode for the window.
    /// </summary>
    /// <param name="vsync">The VSync mode to set for the window.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the VSync mode fails.</exception>
    /// <remarks>
    /// To enable VSync, choose the number of vertical refreshes that will cause a synchronization event:
    /// <list type="bullet">
    /// <item>
    /// <description>1: Enabled with every vertical refresh.</description>
    /// </item>
    /// <item>
    /// <description>2: Enabled with every second vertical refresh.</description>
    /// </item>
    /// <item>
    /// <description>3: Enabled with every third vertical refresh.</description>
    /// </item>
    /// </list>
    /// And you can continue like so. Call it like: <c>window.SetVSync((VSync)1)</c>, for example, to enable VSync with every vertical refresh.
    /// </remarks>
    public void SetVSync(VSync vsync)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowSurfaceVSync(Handle, (int)vsync))
        {
            throw new InvalidOperationException($"Unable to set VSync: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set the VSync mode for the window.
    /// </summary>
    /// <param name="vsync">The VSync mode to set for the window.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the VSync mode was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetVSync(VSync vsync, out string? error)
    {
        try
        {
            SetVSync(vsync);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the VSync mode currently used by the window.
    /// </summary>
    /// <returns>The current VSync mode.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the VSync mode cannot be retrieved.</exception>
    public VSync GetVSync()
    {
        ThrowIfDisposed();
        return !Sdl.GetWindowSurfaceVSync(Handle, out int vsync)
            ? throw new InvalidOperationException($"Unable to get VSync: {Sdl.GetError()}.")
            : (VSync)vsync;
    }

    /// <summary>
    /// Tries to get the VSync mode currently used by the window.
    /// </summary>
    /// <param name="vsync">When this method returns, contains the current VSync mode if successful; otherwise, the default value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the VSync mode was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetVSync(out VSync vsync, out string? error)
    {
        try
        {
            vsync = GetVSync();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            vsync = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Copies the window surface to the display.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be updated.</exception>
    public void UpdateSurface()
    {
        ThrowIfDisposed();
        if (!Sdl.UpdateWindowSurface(Handle))
        {
            throw new InvalidOperationException(
                $"Unable to update window surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to copy the window surface to the display.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the surface was updated successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryUpdateSurface(out string? error)
    {
        try
        {
            UpdateSurface();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Copies the specified rectangles of the window surface to the display.
    /// </summary>
    /// <param name="rectangles">The rectangles to update.</param>
    /// <exception cref="InvalidOperationException">Thrown if the surface rectangles cannot be updated.</exception>
    public void UpdateSurface(ReadOnlySpan<Rectangle> rectangles)
    {
        var rects = new Sdl.Rect[rectangles.Length];
        for (int i = 0; i < rectangles.Length; i++)
        {
            rects[i] = rectangles[i].ToRect();
        }

        fixed (Sdl.Rect* rectsPtr = rects)
        {
            if (!Sdl.UpdateWindowSurfaceRects(Handle, rectsPtr, rects.Length))
            {
                throw new InvalidOperationException(
                    $"Unable to update window surface rects: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Tries to copy the specified rectangles of the window surface to the display.
    /// </summary>
    /// <param name="rectangles">The rectangles to update.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the surface rectangles were updated successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryUpdateSurface(ReadOnlySpan<Rectangle> rectangles, out string? error)
    {
        try
        {
            UpdateSurface(rectangles);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Releases the window surface.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window surface cannot be destroyed.</exception>
    public void DestroySurface()
    {
        ThrowIfDisposed();
        if (!Sdl.DestroyWindowSurface(Handle))
        {
            throw new InvalidOperationException(
                $"Unable to destroy window surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to release the window surface.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window surface was destroyed successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryDestroySurface(out string? error)
    {
        try
        {
            DestroySurface();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window grabs keyboard input.
    /// </summary>
    /// <param name="grabbed"><see langword="true"/> to grab keyboard input; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the keyboard grab state cannot be set.</exception>
    public void SetKeyboardGrab(bool grabbed)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowKeyboardGrab(Handle, grabbed))
        {
            throw new InvalidOperationException($"Unable to set keyboard grab: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set whether the window grabs keyboard input.
    /// </summary>
    /// <param name="grabbed"><see langword="true"/> to grab keyboard input; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the keyboard grab state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetKeyboardGrab(bool grabbed, out string? error)
    {
        try
        {
            SetKeyboardGrab(grabbed);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window grabs mouse input.
    /// </summary>
    /// <param name="grabbed"><see langword="true"/> to grab mouse input; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the mouse grab state cannot be set.</exception>
    public void SetMouseGrab(bool grabbed)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowMouseGrab(Handle, grabbed))
        {
            throw new InvalidOperationException($"Unable to set mouse grab: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set whether the window grabs mouse input.
    /// </summary>
    /// <param name="grabbed"><see langword="true"/> to grab mouse input; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the mouse grab state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetMouseGrab(bool grabbed, out string? error)
    {
        try
        {
            SetMouseGrab(grabbed);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the rectangle within which the mouse is confined for the window.
    /// </summary>
    /// <param name="rectangle">The mouse confinement rectangle, or <see langword="null"/> to remove confinement.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the mouse rectangle cannot be set.</exception>
    public void SetMouseRectangle(Rectangle? rectangle)
    {
        ThrowIfDisposed();
        if (rectangle.HasValue)
        {
            var rect = rectangle.Value.ToRect();
            if (!Sdl.SetWindowMouseRect(Handle, &rect))
            {
                throw new InvalidOperationException(
                    $"Unable to set mouse rectangle: {Sdl.GetError()}."
                );
            }
        }
        else
        {
            if (!Sdl.SetWindowMouseRect(Handle, null))
            {
                throw new InvalidOperationException(
                    $"Unable to set mouse rectangle: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Tries to set the rectangle within which the mouse is confined for the window.
    /// </summary>
    /// <param name="rectangle">The mouse confinement rectangle, or <see langword="null"/> to remove confinement.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the mouse rectangle was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetMouseRectangle(Rectangle? rectangle, out string? error)
    {
        try
        {
            SetMouseRectangle(rectangle);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the opacity of the window.
    /// </summary>
    /// <param name="opacity">The window opacity, typically from 0 for transparent to 1 for opaque.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the opacity cannot be set.</exception>
    public void SetOpacity(float opacity)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowOpacity(Handle, opacity))
        {
            throw new InvalidOperationException($"Unable to set window opacity: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set the opacity of the window.
    /// </summary>
    /// <param name="opacity">The window opacity, typically from 0 for transparent to 1 for opaque.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the opacity was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetOpacity(float opacity, out string? error)
    {
        try
        {
            SetOpacity(opacity);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the opacity of the window.
    /// </summary>
    /// <returns>The window opacity.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the opacity cannot be retrieved.</exception>
    public float GetOpacity()
    {
        ThrowIfDisposed();
        var opacity = Sdl.GetWindowOpacity(Handle);
        return opacity is -1F
            ? throw new InvalidOperationException(
                $"Unable to get window opacity: {Sdl.GetError()}."
            )
            : opacity;
    }

    /// <summary>
    /// Tries to get the opacity of the window.
    /// </summary>
    /// <param name="opacity">When this method returns, contains the window opacity if successful; otherwise, -1.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the opacity was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetOpacity(out float opacity, out string? error)
    {
        try
        {
            opacity = GetOpacity();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            opacity = -1F;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the parent window.
    /// </summary>
    /// <param name="parent">The parent window.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window or parent has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="parent"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the parent cannot be set.</exception>
    public void SetParent(Window parent)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(parent);
        if (!Sdl.SetWindowParent(Handle, parent.Handle))
        {
            throw new InvalidOperationException($"Unable to set window parent: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set the parent window.
    /// </summary>
    /// <param name="parent">The parent window.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the parent was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetParent(Window parent, out string? error)
    {
        try
        {
            SetParent(parent);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window is modal.
    /// </summary>
    /// <param name="modal"><see langword="true"/> to make the window modal; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the modal state cannot be set.</exception>
    public void SetModal(bool modal)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowModal(Handle, modal))
        {
            throw new InvalidOperationException($"Unable to set window modal: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set whether the window is modal.
    /// </summary>
    /// <param name="modal"><see langword="true"/> to make the window modal; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the modal state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetModal(bool modal, out string? error)
    {
        try
        {
            SetModal(modal);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets whether the window can receive keyboard focus.
    /// </summary>
    /// <param name="focusable"><see langword="true"/> to allow keyboard focus; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the focusable state cannot be set.</exception>
    public void SetFocusable(bool focusable)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowFocusable(Handle, focusable))
        {
            throw new InvalidOperationException(
                $"Unable to set window focusable: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set whether the window can receive keyboard focus.
    /// </summary>
    /// <param name="focusable"><see langword="true"/> to allow keyboard focus; otherwise, <see langword="false"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the focusable state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetFocusable(bool focusable, out string? error)
    {
        try
        {
            SetFocusable(focusable);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Shows the platform-specific system menu for the window.
    /// </summary>
    /// <param name="position">The position at which to show the system menu.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the system menu cannot be shown.</exception>
    public void ShowSystemMenu(Point position)
    {
        ThrowIfDisposed();
        if (!Sdl.ShowWindowSystemMenu(Handle, position.X, position.Y))
        {
            throw new InvalidOperationException(
                $"Unable to show window system menu: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to show the platform-specific system menu for the window.
    /// </summary>
    /// <param name="position">The position at which to show the system menu.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the system menu was shown successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryShowSystemMenu(Point position, out string? error)
    {
        try
        {
            ShowSystemMenu(position);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the callback used to determine how the window responds to hit testing.
    /// </summary>
    /// <param name="callback">The hit-test callback, or <see langword="null"/> to remove it.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the hit-test callback cannot be set.</exception>
    public void SetHitTest(HitTestCallback? callback)
    {
        ThrowIfDisposed();
        bool result;
        if (callback is null)
        {
            result = Sdl.SetWindowHitTest(Handle, null, null);
        }
        else
        {
            _callbacksHandle = GCHandle.Alloc(Callbacks);
            result = Sdl.SetWindowHitTest(
                Handle,
                &HitTestCallbackHandler,
                (void*)GCHandle.ToIntPtr(_callbacksHandle)
            );
        }

        if (!result)
        {
            throw new InvalidOperationException(
                $"Unable to set window hit test: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the callback used to determine how the window responds to hit testing.
    /// </summary>
    /// <param name="callback">The hit-test callback, or <see langword="null"/> to remove it.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the hit-test callback was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetHitTest(HitTestCallback? callback, out string? error)
    {
        try
        {
            SetHitTest(callback);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the shape of the window.
    /// </summary>
    /// <param name="shape">The shape surface, or <see langword="null"/> to remove a custom shape.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the shape cannot be set.</exception>
    public void SetShape(Surface? shape)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowShape(Handle, shape is null ? null : shape.Handle))
        {
            throw new InvalidOperationException($"Unable to set window shape: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to set the shape of the window.
    /// </summary>
    /// <param name="shape">The shape surface, or <see langword="null"/> to remove a custom shape.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the shape was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetShape(Surface? shape, out string? error)
    {
        try
        {
            SetShape(shape);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Requests that the window flash using the specified operation.
    /// </summary>
    /// <param name="operation">The flash operation to perform.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window cannot be flashed.</exception>
    public void Flash(FlashOperation operation)
    {
        ThrowIfDisposed();
        if (!Sdl.FlashWindow(Handle, operation))
        {
            throw new InvalidOperationException($"Unable to flash window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to request that the window flash using the specified operation.
    /// </summary>
    /// <param name="operation">The flash operation to perform.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the window was flashed successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryFlash(FlashOperation operation, out string? error)
    {
        try
        {
            Flash(operation);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the taskbar progress state of the window.
    /// </summary>
    /// <param name="state">The taskbar progress state.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the progress state cannot be set.</exception>
    public void SetProgressState(ProgressState state)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowProgressState(Handle, state))
        {
            throw new InvalidOperationException(
                $"Unable to set window progress state: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the taskbar progress state of the window.
    /// </summary>
    /// <param name="state">The taskbar progress state.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the progress state was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetProgressState(ProgressState state, out string? error)
    {
        try
        {
            SetProgressState(state);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the taskbar progress state of the window.
    /// </summary>
    /// <returns>The taskbar progress state.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the progress state cannot be retrieved.</exception>
    public ProgressState GetProgressState()
    {
        ThrowIfDisposed();
        var state = Sdl.GetWindowProgressState(Handle);
        return state is ProgressState.Invalid
            ? throw new InvalidOperationException(
                $"Unable to get window progress state: {Sdl.GetError()}."
            )
            : state;
    }

    /// <summary>
    /// Tries to get the taskbar progress state of the window.
    /// </summary>
    /// <param name="state">When this method returns, contains the progress state if successful; otherwise, <see cref="ProgressState.Invalid"/>.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the progress state was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProgressState(out ProgressState state, out string? error)
    {
        try
        {
            state = GetProgressState();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            state = ProgressState.Invalid;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the taskbar progress value of the window.
    /// </summary>
    /// <param name="value">The taskbar progress value.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the progress value cannot be set.</exception>
    public void SetProgressValue(float value)
    {
        ThrowIfDisposed();
        if (!Sdl.SetWindowProgressValue(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to set window progress value: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the taskbar progress value of the window.
    /// </summary>
    /// <param name="value">The taskbar progress value.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the progress value was set successfully; otherwise, <see langword="false"/>.</returns>
    public bool TrySetProgressValue(float value, out string? error)
    {
        try
        {
            SetProgressValue(value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the taskbar progress value of the window.
    /// </summary>
    /// <returns>The taskbar progress value.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the progress value cannot be retrieved.</exception>
    public float GetProgressValue()
    {
        ThrowIfDisposed();
        var value = Sdl.GetWindowProgressValue(Handle);
        return value is -1F
            ? throw new InvalidOperationException(
                $"Unable to get window progress value: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the taskbar progress value of the window.
    /// </summary>
    /// <param name="value">When this method returns, contains the progress value if successful; otherwise, -1.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the progress value was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProgressValue(out float value, out string? error)
    {
        try
        {
            value = GetProgressValue();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = -1F;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Makes the specified OpenGL context current for the window.
    /// </summary>
    /// <param name="context">The OpenGL context to make current.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the OpenGL context cannot be made current.</exception>
    public void MakeCurrent(GLContext context)
    {
        ThrowIfDisposed();
        if (!Sdl.GLMakeCurrent(Handle, context.Handle))
        {
            throw new InvalidOperationException(
                $"Unable to make GL context current: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to make the specified OpenGL context current for the window.
    /// </summary>
    /// <param name="context">The OpenGL context to make current.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the OpenGL context was made current successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryMakeCurrent(GLContext context, out string? error)
    {
        try
        {
            MakeCurrent(context);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the EGL surface associated with the window.
    /// </summary>
    /// <returns>The EGL surface handle.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the EGL surface cannot be retrieved.</exception>
    public nint GetEglSurface()
    {
        ThrowIfDisposed();
        var surface = Sdl.EglGetWindowSurface(Handle);
        return surface == 0
            ? throw new InvalidOperationException(
                $"Failed to get EGL window surface: {Sdl.GetError()}."
            )
            : surface;
    }

    /// <summary>
    /// Tries to get the EGL surface associated with the window.
    /// </summary>
    /// <param name="surface">When this method returns, contains the EGL surface handle if successful; otherwise, 0.</param>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the EGL surface was retrieved successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGetEglSurface(out nint surface, out string? error)
    {
        try
        {
            surface = GetEglSurface();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            surface = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Swaps the OpenGL window buffers.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the window has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the OpenGL window buffers cannot be swapped.</exception>
    public void GLSwap()
    {
        ThrowIfDisposed();
        if (!Sdl.GLSwapWindow(Handle))
        {
            throw new InvalidOperationException($"Failed to swap GL window: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Tries to swap the OpenGL window buffers.
    /// </summary>
    /// <param name="error">When this method returns, contains the error message if the operation failed, or <see langword="null"/> if it succeeded.</param>
    /// <returns><see langword="true"/> if the OpenGL window buffers were swapped successfully; otherwise, <see langword="false"/>.</returns>
    public bool TryGLSwap(out string? error)
    {
        try
        {
            GLSwap();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static HitTestResult HitTestCallbackHandler(
        Sdl.Window* window,
        Sdl.Point* area,
        void* callbackData
    )
    {
        if (callbackData is null || area is null)
        {
            return HitTestResult.Normal;
        }

        var handle = GCHandle.FromIntPtr((nint)callbackData);
        return handle.Target is not WindowCallbacks callbacks
            ? HitTestResult.Normal
            : callbacks.HitTest?.Invoke(new Window(window), new Point(area->X, area->Y))
                ?? HitTestResult.Normal;
    }

    private sealed class WindowCallbacks
    {
        public HitTestCallback? HitTest { get; set; }
    }
}
