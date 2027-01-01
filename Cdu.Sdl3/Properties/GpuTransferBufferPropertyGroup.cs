using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of GPU transfer buffer properties.
/// </summary>
public sealed class GpuTransferBufferPropertyGroup : PropertyGroup
{
    private GpuTransferBufferPropertyGroup(Sdl.PropertiesID id)
        : base(id) { }

    /// <summary>
    /// Creates a new GPU transfer buffer property group.
    /// </summary>
    /// <returns>A new instance of <see cref="GpuTransferBufferPropertyGroup"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the GPU transfer buffer property group cannot be created.</exception>
    public static GpuTransferBufferPropertyGroup Create()
    {
        var id = Sdl.CreateProperties();
        return id == 0
            ? throw new InvalidOperationException(
                $"Failed to create GPU transfer buffer property group: {Sdl.GetError()}."
            )
            : new GpuTransferBufferPropertyGroup(id);
    }

    /// <summary>
    /// Tries to create a new GPU transfer buffer property group.
    /// </summary>
    /// <param name="group">The resulting GPU transfer buffer property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the GPU transfer buffer property group was successfully created; otherwise, <see langword="false" />.</returns>
    public static bool TryCreate(out GpuTransferBufferPropertyGroup? group, out string? error)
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
    /// Gets or sets the name of the GPU transfer buffer property group.
    /// </summary>
    public string? Name
    {
        get => GetStringProperty(Sdl.PropGpuTransferBufferCreateNameString);
        set => SetProperty(Sdl.PropGpuTransferBufferCreateNameString, value);
    }
}
