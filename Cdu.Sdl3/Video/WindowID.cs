namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents a window identifier.
/// </summary>
public readonly record struct WindowID(uint Value)
{
    /// <summary>
    /// Implicitly converts a <see cref="uint"/> value to a <see cref="WindowID"/>.
    /// </summary>
    /// <param name="value">The <see cref="uint"/> value to convert.</param>
    /// <returns>The corresponding <see cref="WindowID"/>.</returns>
    public static implicit operator WindowID(uint value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="WindowID"/> to a <see cref="uint"/> value.
    /// </summary>
    /// <param name="windowID">The <see cref="WindowID"/> to convert.</param>
    /// <returns>The <see cref="uint"/> value representing the window identifier.</returns>
    public static implicit operator uint(WindowID windowID) => windowID.Value;
}
