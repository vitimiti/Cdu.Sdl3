using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Builders;

/// <summary>
/// Builder class for configuring OpenGL context attributes.
/// </summary>
public sealed unsafe class GLContextBuilder
{
    private readonly List<Exception> _exceptions = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="GLContextBuilder"/> class.
    /// </summary>
    /// <remarks>
    /// This constructor resets all OpenGL context attributes to their default values.
    /// </remarks>
    public GLContextBuilder() => Sdl.GLResetAttributes();

    /// <summary>
    /// Sets the red color buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the red color buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithRedSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.RedSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute RedSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the green color buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the green color buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithGreenSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.GreenSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute GreenSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the blue color buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the blue color buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithBlueSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.BlueSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute BlueSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the alpha color buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the alpha color buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAlphaSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AlphaSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute AlphaSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithBufferSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.BufferSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute BufferSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether double buffering is enabled for the OpenGL context.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable double buffering, false to disable.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithDoubleBuffer(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.DoubleBuffer, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute DoubleBuffer to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the depth buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the depth buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithDepthSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.DepthSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute DepthSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the stencil buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the stencil buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithStencilSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.StencilSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute StencilSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the red accumulation buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the red accumulation buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAccumRedSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AccumRedSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException($"Failed to set GL attribute AccumRedSize to {size}.")
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the green accumulation buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the green accumulation buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAccumGreenSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AccumGreenSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute AccumGreenSize to {size}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the blue accumulation buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the blue accumulation buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAccumBlueSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AccumBlueSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute AccumBlueSize to {size}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the alpha accumulation buffer size for the OpenGL context.
    /// </summary>
    /// <param name="size">The size of the alpha accumulation buffer.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAccumAlphaSize(int size)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AccumAlphaSize, size))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute AccumAlphaSize to {size}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether stereo rendering is enabled for the OpenGL context.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable stereo rendering, false to disable.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithStereo(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.Stereo, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute Stereo to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the number of multisample buffers for the OpenGL context.
    /// </summary>
    /// <param name="count">The number of multisample buffers.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithMultisampleBuffers(int count)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.MultisampleBuffers, count))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute MultisampleBuffers to {count}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the number of multisample samples for the OpenGL context.
    /// </summary>
    /// <param name="count">The number of multisample samples.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithMultisampleSamples(int count)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.MultisampleSamples, count))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute MultisampleSamples to {count}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether an accelerated visual is requested for the OpenGL context.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to request an accelerated visual, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithAcceleratedVisual(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.AcceleratedVisual, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute AcceleratedVisual to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the OpenGL context version.
    /// </summary>
    /// <param name="version">The OpenGL context version.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextVersion(Version version)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextMajorVersion, version.Major))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextMajorVersion to {version.Major}."
                )
            );
        }

        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextMinorVersion, version.Minor))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextMinorVersion to {version.Minor}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the OpenGL context flags.
    /// </summary>
    /// <param name="flags">The OpenGL context flags.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextFlags(GLContextFlag flags)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextFlags, (int)flags))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextFlags to {flags}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the OpenGL context profile mask.
    /// </summary>
    /// <param name="profile">The OpenGL context profile mask.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextProfileMask(GLProfile profile)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextProfileMask, (int)profile))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextProfileMask to {profile}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether the OpenGL context shares resources with the current context.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to share with the current context, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder SharesWithCurrentContext(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ShareWithCurrentContext, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ShareWithCurrentContext to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether the OpenGL context is sRGB capable.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable sRGB capability, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder IsSrgbCapable(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.FrameBufferSrgbCapable, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute FrameBufferSrgbCapable to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the OpenGL context release behavior.
    /// </summary>
    /// <param name="behavior">The OpenGL context release behavior.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextReleaseBehavior(GLContextReleaseFlag behavior)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextReleaseBehavior, (int)behavior))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextReleaseBehavior to {behavior}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets the OpenGL context reset notification behavior.
    /// </summary>
    /// <param name="notification">The OpenGL context reset notification behavior.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextResetNotification(GLContextResetNotification notification)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextResetNotification, (int)notification))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextResetNotification to {notification}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether the OpenGL context should operate in no-error mode.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable no-error mode, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithContextNoError(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.ContextNoError, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute ContextNoError to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether the OpenGL context should use float buffers.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable float buffers, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder WithFloatBuffers(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.FloatBuffers, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute FloatBuffers to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Sets whether the OpenGL context should use the EGL platform.
    /// </summary>
    /// <param name="enabled"><see langword="true" /> to enable the EGL platform, <see langword="false" /> otherwise.</param>
    /// <returns>The current <see cref="GLContextBuilder"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if setting the GL attribute fails.</exception>
    public GLContextBuilder UsesEglPlatform(bool enabled)
    {
        if (!Sdl.GLSetAttribute(Sdl.GLAttr.EglPlatform, enabled ? 1 : 0))
        {
            _exceptions.Add(
                new InvalidOperationException(
                    $"Failed to set GL attribute EglPlatform to {(enabled ? 1 : 0)}."
                )
            );
        }

        return this;
    }

    /// <summary>
    /// Builds the OpenGL context for the specified window.
    /// </summary>
    /// <param name="window">The window for which to create the OpenGL context.</param>
    /// <returns>The created <see cref="GLContext"/> instance.</returns>
    /// <exception cref="AggregateException">Thrown if setting one or more GL attributes fails.</exception>
    /// <exception cref="InvalidOperationException">Thrown if creating the GL context fails.</exception>
    public GLContext Build(Window window)
    {
        if (_exceptions.Count > 0)
        {
            throw new AggregateException("Failed to set one or more GL attributes.", _exceptions);
        }

        ArgumentNullException.ThrowIfNull(window);
        var context = Sdl.GLCreateContext(window.Handle);
        return context == 0
            ? throw new InvalidOperationException("Failed to create GL context.")
            : new GLContext(context);
    }

    /// <summary>
    /// Attempts to build the OpenGL context for the specified window.
    /// </summary>
    /// <param name="window">The window for which to create the OpenGL context.</param>
    /// <param name="context">The created <see cref="GLContext"/> instance if successful, <see langword="null" /> otherwise.</param>
    /// <param name="error">The error message if the build fails, <see langword="null" /> otherwise.</param>
    /// <returns><see langword="true" /> if the context was successfully created, <see langword="false" /> otherwise.</returns>
    public bool TryBuild(Window window, out GLContext? context, out string? error)
    {
        try
        {
            context = Build(window);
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
}
