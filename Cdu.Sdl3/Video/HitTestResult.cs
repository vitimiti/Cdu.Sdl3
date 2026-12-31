namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the result of a hit test on a window.
/// </summary>
public enum HitTestResult
{
    /// <summary>
    /// Normal hit test result.
    /// </summary>
    Normal,

    /// <summary>
    /// Draggable hit test result.
    /// </summary>
    Draggable,

    /// <summary>
    /// Resize top-left hit test result.
    /// </summary>
    ResizeTopLeft,

    /// <summary>
    /// Resize top-right hit test result.
    /// </summary>
    ResizeTopRight,

    /// <summary>
    /// Resize right hit test result.
    /// </summary>
    ResizeRight,

    /// <summary>
    /// Resize bottom-right hit test result.
    /// </summary>
    ResizeBottomRight,

    /// <summary>
    /// Resize bottom hit test result.
    /// </summary>
    ResizeBottom,

    /// <summary>
    /// Resize bottom-left hit test result.
    /// </summary>
    ResizeBottomLeft,

    /// <summary>
    /// Resize left hit test result.
    /// </summary>
    ResizeLeft,
}
