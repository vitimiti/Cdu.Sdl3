namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the flash operation for a display.
/// </summary>
public enum FlashOperation
{
    /// <summary>
    /// Cancels the flash operation.
    /// </summary>
    Cancel,

    /// <summary>
    /// Flashes the display briefly.
    /// </summary>
    Briefly,

    /// <summary>
    /// Flashes the display until it is focused.
    /// </summary>
    UntilFocused,
}
