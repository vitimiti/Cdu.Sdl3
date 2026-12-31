using System.Drawing;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Builders;

/// <summary>
/// Provides a builder for creating SDL windows with various options.
/// </summary>
public sealed class WindowBuilder
{
    /// <summary>
    /// Gets the current window options flags.
    /// </summary>
    internal WindowOptions Flags { get; private set; } = WindowOptions.None;

    /// <summary>
    /// Sets the window to be full screen.
    /// </summary>
    public WindowBuilder AsFullScreen()
    {
        Flags |= WindowOptions.Fullscreen;
        return this;
    }

    /// <summary>
    /// Enables OpenGL for the window.
    /// </summary>
    public WindowBuilder OpenGLEnabled()
    {
        Flags |= WindowOptions.OpenGL;
        return this;
    }

    /// <summary>
    /// Sets the window to be hidden.
    /// </summary>
    public WindowBuilder Hidden()
    {
        Flags |= WindowOptions.Hidden;
        return this;
    }

    /// <summary>
    /// Sets the window to be borderless.
    /// </summary>
    public WindowBuilder Borderless()
    {
        Flags |= WindowOptions.Borderless;
        return this;
    }

    /// <summary>
    /// Sets the window to be resizable.
    /// </summary>
    public WindowBuilder Resizable()
    {
        Flags |= WindowOptions.Resizable;
        return this;
    }

    /// <summary>
    /// Sets the window to be minimized.
    /// </summary>
    public WindowBuilder Minimized()
    {
        Flags |= WindowOptions.Minimized;
        return this;
    }

    /// <summary>
    /// Sets the window to be maximized.
    /// </summary>
    public WindowBuilder Maximized()
    {
        Flags |= WindowOptions.Maximized;
        return this;
    }

    /// <summary>
    /// Sets the window to have the mouse grabbed.
    /// </summary>
    public WindowBuilder MouseGrabbed()
    {
        Flags |= WindowOptions.MouseGrabbed;
        return this;
    }

    /// <summary>
    /// Sets the window to have input focus.
    /// </summary>
    public WindowBuilder WithInputFocus()
    {
        Flags |= WindowOptions.InputFocus;
        return this;
    }

    /// <summary>
    /// Sets the window to have mouse focus.
    /// </summary>
    public WindowBuilder WithMouseFocus()
    {
        Flags |= WindowOptions.MouseFocus;
        return this;
    }

    /// <summary>
    /// Sets the window as an external window.
    /// </summary>
    public WindowBuilder AsExternal()
    {
        Flags |= WindowOptions.External;
        return this;
    }

    /// <summary>
    /// Sets the window as a modal window.
    /// </summary>
    public WindowBuilder AsModal()
    {
        Flags |= WindowOptions.Modal;
        return this;
    }

    /// <summary>
    /// Sets the window to have high pixel density.
    /// </summary>
    public WindowBuilder WithHighPixelDensity()
    {
        Flags |= WindowOptions.HighPixelDensity;
        return this;
    }

    /// <summary>
    /// Sets the window to have the mouse captured.
    /// </summary>
    public WindowBuilder WithMouseCaptured()
    {
        Flags |= WindowOptions.MouseCapture;
        return this;
    }

    /// <summary>
    /// Sets the window to always be on top.
    /// </summary>
    public WindowBuilder AlwaysOnTop()
    {
        Flags |= WindowOptions.AlwaysOnTop;
        return this;
    }

    /// <summary>
    /// Sets the window as a utility window.
    /// </summary>
    public WindowBuilder AsUtility()
    {
        Flags |= WindowOptions.Utility;
        return this;
    }

    /// <summary>
    /// Sets the window as a tooltip window.
    /// </summary>
    public WindowBuilder AsTooltip()
    {
        Flags |= WindowOptions.Tooltip;
        return this;
    }

    /// <summary>
    /// Sets the window as a popup menu window.
    /// </summary>
    public WindowBuilder AsPopupMenu()
    {
        Flags |= WindowOptions.PopupMenu;
        return this;
    }

    /// <summary>
    /// Sets the window to have the keyboard grabbed.
    /// </summary>
    public WindowBuilder WithKeyboardGrabbed()
    {
        Flags |= WindowOptions.KeyboardGrabbed;
        return this;
    }

    /// <summary>
    /// Enables Vulkan for the window.
    /// </summary>
    public WindowBuilder VulkanEnabled()
    {
        Flags |= WindowOptions.Vulkan;
        return this;
    }

    /// <summary>
    /// Enables Metal for the window.
    /// </summary>
    public WindowBuilder MetalEnabled()
    {
        Flags |= WindowOptions.Metal;
        return this;
    }

    /// <summary>
    /// Sets the window to be transparent.
    /// </summary>
    public WindowBuilder Transparent()
    {
        Flags |= WindowOptions.Transparent;
        return this;
    }

    /// <summary>
    /// Sets the window to be not focusable.
    /// </summary>
    public WindowBuilder NotFocusable()
    {
        Flags |= WindowOptions.NotFocusable;
        return this;
    }

    /// <summary>
    /// Builds a window with the specified title and size.
    /// </summary>
    /// <param name="title">The title of the window.</param>
    /// <param name="size">The size of the window.</param>
    /// <returns>The created window.</returns>
    /// <exception cref="ArgumentException">Thrown if the title is null or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the window could not be created.</exception>
    public unsafe Window Build(string title, Size size)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var titlePtr = (byte*)Marshal.StringToCoTaskMemUTF8(title);
        try
        {
            var handle = Sdl.CreateWindow(titlePtr, size.Width, size.Height, Flags);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Failed to create SDL window: {Sdl.GetError()}."
                )
                : new Window(handle);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)titlePtr);
        }
    }

    /// <summary>
    /// Tries to build a window with the specified title and size.
    /// </summary>
    /// <param name="title">The title of the window.</param>
    /// <param name="size">The size of the window.</param>
    /// <param name="window">The created window if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the window could not be created; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true" /> if the window was successfully created; otherwise, <see langword="false" />.</returns>
    public bool TryBuild(string title, Size size, out Window? window, out string? error)
    {
        try
        {
            window = Build(title, size);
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
    /// Builds a popup window with the specified parent, offset, and size.
    /// </summary>
    /// <param name="parent">The parent window.</param>
    /// <param name="offset">The offset of the popup window relative to the parent.</param>
    /// <param name="size">The size of the popup window.</param>
    /// <returns>The created popup window.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the parent window is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the popup window could not be created.</exception>
    public unsafe Window BuildAsPopup(Window parent, Point offset, Size size)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var handle = Sdl.CreatePopupWindow(
            parent.Handle,
            offset.X,
            offset.Y,
            size.Width,
            size.Height,
            Flags
        );

        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to create SDL popup window: {Sdl.GetError()}."
            )
            : new Window(handle);
    }

    /// <summary>
    /// Tries to build a popup window with the specified parent, offset, and size.
    /// </summary>
    /// <param name="parent">The parent window.</param>
    /// <param name="offset">The offset of the popup window relative to the parent.</param>
    /// <param name="size">The size of the popup window.</param>
    /// <param name="window">The created popup window if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the popup window could not be created; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true" /> if the popup window was successfully created; otherwise, <see langword="false" />.</returns>
    public bool TryBuildAsPopup(
        Window parent,
        Point offset,
        Size size,
        out Window? window,
        out string? error
    )
    {
        try
        {
            window = BuildAsPopup(parent, offset, size);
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
}
