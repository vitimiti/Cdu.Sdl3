using System.Drawing;
using System.Text;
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
        get => GetFloatProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceSdrWhitePointFloat));
        set => SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceSdrWhitePointFloat), value);
    }

    /// <summary>
    /// Gets or sets the HDR headroom of the surface.
    /// </summary>
    public float HdrHeadroom
    {
        get => GetFloatProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHdrHeadroomFloat));
        set => SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHdrHeadroomFloat), value);
    }

    /// <summary>
    /// Gets or sets the tonemap operator of the surface.
    /// </summary>
    public string? TonemapOperator
    {
        get => GetStringProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceTonemapOperatorString));
        set => SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceTonemapOperatorString), value);
    }

    /// <summary>
    /// Gets or sets the hotspot of the surface.
    /// </summary>
    public Point Hotspot
    {
        get =>
            new(
                (int)GetNumberProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHotspotXNumber)),
                (int)GetNumberProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHotspotYNumber))
            );
        set
        {
            SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHotspotXNumber), value.X);
            SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceHotspotYNumber), value.Y);
        }
    }

    /// <summary>
    /// Gets or sets the rotation of the surface.
    /// </summary>
    public float Rotation
    {
        get => GetFloatProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceRotationFloat));
        set => SetProperty(Encoding.UTF8.GetString(Sdl.PropSurfaceRotationFloat), value);
    }
}
