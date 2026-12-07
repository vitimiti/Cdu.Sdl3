namespace Cdu.Sdl3.IO;

/// <summary>
/// Represents the type of a file system path.
/// </summary>
public enum PathType
{
    /// <summary>
    /// The path does not exist or its type is unknown.
    /// </summary>
    None,

    /// <summary>
    /// The path is a regular file.
    /// </summary>
    File,

    /// <summary>
    /// The path is a directory.
    /// </summary>
    Directory,

    /// <summary>
    /// The path is of another type (e.g., symbolic link, socket).
    /// </summary>
    Other,
}
