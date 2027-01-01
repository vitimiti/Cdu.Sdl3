using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU texture properties.
/// </summary>
public sealed class GpuTexturePropertyGroup : PropertyGroup
{
    private GpuTexturePropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU texture property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuTexturePropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU texture property group cannot be created.</exception>
    public static GpuTexturePropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU shader property group: {Sdl.GetError()}."
            )
            : new GpuTexturePropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU texture property group.
    /// </summary>
    /// <param name="group">The resulting GPU texture property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU texture property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuTexturePropertyGroup? group, out string? error)
    {
        try
        {
            group = Create();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            group = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Gets or sets the name of the GPU texture property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuTextureCreateNameString);
        set => SetProperty(Sdl.PropGpuTextureCreateNameString, value);
    }

    /// <summary>
    /// Gets or sets the D3D12 clear color for the GPU texture property group.
    /// </summary>
    public Color D3D12ClearColor
    {
        get
        {
            var r = GetFloatProperty(Sdl.PropGpuTextureCreateD3D12ClearRFloat);
            var g = GetFloatProperty(Sdl.PropGpuTextureCreateD3D12ClearGFloat);
            var b = GetFloatProperty(Sdl.PropGpuTextureCreateD3D12ClearBFloat);
            var a = GetFloatProperty(Sdl.PropGpuTextureCreateD3D12ClearAFloat);
            return Color.FromArgb((int)(a * 255), (int)(r * 255), (int)(g * 255), (int)(b * 255));
        }
        set
        {
            SetProperty(Sdl.PropGpuTextureCreateD3D12ClearRFloat, value.R / 255F);
            SetProperty(Sdl.PropGpuTextureCreateD3D12ClearGFloat, value.G / 255F);
            SetProperty(Sdl.PropGpuTextureCreateD3D12ClearBFloat, value.B / 255F);
            SetProperty(Sdl.PropGpuTextureCreateD3D12ClearAFloat, value.A / 255F);
        }
    }

    /// <summary>
    /// Gets or sets the D3D12 clear depth for the GPU texture property group.
    /// </summary>
    public float D3D12ClearDepth
    {
        get => GetFloatProperty(Sdl.PropGpuTextureCreateD3D12ClearDepthFloat);
        set => SetProperty(Sdl.PropGpuTextureCreateD3D12ClearDepthFloat, value);
    }

    /// <summary>
    /// Gets or sets the D3D12 clear stencil for the GPU texture property group.
    /// </summary>
    public long D3D12ClearStencil
    {
        get => GetNumberProperty(Sdl.PropGpuTextureCreateD3D12ClearStencilNumber);
        set => SetProperty(Sdl.PropGpuTextureCreateD3D12ClearStencilNumber, value);
    }
}
