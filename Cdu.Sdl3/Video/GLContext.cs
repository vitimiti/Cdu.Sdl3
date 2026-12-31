using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents an OpenGL context associated with a display window.
/// </summary>
public sealed unsafe class GLContext : IDisposable
{
    /// <summary>
    /// Represents a callback that provides EGL platform attributes.
    /// </summary>
    /// <returns>An array of EGL platform attributes.</returns>
    public delegate nint[] EglPlatformAttributeCallback();

    /// <summary>
    /// Represents a callback that provides EGL surface attributes.
    /// </summary>
    /// <param name="eglDisplay">The EGL display.</param>
    /// <param name="eglConfig">The EGL configuration.</param>
    /// <returns>An array of EGL surface attributes.</returns>
    public delegate int[] EglSurfaceAttributeCallback(nint eglDisplay, nint eglConfig);

    /// <summary>
    /// Represents a callback that provides EGL context attributes.
    /// </summary>
    /// <param name="eglDisplay">The EGL display.</param>
    /// <param name="eglConfig">The EGL configuration.</param>
    /// <returns>An array of EGL context attributes.</returns>
    public delegate int[] EglContextAttributeCallback(nint eglDisplay, nint eglConfig);

    private static readonly GLContextCallbacks Callbacks = new();

    private readonly bool _ownsHandle;

    private bool _disposed;
    private GCHandle _callbacksHandle;

    /// <summary>
    /// Gets the handle to the underlying OpenGL context.
    /// </summary>
    internal nint Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GLContext"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The handle to the OpenGL context.</param>
    /// <param name="ownsHandle">Indicates whether this instance owns the handle.</param>
    internal GLContext(nint handle, bool ownsHandle = true)
    {
        Handle = handle;
        _ownsHandle = ownsHandle;
    }

    /// <summary>
    /// Gets the current OpenGL context.
    /// </summary>
    /// <returns>The current <see cref="GLContext"/>.</returns>
    public static GLContext GetCurrent()
    {
        var context = Sdl.GLGetCurrentContext();
        return context == 0
            ? throw new InvalidOperationException(
                $"Failed to get current GL context: {Sdl.GetError()}."
            )
            : new GLContext(context, ownsHandle: false);
    }

