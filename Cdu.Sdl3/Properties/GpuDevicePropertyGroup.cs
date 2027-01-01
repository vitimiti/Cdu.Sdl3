using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU device properties.
/// </summary>
public sealed class GpuDevicePropertyGroup : PropertyGroup
{
    internal GpuDevicePropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Gets the name of the GPU device.
    /// </summary>
    public string? Name => GetStringProperty(Sdl.PropGpuDeviceNameString);

    /// <summary>
    /// Gets the name of the GPU device driver.
    /// </summary>
    public string? DriverName => GetStringProperty(Sdl.PropGpuDeviceDriverNameString);

    /// <summary>
    /// Gets the version of the GPU device driver.
    /// </summary>
    public string? DriverVersion => GetStringProperty(Sdl.PropGpuDeviceDriverVersionString);

    /// <summary>
    /// Gets additional information about the GPU device driver.
    /// </summary>
    public string? DriverInfo => GetStringProperty(Sdl.PropGpuDeviceDriverInfoString);
}
