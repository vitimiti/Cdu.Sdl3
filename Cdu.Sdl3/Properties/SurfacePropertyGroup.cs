using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of surface-related properties.
/// </summary>
public sealed class SurfacePropertyGroup : PropertyGroup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SurfacePropertyGroup"/> class.
    /// </summary>
    /// <param name="id">The ID of the surface properties.</param>
    internal SurfacePropertyGroup(Sdl.PropertiesID id)
        : base(id, ownsProperties: false) { }

    /// <summary>
    /// Gets or sets the SDR white point of the surface.
    /// </summary>
    public float SdrWhitePoint
    {
        get => GetFloatProperty(Sdl.PropSurfaceSdrWhitePointFloat);
        set => SetProperty(Sdl.PropSurfaceSdrWhitePointFloat, value);
    }

    /// <summary>
    /// Gets or sets the HDR headroom of the surface.
    /// </summary>
    public float HdrHeadroom
    {
        get => GetFloatProperty(Sdl.PropSurfaceHdrHeadroomFloat);
        set => SetProperty(Sdl.PropSurfaceHdrHeadroomFloat, value);
    }

    /// <summary>
    /// Gets or sets the tonemap operator of the surface.
    /// </summary>
    public string? TonemapOperator
    {
        get => GetStringProperty(Sdl.PropSurfaceTonemapOperatorString);
        set => SetProperty(Sdl.PropSurfaceTonemapOperatorString, value);
    }

    /// <summary>
    /// Gets or sets the hotspot of the surface.
    /// </summary>
    public Point Hotspot
    {
        get =>
            new(
                (int)GetNumberProperty(Sdl.PropSurfaceHotspotXNumber),
                (int)GetNumberProperty(Sdl.PropSurfaceHotspotYNumber)
            );
        set
        {
            SetProperty(Sdl.PropSurfaceHotspotXNumber, value.X);
            SetProperty(Sdl.PropSurfaceHotspotYNumber, value.Y);
        }
    }

    /// <summary>
    /// Gets or sets the rotation of the surface.
    /// </summary>
    public float Rotation
    {
        get => GetFloatProperty(Sdl.PropSurfaceRotationFloat);
        set => SetProperty(Sdl.PropSurfaceRotationFloat, value);
    }
}
