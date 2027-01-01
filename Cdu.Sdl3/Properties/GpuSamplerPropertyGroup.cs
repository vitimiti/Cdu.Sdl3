using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU sampler properties.
/// </summary>
public sealed class GpuSamplerPropertyGroup : PropertyGroup
{
    private GpuSamplerPropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU sampler property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuSamplerPropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU sampler property group cannot be created.</exception>
    public static GpuSamplerPropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU sampler property group: {Sdl.GetError()}."
            )
            : new GpuSamplerPropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU sampler property group.
    /// </summary>
    /// <param name="group">The resulting GPU sampler property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU sampler property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuSamplerPropertyGroup? group, out string? error)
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
    /// Gets or sets the name of the GPU sampler property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuSamplerCreateNameString);
        set => SetProperty(Sdl.PropGpuSamplerCreateNameString, value);
    }
}