    /// <summary>
    /// Tries to get the current OpenGL context.
    /// </summary>
    /// <param name="context">The current <see cref="GLContext"/> if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the current context was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public static bool TryGetCurrent(out GLContext? context, out string? error)
    {
        try
        {
            context = GetCurrent();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            context = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Releases the resources used by the <see cref="GLContext"/> instance.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the GL context could not be destroyed.</exception>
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

        if (Callbacks.PlatformAttribResult is not null)
        {
            Sdl.Free(Callbacks.PlatformAttribResult);
            Callbacks.PlatformAttribResult = null;
        }
        if (Callbacks.SurfaceAttribResult is not null)
        {
            Sdl.Free(Callbacks.SurfaceAttribResult);
            Callbacks.SurfaceAttribResult = null;
        }
        if (Callbacks.ContextAttribResult is not null)
        {
            Sdl.Free(Callbacks.ContextAttribResult);
            Callbacks.ContextAttribResult = null;
        }

        if (!Sdl.GLDestroyContext(Handle))
        {
            throw new InvalidOperationException($"Failed to destroy GL context: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Checks if the specified OpenGL extension is supported.
    /// </summary>
    /// <param name="extension">The name of the OpenGL extension.</param>
    /// <returns><see langword="true" /> if the extension is supported; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the extension name is <see langword="null" /> or whitespace.</exception>
    public bool IsExtensionSupported(string extension)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);
        var extensionPtr = (byte*)Marshal.StringToCoTaskMemUTF8(extension);
        try
        {
            return Sdl.GLExtensionSupported(extensionPtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)extensionPtr);
        }
    }

    /// <summary>
    /// Gets the current EGL display.
    /// </summary>
    /// <returns>The current EGL display.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the current EGL display could not be retrieved.</exception>
    public nint GetCurrentEglDisplay()
    {
        ThrowIfDisposed();
        var display = Sdl.EglGetCurrentDisplay();
        return display == 0
            ? throw new InvalidOperationException(
                $"Failed to get current EGL display: {Sdl.GetError()}."
            )
            : display;
    }

    /// <summary>
    /// Tries to get the current EGL display.
    /// </summary>
    /// <param name="display">The current EGL display if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the current EGL display was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetCurrentEglDisplay(out nint display, out string? error)
    {
        try
        {
            display = GetCurrentEglDisplay();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            display = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the current EGL config.
    /// </summary>
    /// <returns>The current EGL config.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the current EGL config could not be retrieved.</exception>
    public nint GetCurrentEglConfig()
    {
        ThrowIfDisposed();
        var config = Sdl.EglGetCurrentConfig();
        return config == 0
            ? throw new InvalidOperationException(
                $"Failed to get current EGL config: {Sdl.GetError()}."
            )
            : config;
    }

    /// <summary>
    /// Tries to get the current EGL config.
    /// </summary>
    /// <param name="config">The current EGL config if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the current EGL config was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetCurrentEglConfig(out nint config, out string? error)
    {
        try
        {
            config = GetCurrentEglConfig();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            config = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the EGL attribute callbacks.
    /// </summary>
    /// <param name="platformAttrib">The platform attribute callback.</param>
    /// <param name="surfaceAttrib">The surface attribute callback.</param>
    /// <param name="contextAttrib">The context attribute callback.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    public void SetEglAttributeCallbacks(
        EglPlatformAttributeCallback? platformAttrib,
        EglSurfaceAttributeCallback? surfaceAttrib,
        EglContextAttributeCallback? contextAttrib
    )
    {
        ThrowIfDisposed();
        Callbacks.PlatformAttrib = platformAttrib;
        Callbacks.SurfaceAttrib = surfaceAttrib;
        Callbacks.ContextAttrib = contextAttrib;

        _callbacksHandle = GCHandle.Alloc(Callbacks);
        Sdl.EglSetAttributeCallbacks(
            &PlatformAttribCallbackHandler,
            &SurfaceAttribCallbackHandler,
            &ContextAttribCallbackHandler,
            (void*)GCHandle.ToIntPtr(_callbacksHandle)
        );
    }

    /// <summary>
    /// Sets the GL swap interval.
    /// </summary>
    /// <param name="interval">The GL swap interval to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL swap interval could not be set.</exception>
    public void SetSwapInterval(GLSwapInterval interval)
    {
        ThrowIfDisposed();
        if (!Sdl.GLSetSwapInterval((int)interval))
        {
            throw new InvalidOperationException(
                $"Failed to set GL swap interval to {interval}: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to set the GL swap interval.
    /// </summary>
    /// <param name="interval">The GL swap interval to set.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL swap interval was set successfully; otherwise, <see langword="false" />.</returns>
    public bool TrySetSwapInterval(GLSwapInterval interval, out string? error)
    {
        try
        {
            SetSwapInterval(interval);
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
    /// Gets the GL swap interval.
    /// </summary>
    /// <returns>The current GL swap interval.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL swap interval could not be retrieved.</exception>
    public GLSwapInterval GetSwapInterval()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetSwapInterval(out var interval)
            ? throw new InvalidOperationException(
                $"Failed to get GL swap interval: {Sdl.GetError()}."
            )
            : (GLSwapInterval)interval;
    }

    /// <summary>
    /// Tries to get the GL swap interval.
    /// </summary>
    /// <param name="interval">The current GL swap interval if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL swap interval was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetSwapInterval(out GLSwapInterval interval, out string? error)
    {
        try
        {
            interval = GetSwapInterval();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            interval = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL red size attribute.
    /// </summary>
    /// <returns>The GL red size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL red size attribute could not be retrieved.</exception>
    public int GetRedSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.RedSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL red size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL red size attribute.
    /// </summary>
    /// <param name="value">The GL red size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL red size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetRedSize(out int value, out string? error)
    {
        try
        {
            value = GetRedSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL green size attribute.
    /// </summary>
    /// <returns>The GL green size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL green size attribute could not be retrieved.</exception>
    /// <summary>
    /// Gets the GL green size attribute.
    /// </summary>
    /// <returns>The GL green size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL green size attribute could not be retrieved.</exception>
    public int GetGreenSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.GreenSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL green size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL green size attribute.
    /// </summary>
    /// <param name="value">The GL green size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL green size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetGreenSize(out int value, out string? error)
    {
        try
        {
            value = GetGreenSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL blue size attribute.
    /// </summary>
    /// <returns>The GL blue size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL blue size attribute could not be retrieved.</exception>
    public int GetBlueSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.BlueSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL blue size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL blue size attribute.
    /// </summary>
    /// <param name="value">The GL blue size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL blue size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetBlueSize(out int value, out string? error)
    {
        try
        {
            value = GetBlueSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL alpha size attribute.
    /// </summary>
    /// <returns>The GL alpha size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL alpha size attribute could not be retrieved.</exception>
    public int GetAlphaSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AlphaSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL alpha size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL alpha size attribute.
    /// </summary>
    /// <param name="value">The GL alpha size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL alpha size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetAlphaSize(out int value, out string? error)
    {
        try
        {
            value = GetAlphaSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL buffer size attribute.
    /// </summary>
    /// <returns>The GL buffer size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL buffer size attribute could not be retrieved.</exception>
    public int GetBufferSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.BufferSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL buffer size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL buffer size attribute.
    /// </summary>
    /// <param name="value">The GL buffer size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL buffer size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetBufferSize(out int value, out string? error)
    {
        try
        {
            value = GetBufferSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context uses double buffering.
    /// </summary>
    /// <returns><see langword="true" /> if double buffering is enabled; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL double buffer attribute could not be retrieved.</exception>
    public bool HasDoubleBuffer()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.DoubleBuffer, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL double buffer attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context uses double buffering.
    /// </summary>
    /// <param name="value"><see langword="true" /> if double buffering is enabled; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL double buffer attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryHasDoubleBuffer(out bool value, out string? error)
    {
        try
        {
            value = HasDoubleBuffer();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL depth size attribute.
    /// </summary>
    /// <returns>The GL depth size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL depth size attribute could not be retrieved.</exception>
    /// <summary>
    /// Gets the GL depth size attribute.
    /// </summary>
    /// <returns>The GL depth size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL depth size attribute could not be retrieved.</exception>
    public int GetDepthSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.DepthSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL depth size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL depth size attribute.
    /// </summary>
    /// <param name="value">The GL depth size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL depth size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetDepthSize(out int value, out string? error)
    {
        try
        {
            value = GetDepthSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL stencil size attribute.
    /// </summary>
    /// <returns>The GL stencil size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL stencil size attribute could not be retrieved.</exception>
    public int GetStencilSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.StencilSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL stencil size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL stencil size attribute.
    /// </summary>
    /// <param name="value">The GL stencil size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL stencil size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetStencilSize(out int value, out string? error)
    {
        try
        {
            value = GetStencilSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL accumulation buffer red size attribute.
    /// </summary>
    /// <returns>The GL accumulation buffer red size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL accumulation buffer red size attribute could not be retrieved.</exception>
    public int GetAccumRedSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AccumRedSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL accum red size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL accumulation buffer red size attribute.
    /// </summary>
    /// <param name="value">The GL accumulation buffer red size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL accumulation buffer red size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetAccumRedSize(out int value, out string? error)
    {
        try
        {
            value = GetAccumRedSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL accumulation buffer green size attribute.
    /// </summary>
    /// <returns>The GL accumulation buffer green size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL accumulation buffer green size attribute could not be retrieved.</exception>
    public int GetAccumGreenSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AccumGreenSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL accum green size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL accumulation buffer green size attribute.
    /// </summary>
    /// <param name="value">The GL accumulation buffer green size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL accumulation buffer green size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetAccumGreenSize(out int value, out string? error)
    {
        try
        {
            value = GetAccumGreenSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL accumulation buffer blue size attribute.
    /// </summary>
    /// <returns>The GL accumulation buffer blue size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL accumulation buffer blue size attribute could not be retrieved.</exception>
    public int GetAccumBlueSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AccumBlueSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL accum blue size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL accumulation buffer blue size attribute.
    /// </summary>
    /// <param name="value">The GL accumulation buffer blue size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL accumulation buffer blue size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetAccumBlueSize(out int value, out string? error)
    {
        try
        {
            value = GetAccumBlueSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL accumulation buffer alpha size attribute.
    /// </summary>
    /// <returns>The GL accumulation buffer alpha size attribute.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL accumulation buffer alpha size attribute could not be retrieved.</exception>
    public int GetAccumAlphaSize()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AccumAlphaSize, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL accum alpha size attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the GL accumulation buffer alpha size attribute.
    /// </summary>
    /// <param name="value">The GL accumulation buffer alpha size attribute if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL accumulation buffer alpha size attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetAccumAlphaSize(out int value, out string? error)
    {
        try
        {
            value = GetAccumAlphaSize();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context supports stereoscopic rendering.
    /// </summary>
    /// <returns><see langword="true" /> if stereoscopic rendering is enabled; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL stereo attribute could not be retrieved.</exception>
    public bool HasStereo()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.Stereo, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL stereo attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context supports stereoscopic rendering.
    /// </summary>
    /// <param name="value"><see langword="true" /> if stereoscopic rendering is enabled; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL stereo attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryHasStereo(out bool value, out string? error)
    {
        try
        {
            value = HasStereo();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the number of multisample buffers.
    /// </summary>
    /// <returns>The number of multisample buffers.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL multisample buffer attribute could not be retrieved.</exception>
    public int GetMultisampleBuffers()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.MultisampleBuffers, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL multisample buffers attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the number of multisample buffers.
    /// </summary>
    /// <param name="value">The number of multisample buffers if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL multisample buffer attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetMultisampleBuffers(out int value, out string? error)
    {
        try
        {
            value = GetMultisampleBuffers();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the number of multisamples per pixel.
    /// </summary>
    /// <returns>The number of multisamples per pixel.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL multisample samples attribute could not be retrieved.</exception>
    public int GetMultisampleSamples()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.MultisampleSamples, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL multisample samples attribute: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Tries to get the number of multisamples per pixel.
    /// </summary>
    /// <param name="value">The number of multisamples per pixel if successful; otherwise, 0.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL multisample samples attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetMultisampleSamples(out int value, out string? error)
    {
        try
        {
            value = GetMultisampleSamples();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = 0;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context uses an accelerated visual.
    /// </summary>
    /// <returns><see langword="true" /> if the visual is accelerated; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL accelerated visual attribute could not be retrieved.</exception>
    public bool HasAcceleratedVisual()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.AcceleratedVisual, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL accelerated visual attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context uses an accelerated visual.
    /// </summary>
    /// <param name="value"><see langword="true" /> if the visual is accelerated; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL accelerated visual attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryHasAcceleratedVisual(out bool value, out string? error)
    {
        try
        {
            value = HasAcceleratedVisual();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the major and minor GL context version.
    /// </summary>
    /// <returns>The GL context version.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a GL context version attribute could not be retrieved.</exception>
    public Version GetContextVersion()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextMajorVersion, out var major)
                ? throw new InvalidOperationException(
                    $"Failed to get GL context major version attribute: {Sdl.GetError()}."
                )
            : !Sdl.GLGetAttribute(Sdl.GLAttr.ContextMinorVersion, out var minor)
                ? throw new InvalidOperationException(
                    $"Failed to get GL context minor version attribute: {Sdl.GetError()}."
                )
            : new Version(major, minor);
    }

    /// <summary>
    /// Tries to get the major and minor GL context version.
    /// </summary>
    /// <param name="value">The GL context version if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context version was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetContextVersion(out Version? value, out string? error)
    {
        try
        {
            value = GetContextVersion();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the flags configured for the GL context.
    /// </summary>
    /// <returns>The GL context flags.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL context flags could not be retrieved.</exception>
    public GLContextFlag GetContextFlags()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextFlags, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL context flags attribute: {Sdl.GetError()}."
            )
            : (GLContextFlag)value;
    }

    /// <summary>
    /// Tries to get the flags configured for the GL context.
    /// </summary>
    /// <param name="value">The GL context flags if successful; otherwise, the default value.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context flags were retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetContextFlags(out GLContextFlag value, out string? error)
    {
        try
        {
            value = GetContextFlags();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL context profile mask.
    /// </summary>
    /// <returns>The GL context profile mask.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL context profile mask could not be retrieved.</exception>
    public GLProfile GetContextProfileMask()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextProfileMask, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL context profile mask attribute: {Sdl.GetError()}."
            )
            : (GLProfile)value;
    }

    /// <summary>
    /// Tries to get the GL context profile mask.
    /// </summary>
    /// <param name="value">The GL context profile mask if successful; otherwise, the default value.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context profile mask was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetContextProfileMask(out GLProfile value, out string? error)
    {
        try
        {
            value = GetContextProfileMask();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context is configured to share objects with the current context.
    /// </summary>
    /// <returns><see langword="true" /> if the context shares objects with the current context; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL share-with-current-context attribute could not be retrieved.</exception>
    public bool SharesWithCurrentContext()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ShareWithCurrentContext, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL share with current context attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context is configured to share objects with the current context.
    /// </summary>
    /// <param name="value"><see langword="true" /> if the context shares objects with the current context; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL share-with-current-context attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TrySharesWithCurrentContext(out bool value, out string? error)
    {
        try
        {
            value = SharesWithCurrentContext();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context framebuffer is sRGB capable.
    /// </summary>
    /// <returns><see langword="true" /> if the framebuffer is sRGB capable; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL framebuffer sRGB capability attribute could not be retrieved.</exception>
    public bool IsSrgbCapable()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.FrameBufferSrgbCapable, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL frame buffer sRGB capable attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context framebuffer is sRGB capable.
    /// </summary>
    /// <param name="value"><see langword="true" /> if the framebuffer is sRGB capable; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL framebuffer sRGB capability attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryIsSrgbCapable(out bool value, out string? error)
    {
        try
        {
            value = IsSrgbCapable();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL context release behavior.
    /// </summary>
    /// <returns>The GL context release behavior.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL context release behavior could not be retrieved.</exception>
    public GLContextReleaseFlag GetContextReleaseBehavior()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextReleaseBehavior, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL context release behavior attribute: {Sdl.GetError()}."
            )
            : (GLContextReleaseFlag)value;
    }

    /// <summary>
    /// Tries to get the GL context release behavior.
    /// </summary>
    /// <param name="value">The GL context release behavior if successful; otherwise, the default value.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context release behavior was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetContextReleaseBehavior(out GLContextReleaseFlag value, out string? error)
    {
        try
        {
            value = GetContextReleaseBehavior();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets the GL context reset notification behavior.
    /// </summary>
    /// <returns>The GL context reset notification behavior.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL context reset notification behavior could not be retrieved.</exception>
    public GLContextResetNotification GetContextResetNotification()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextResetNotification, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL context reset notification attribute: {Sdl.GetError()}."
            )
            : (GLContextResetNotification)value;
    }

    /// <summary>
    /// Tries to get the GL context reset notification behavior.
    /// </summary>
    /// <param name="value">The GL context reset notification behavior if successful; otherwise, the default value.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context reset notification behavior was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryGetContextResetNotification(
        out GLContextResetNotification value,
        out string? error
    )
    {
        try
        {
            value = GetContextResetNotification();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context was created with the debug flag.
    /// </summary>
    /// <returns><see langword="true" /> if the context is a debug context; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL context flags could not be retrieved.</exception>
    public bool IsDebugContext()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.ContextFlags, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL context flags attribute: {Sdl.GetError()}."
            )
            : (value & (int)GLContextFlag.Debug) != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context was created with the debug flag.
    /// </summary>
    /// <param name="value"><see langword="true" /> if the context is a debug context; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL context flags were retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryIsDebugContext(out bool value, out string? error)
    {
        try
        {
            value = IsDebugContext();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context uses floating-point buffers.
    /// </summary>
    /// <returns><see langword="true" /> if floating-point buffers are enabled; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL float buffers attribute could not be retrieved.</exception>
    public bool HasFloatBuffers()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.FloatBuffers, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL float buffers attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context uses floating-point buffers.
    /// </summary>
    /// <param name="value"><see langword="true" /> if floating-point buffers are enabled; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL float buffers attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryHasFloatBuffers(out bool value, out string? error)
    {
        try
        {
            value = HasFloatBuffers();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Determines whether the GL context uses the EGL platform.
    /// </summary>
    /// <returns><see langword="true" /> if the EGL platform is used; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the GL context has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the GL EGL platform attribute could not be retrieved.</exception>
    public bool UsesEglPlatform()
    {
        ThrowIfDisposed();
        return !Sdl.GLGetAttribute(Sdl.GLAttr.EglPlatform, out var value)
            ? throw new InvalidOperationException(
                $"Failed to get GL EGL platform attribute: {Sdl.GetError()}."
            )
            : value != 0;
    }

    /// <summary>
    /// Tries to determine whether the GL context uses the EGL platform.
    /// </summary>
    /// <param name="value"><see langword="true" /> if the EGL platform is used; otherwise, <see langword="false" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GL EGL platform attribute was retrieved successfully; otherwise, <see langword="false" />.</returns>
    public bool TryUsesEglPlatform(out bool value, out string? error)
    {
        try
        {
            value = UsesEglPlatform();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            value = false;
            error = ex.Message;
            return false;
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    private class GLContextCallbacks
    {
        public EglPlatformAttributeCallback? PlatformAttrib { get; set; }
        public EglSurfaceAttributeCallback? SurfaceAttrib { get; set; }
        public EglContextAttributeCallback? ContextAttrib { get; set; }

        public nint* PlatformAttribResult { get; set; }
        public int* SurfaceAttribResult { get; set; }
        public int* ContextAttribResult { get; set; }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nint* PlatformAttribCallbackHandler(void* userdata)
    {
        if (userdata is null)
        {
            return null;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not GLContextCallbacks callbacks)
        {
            return null;
        }

        var attribs = callbacks.PlatformAttrib?.Invoke();
        if (attribs is null)
        {
            return null;
        }

        if (callbacks.PlatformAttribResult is not null)
        {
            Sdl.Free(callbacks.PlatformAttribResult);
        }

        var result = Sdl.Malloc((nuint)(attribs.Length * sizeof(nint)));
        if (result is null)
        {
            return null;
        }

        Marshal.Copy(attribs, 0, (nint)result, attribs.Length);
        callbacks.PlatformAttribResult = (nint*)result;
        return (nint*)result;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int* SurfaceAttribCallbackHandler(
        void* userdata,
        nint eglDisplay,
        nint eglConfig
    )
    {
        if (userdata is null)
        {
            return null;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not GLContextCallbacks callbacks)
        {
            return null;
        }

        var attribs = callbacks.SurfaceAttrib?.Invoke(eglDisplay, eglConfig);
        if (attribs is null)
        {
            return null;
        }

        if (callbacks.SurfaceAttribResult is not null)
        {
            Sdl.Free(callbacks.SurfaceAttribResult);
        }

        var result = Sdl.Malloc((nuint)(attribs.Length * sizeof(int)));
        if (result is null)
        {
            return null;
        }

        Marshal.Copy(attribs, 0, (nint)result, attribs.Length);
        callbacks.SurfaceAttribResult = (int*)result;
        return (int*)result;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int* ContextAttribCallbackHandler(
        void* userdata,
        nint eglDisplay,
        nint eglConfig
    )
    {
        if (userdata is null)
        {
            return null;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not GLContextCallbacks callbacks)
        {
            return null;
        }

        var attribs = callbacks.ContextAttrib?.Invoke(eglDisplay, eglConfig);
        if (attribs is null)
        {
            return null;
        }

        if (callbacks.ContextAttribResult is not null)
        {
            Sdl.Free(callbacks.ContextAttribResult);
        }

        var result = Sdl.Malloc((nuint)(attribs.Length * sizeof(int)));
        if (result is null)
        {
            return null;
        }

        Marshal.Copy(attribs, 0, (nint)result, attribs.Length);
        callbacks.ContextAttribResult = (int*)result;
        return (int*)result;
    }
}
