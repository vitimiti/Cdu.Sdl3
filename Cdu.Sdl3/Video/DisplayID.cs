namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the identifier for a display.
/// </summary>
/// <param name="Value">The underlying value of the display identifier.</param>
public readonly record struct DisplayID(uint Value)
{
    /// <summary>
    /// Implicitly converts a <see cref="uint"/> to a <see cref="DisplayID"/>.
    /// </summary>
    /// <param name="value">The underlying value of the display identifier.</param>
    /// <returns>A <see cref="DisplayID"/> representing the specified value.</returns>
    public static implicit operator DisplayID(uint value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="DisplayID"/> to a <see cref="uint"/>.
    /// </summary>
    /// <param name="displayID">The display identifier.</param>
    /// <returns>The underlying value of the display identifier.</returns>
    public static implicit operator uint(DisplayID displayID) => displayID.Value;
}
