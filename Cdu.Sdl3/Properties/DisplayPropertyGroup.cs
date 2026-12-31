using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of properties related to a display.
/// </summary>
public sealed class DisplayPropertyGroup : PropertyGroup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisplayPropertyGroup"/> class with the specified properties ID.
    /// </summary>
    /// <param name="id">The properties ID associated with the display.</param>
    internal DisplayPropertyGroup(Sdl.PropertiesID id)
        : base(id, ownsProperties: false) { }

    /// <summary>
    /// Gets a value indicating whether HDR is enabled for the display.
    /// </summary>
    public bool HdrEnabled => GetBooleanProperty(Sdl.PropDisplayHdrEnabledBoolean);

    /// <summary>
    /// Gets or sets the KMS DRM panel orientation for the display.
    /// </summary>
    public long KmsDrmPanelOrientation
    {
        get => GetNumberProperty(Sdl.PropDisplayKmsDrmPanelOrientationNumber);
        set => SetProperty(Sdl.PropDisplayKmsDrmPanelOrientationNumber, value);
    }

    /// <summary>
    /// Gets the Wayland WL output pointer for the display.
    /// </summary>
    public nint WaylandWLOutput => GetPointerProperty(Sdl.PropDisplayWaylandWLOutputPointer);

    /// <summary>
    /// Gets the Windows HMONITOR pointer for the display.
    /// </summary>
    public nint WindowsHMonitor => GetPointerProperty(Sdl.PropDisplayWindowsHMonitorPointer);
}
