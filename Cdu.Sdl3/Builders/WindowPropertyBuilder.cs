using System.Drawing;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Builders;

/// <summary>
/// A builder class for createing a window with properties.
/// </summary>
public sealed class WindowPropertyBuilder
{
    private readonly List<Exception> _exceptions = [];

    private PropertyGroup? _properties;

    /// <summary>
    /// Sets whether the window should always be on top.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window always on top; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder AlwaysOnTop(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateAlwaysOnTopBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be borderless.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window borderless; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Borderless(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateBorderlessBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should constrain popups.
    /// </summary>
    /// <param name="value"><see langword="true"/> to constrain popups; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder ConstrainPopup(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateConstrainPopupBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be focusable.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window focusable; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Focusable(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateFocusableBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should use an external graphics context.
    /// </summary>
    /// <param name="value"><see langword="true"/> to use an external graphics context; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithExternalGraphicsContext(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateExternalGraphicsContextBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the window creation flags based on the specified <see cref="WindowBuilder"/>.
    /// </summary>
    /// <param name="builder">The <see cref="WindowBuilder"/> instance containing the desired window flags.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithWindowBuilder(WindowBuilder builder)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(
                Sdl.PropWindowCreateFlagsNumber,
                unchecked((long)builder.Flags)
            );

            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be fullscreen.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window fullscreen; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Fullscreen(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateFullscreenBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the size of the window.
    /// </summary>
    /// <param name="size">The desired size of the window.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithSize(Size size)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWidthNumber, size.Width);
            _properties!.SetProperty(Sdl.PropWindowCreateHeightNumber, size.Height);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should have high pixel density.
    /// </summary>
    /// <param name="value"><see langword="true"/> to enable high pixel density; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder HighPixelDensityEnabled(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateHighPixelDensityBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be maximized.
    /// </summary>
    /// <param name="value"><see langword="true"/> to maximize the window; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Maximized(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateMaximizedBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be a menu.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window a menu; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder AsMenu(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateMenuBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should have Metal enabled.
    /// </summary>
    /// <param name="value"><see langword="true"/> to enable Metal; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder MetalEnabled(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateMetalBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be minimized.
    /// </summary>
    /// <param name="value"><see langword="true"/> to minimize the window; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Minimized(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateMinimizedBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be modal.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window modal; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder AsModal(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateModalBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should have the mouse grabbed.
    /// </summary>
    /// <param name="value"><see langword="true"/> to grab the mouse; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithMouseGrabbed(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateMouseGrabbedBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should have OpenGL enabled.
    /// </summary>
    /// <param name="value"><see langword="true"/> to enable OpenGL; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder OpenGLEnabled(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateOpenGLBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the parent window.
    /// </summary>
    /// <param name="parent">The parent window, or <see langword="null"/> if there is no parent.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public unsafe WindowPropertyBuilder WithParent(Window? parent)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(
                Sdl.PropWindowCreateParentPointer,
                parent is null ? 0 : (nint)parent.Handle
            );

            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be resizable.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window resizable; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Resizable(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateResizableBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the window title.
    /// </summary>
    /// <param name="value">The window title, or <see langword="null"/> for no title.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithTitle(string? value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateTitleString, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be transparent.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window transparent; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Transparent(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateTransparentBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be a tooltip.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window a tooltip; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder AsTooltip(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateTooltipBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should be a utility window.
    /// </summary>
    /// <param name="value"><see langword="true"/> to make the window a utility window; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder AsUtility(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateUtilityBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the window should have Vulkan enabled.
    /// </summary>
    /// <param name="value"><see langword="true"/> to enable Vulkan; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder VulkanEnabled(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateVulkanBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the position of the window.
    /// </summary>
    /// <param name="position">The position of the window.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder Positioned(Point position)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateXNumber, position.X);
            _properties!.SetProperty(Sdl.PropWindowCreateYNumber, position.Y);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the window position to be undefined.
    /// </summary>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithUndefinedPosition()
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateXNumber, Sdl.WindowPosUndefined);
            _properties!.SetProperty(Sdl.PropWindowCreateYNumber, Sdl.WindowPosUndefined);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the window position to be centered.
    /// </summary>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithCenteredPosition()
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateXNumber, Sdl.WindowPosCentered);
            _properties!.SetProperty(Sdl.PropWindowCreateYNumber, Sdl.WindowPosCentered);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Cocoa window pointer for the window.
    /// </summary>
    /// <param name="pointer">The Cocoa window pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithCocoaWindowPointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateCocoaWindowPointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Cocoa view pointer for the window.
    /// </summary>
    /// <param name="pointer">The Cocoa view pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithCocoaViewPointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateCocoaViewPointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the window scene pointer for the window.
    /// </summary>
    /// <param name="pointer">The window scene pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithWindowScenePointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWindowScenePointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether the Wayland surface role is custom.
    /// </summary>
    /// <param name="value"><see langword="true"/> if the Wayland surface role is custom; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WaylandSurfaceRoleIsCustom(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWaylandSurfaceRoleCustomBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets whether Wayland should create an EGL window.
    /// </summary>
    /// <param name="value"><see langword="true"/> if Wayland should create an EGL window; otherwise, <see langword="false"/>.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WaylandCreatesEglWindow(bool value)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWaylandCreateEglWindowBoolean, value);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Wayland WL surface pointer for the window.
    /// </summary>
    /// <param name="pointer">The Wayland WL surface pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithWaylandWLSurfacePointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWaylandWLSurfacePointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Win32 HWND pointer for the window.
    /// </summary>
    /// <param name="pointer">The Win32 HWND pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithWin32HwndPointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWin32HwndPointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Win32 pixel format HWND pointer for the window.
    /// </summary>
    /// <param name="pointer">The Win32 pixel format HWND pointer.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithWin32PixelFormatHwndPointer(nint pointer)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateWin32PixelFormatHwndPointer, pointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the X11 window number for the window.
    /// </summary>
    /// <param name="windowNumber">The X11 window number.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithX11Window(int windowNumber)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateX11WindowNumber, windowNumber);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Emscripten canvas ID for the window.
    /// </summary>
    /// <param name="canvasId">The Emscripten canvas ID.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithEmscriptenCanvasId(string? canvasId)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(Sdl.PropWindowCreateEmscriptenCanvasIdString, canvasId);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Emscripten keyboard element for the window.
    /// </summary>
    /// <param name="keyboardElement">The Emscripten keyboard element.</param>
    /// <returns>The current <see cref="WindowPropertyBuilder"/> instance.</returns>
    public WindowPropertyBuilder WithEmscriptenKeyboardElement(string? keyboardElement)
    {
        try
        {
            InitProperties();
            _properties!.SetProperty(
                Sdl.PropWindowCreateEmscriptenKeyboardElementString,
                keyboardElement
            );

            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Builds the window with the specified properties.
    /// </summary>
    /// <returns>The created <see cref="Window"/> instance.</returns>
    /// <exception cref="AggregateException">Thrown if there were errors during the building process.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window could not be created.</exception>
    public unsafe Window Build()
    {
        if (_exceptions.Count > 0)
        {
            throw new AggregateException(
                "Failed to build window due to one or more errors.",
                _exceptions
            );
        }

        InitProperties();
        var handle = Sdl.CreateWindowWithProperties(_properties!.ID);
        try
        {
            return handle is null
                ? throw new InvalidOperationException($"Failed to create window: {Sdl.GetError()}.")
                : new Window(handle);
        }
        finally
        {
            _properties?.Dispose();
        }
    }

    /// <summary>
    /// Tries to build the window with the specified properties.
    /// </summary>
    /// <param name="window">The created <see cref="Window"/> instance if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the build failed; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the window was successfully built; otherwise, <see langword="false"/>.</returns>
    public bool TryBuild(out Window? window, out string? error)
    {
        try
        {
            window = Build();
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

    private void InitProperties() => _properties ??= new PropertyGroup();
}
