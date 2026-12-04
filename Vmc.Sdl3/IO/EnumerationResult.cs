namespace Vmc.Sdl3.IO;

/// <summary>
/// Represents the result of a directory enumeration operation.
/// </summary>
public enum EnumerationResult
{
    /// <summary>
    /// Continue the enumeration.
    /// </summary>
    Continue,

    /// <summary>
    /// Enumeration succeeded.
    /// </summary>
    Success,

    /// <summary>
    /// Enumeration failed.
    /// </summary>
    Failure,
}
