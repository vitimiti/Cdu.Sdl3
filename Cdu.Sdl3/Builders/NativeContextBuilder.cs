using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cdu.Sdl3.Internals;
using Microsoft.Extensions.Logging;

namespace Cdu.Sdl3.Builders;

/// <summary>
/// Builder class for creating and initializing a <see cref="NativeContext"/> with specified SDL subsystems and application metadata.
/// </summary>
public sealed class NativeContextBuilder
{
    private readonly Dictionary<byte[], string?> _appMetadata = [];

    private Sdl.InitFlags _initFlags;
    private ILogger? _logger;
    private GCHandle _loggerHandle = default;

    /// <summary>
    /// Adds the audio subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithAudioSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Audio;
        return this;
    }

    /// <summary>
    /// Adds the video subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithVideoSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Video;
        return this;
    }

    /// <summary>
    /// Adds the joystick subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithJoystickSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Joystick;
        return this;
    }

    /// <summary>
    /// Adds the gamepad subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithGamepadSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Gamepad;
        return this;
    }

    /// <summary>
    /// Adds the haptic subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithHapticSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Haptic;
        return this;
    }

    /// <summary>
    /// Adds the events subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithEventsSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Events;
        return this;
    }

    /// <summary>
    /// Adds the sensor subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithSensorSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Sensor;
        return this;
    }

    /// <summary>
    /// Adds the camera subsystem to the SDL initialization flags.
    /// </summary>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithCameraSubsystem()
    {
        _initFlags |= Sdl.InitFlags.Camera;
        return this;
    }

    /// <summary>
    /// Sets the name metadata for the application.
    /// </summary>
    /// <param name="name">The name of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithNameMetadata(string? name)
    {
        _appMetadata[Sdl.PropAppMetadataNameString.ToArray()] = name;
        return this;
    }

    /// <summary>
    /// Sets the version metadata for the application.
    /// </summary>
    /// <param name="version">The version of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithVersionMetadata(string? version)
    {
        _appMetadata[Sdl.PropAppMetadataVersionString.ToArray()] = version;
        return this;
    }

    /// <summary>
    /// Sets the identifier metadata for the application.
    /// </summary>
    /// <param name="identifier">The identifier of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithIdentifierMetadata(string? identifier)
    {
        _appMetadata[Sdl.PropAppMetadataIdentifierString.ToArray()] = identifier;
        return this;
    }

    /// <summary>
    /// Sets the creator metadata for the application.
    /// </summary>
    /// <param name="creator">The creator of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithCreatorMetadata(string? creator)
    {
        _appMetadata[Sdl.PropAppMetadataCreatorString.ToArray()] = creator;
        return this;
    }

    /// <summary>
    /// Sets the copyright metadata for the application.
    /// </summary>
    /// <param name="copyright">The copyright of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithCopyrightMetadata(string? copyright)
    {
        _appMetadata[Sdl.PropAppMetadataCopyrightString.ToArray()] = copyright;
        return this;
    }

    /// <summary>
    /// Sets the URL metadata for the application.
    /// </summary>
    /// <param name="url">The URL of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithUrlMetadata(Uri? url)
    {
        _appMetadata[Sdl.PropAppMetadataUrlString.ToArray()] = url?.ToString();
        return this;
    }

    /// <summary>
    /// Sets the type metadata for the application.
    /// </summary>
    /// <param name="type">The type of the application.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithTypeMetadata(string? type)
    {
        _appMetadata[Sdl.PropAppMetadataTypeString.ToArray()] = type;
        return this;
    }

    /// <summary>
    /// Sets the logger for the native context.
    /// </summary>
    /// <param name="logger">The logger instance, or <see langword="null"/> if no logger is provided.</param>
    /// <returns>The current instance of <see cref="NativeContextBuilder"/> for method chaining.</returns>
    public NativeContextBuilder WithLogger<T>(ILogger<T>? logger)
    {
        _logger = logger;
        _loggerHandle = GCHandle.Alloc(_logger);
        return this;
    }

    /// <summary>
    /// Builds the native context for the application, initializing SDL with the specified subsystems and setting the application metadata.
    /// </summary>
    /// <returns>The built <see cref="NativeContext"/> instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if SDL fails to initialize with the specified subsystems or metadata.</exception>
    public NativeContext Build()
    {
        Sdl.SetMainReady();
        InitLoggingPriorities();
        InitAppMetadata();
        return !Sdl.InitSubSystem(_initFlags)
            ? throw new InvalidOperationException(
                $"Failed to initialize SDL with subsystems {_initFlags}: {Sdl.GetError()}."
            )
            : new NativeContext(_loggerHandle);
    }

    /// <summary>
    /// Attempts to build the native context for the application, capturing any errors that occur during the process.
    /// </summary>
    /// <param name="context">The built <see cref="NativeContext"/> instance if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the build fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true"/> if the build succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBuild(out NativeContext? context, out string? error)
    {
        try
        {
            context = Build();
            error = null;
            return true;
        }
        catch (InvalidOperationException ex)
        {
            context = null;
            error = ex.Message;
            return false;
        }
    }

    private unsafe void InitLoggingPriorities()
    {
        if (_logger is null)
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Invalid);
            return;
        }

        if (_logger.IsEnabled(LogLevel.Trace))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Trace);
        }
        else if (_logger.IsEnabled(LogLevel.Debug))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Debug);
        }
        else if (_logger.IsEnabled(LogLevel.Information))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Info);
        }
        else if (_logger.IsEnabled(LogLevel.Warning))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Warn);
        }
        else if (_logger.IsEnabled(LogLevel.Error))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Error);
        }
        else if (_logger.IsEnabled(LogLevel.Critical))
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Critical);
        }
        else
        {
            Sdl.SetLogPriorities(Sdl.LogPriority.Invalid);
        }

        if (_loggerHandle.IsAllocated)
        {
            Sdl.SetLogOutputFunction(
                &LoggerCallbackHandler,
                (void*)GCHandle.ToIntPtr(_loggerHandle)
            );
        }
    }

    private unsafe void InitAppMetadata()
    {
        foreach (var kvp in _appMetadata)
        {
            var valuePtr = (byte*)Marshal.StringToCoTaskMemUTF8(kvp.Value);
            try
            {
                fixed (byte* keyPtr = kvp.Key)
                {
                    if (!Sdl.SetAppMetadataProperty(keyPtr, valuePtr))
                    {
                        throw new InvalidOperationException(
                            $"Failed to set app metadata for key {Encoding.UTF8.GetString(kvp.Key)}: {Sdl.GetError()}."
                        );
                    }
                }
            }
            finally
            {
                Marshal.FreeCoTaskMem((IntPtr)valuePtr);
            }
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void LoggerCallbackHandler(
        void* userdata,
        Sdl.LogCategory category,
        Sdl.LogPriority priority,
        byte* message
    )
    {
        if (userdata is null)
        {
            return;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not ILogger logger)
        {
            return;
        }

        var messageString = Marshal.PtrToStringUTF8((nint)message);
        if (messageString is not null)
        {
            Sdl.Log(
                logger,
                priority switch
                {
                    Sdl.LogPriority.Debug => LogLevel.Debug,
                    Sdl.LogPriority.Info => LogLevel.Information,
                    Sdl.LogPriority.Warn => LogLevel.Warning,
                    Sdl.LogPriority.Error => LogLevel.Error,
                    Sdl.LogPriority.Critical => LogLevel.Critical,
                    _ => LogLevel.None,
                },
                category,
                messageString
            );
        }
    }
}
