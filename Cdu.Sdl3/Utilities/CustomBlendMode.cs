using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Provides methods for creating custom blend modes in SDL.
/// </summary>
public static class CustomBlendMode
{
    /// <summary>
    /// Composes a custom blend mode using the specified color and alpha components.
    /// </summary>
    /// <param name="color">The color component of the blend mode.</param>
    /// <param name="alpha">The alpha component of the blend mode.</param>
    /// <returns>A BlendModes instance representing the composed custom blend mode.</returns>
    public static BlendModes Compose(
        CustomBlendModeComponent color,
        CustomBlendModeComponent alpha
    ) =>
        Sdl.ComposeCustomBlendMode(
            color.Source,
            color.Destination,
            color.Operation,
            alpha.Source,
            alpha.Destination,
            alpha.Operation
        );
}
