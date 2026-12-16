namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Specifies the blend operations used in rendering operations.
/// </summary>
public enum BlendOperation
{
    /// <summary>
    /// Adds the source and destination colors.
    /// </summary>
    Add = 1,

    /// <summary>
    /// Subtracts the destination color from the source color.
    /// </summary>
    Subtract,

    /// <summary>
    /// Subtracts the source color from the destination color.
    /// </summary>
    ReverseSubtract,

    /// <summary>
    /// Takes the minimum of the source and destination colors.
    /// </summary>
    Minimum,

    /// <summary>
    /// Takes the maximum of the source and destination colors.
    /// </summary>
    Maximum,
}
