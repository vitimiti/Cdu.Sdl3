using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU compute pipeline properties.
/// </summary>
public sealed class GpuComputePipelinePropertyGroup : PropertyGroup
{
    private GpuComputePipelinePropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU compute pipeline property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuComputePipelinePropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU compute pipeline property group cannot be created.</exception>
    public static GpuComputePipelinePropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU compute pipeline property group: {Sdl.GetError()}."
            )
            : new GpuComputePipelinePropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU compute pipeline property group.
    /// </summary>
    /// <param name="group">The resulting GPU compute pipeline property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU compute pipeline property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuComputePipelinePropertyGroup? group, out string? error)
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
    /// Gets or sets the name of the GPU compute pipeline property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuComputePipelineCreateNameString);
        set => SetProperty(Sdl.PropGpuComputePipelineCreateNameString, value);
    }
}
