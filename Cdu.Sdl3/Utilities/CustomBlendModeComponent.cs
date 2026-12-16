namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents a component of a custom blend mode in SDL.
/// </summary>
/// <param name="Source">The source blend factor.</param>
/// <param name="Destination">The destination blend factor.</param>
/// <param name="Operation">The blend operation.</param>
public record CustomBlendModeComponent(
    BlendFactor Source,
    BlendFactor Destination,
    BlendOperation Operation
);
