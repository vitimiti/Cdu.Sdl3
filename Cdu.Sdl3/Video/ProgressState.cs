namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the progress state of a task.
/// </summary>
public enum ProgressState
{
    /// <summary>
    /// Invalid progress state.
    /// </summary>
    Invalid = -1,

    /// <summary>
    /// No progress.
    /// </summary>
    None,

    /// <summary>
    /// Indeterminate progress state.
    /// </summary>
    Indeterminate,

    /// <summary>
    /// Normal progress state.
    /// </summary>
    Normal,

    /// <summary>
    /// Paused progress state.
    /// </summary>
    Paused,

    /// <summary>
    /// Error progress state.
    /// </summary>
    Error,
}
