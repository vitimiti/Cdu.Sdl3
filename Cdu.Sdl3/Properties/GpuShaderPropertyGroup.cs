using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU shader properties.
/// </summary>
public sealed class GpuShaderPropertyGroup : PropertyGroup
{
    private GpuShaderPropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU shader property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuShaderPropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU shader property group cannot be created.</exception>
    public static GpuShaderPropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU shader property group: {Sdl.GetError()}."
            )
            : new GpuShaderPropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU shader property group.
    /// </summary>
    /// <param name="group">The resulting GPU shader property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU shader property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuShaderPropertyGroup? group, out string? error)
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
    /// Gets or sets the name of the GPU shader property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuShaderCreateNameString);
        set => SetProperty(Sdl.PropGpuShaderCreateNameString, value);
    }
}
