using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents the global property group.
/// </summary>
/// <remarks>
/// This class implements <see cref="PropertyGroup"/> and shares its functionality.
/// </remarks>
public sealed class GlobalPropertyGroup : PropertyGroup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GlobalPropertyGroup"/> class.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the global property group could not be obtained.</exception>
    public GlobalPropertyGroup()
        : base(Sdl.GetGlobalProperties(), ownsProperties: false)
    {
        if (ID == 0)
        {
            throw new InvalidOperationException(
                $"Failed to get global property group: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GlobalPropertyGroup"/> class with the specified ID.
    /// </summary>
    /// <param name="id">The ID of the global property group.</param>
    internal GlobalPropertyGroup(Sdl.PropertiesID id)
        : base(id, ownsProperties: false) { }

    public nint VideoWaylandWLDisplayPointer =>
        GetPointerProperty(Sdl.PropGlobalVideoWaylandWLDisplayPointer);

    /// <summary>
    /// Attempts to get the global property group.
    /// </summary>
    /// <param name="group">The global property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if the global property group could not be obtained; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the global property group was obtained successfully; otherwise, <see langword="false" />.</returns>
    public static bool TryGetGlobalPropertyGroup(out GlobalPropertyGroup? group, out string? error)
    {
        var id = Sdl.GetGlobalProperties();
        if (id == 0)
        {
            error = Sdl.GetError();
            group = null;
            return false;
        }

        error = null;
        group = new GlobalPropertyGroup(id);
        return true;
    }
}
