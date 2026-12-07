namespace Cdu.Sdl3.IO;

/// <summary>
/// Provides information about a file system path, including its type, size, and timestamps.
/// </summary>
/// <param name="Type">The type of the file system path (e.g., file, directory).</param>
/// <param name="Size">The size of the file in bytes. For directories, this may be zero or undefined.</param>
/// <param name="CreateTime">The timestamp when the file or directory was created.</param>
/// <param name="ModifyTime">The timestamp when the file or directory was last modified.</param>
/// <param name="AccessTime">The timestamp when the file or directory was last accessed.</param>
public readonly record struct PathInfo(
    PathType Type,
    ulong Size,
    DateTimeOffset CreateTime,
    DateTimeOffset ModifyTime,
    DateTimeOffset AccessTime
);
