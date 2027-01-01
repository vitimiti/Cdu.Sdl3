using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU buffer properties.
/// </summary>
public sealed class GpuBufferPropertyGroup : PropertyGroup
{
    private GpuBufferPropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU buffer property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuBufferPropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU buffer property group cannot be created.</exception>
    public static GpuBufferPropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU buffer property group: {Sdl.GetError()}."
            )
            : new GpuBufferPropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU buffer property group.
    /// </summary>
    /// <param name="group">The resulting GPU buffer property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU buffer property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuBufferPropertyGroup? group, out string? error)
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
    /// Gets or sets the name of the GPU buffer property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuBufferCreateNameString);
        set => SetProperty(Sdl.PropGpuBufferCreateNameString, value);
    }
}
