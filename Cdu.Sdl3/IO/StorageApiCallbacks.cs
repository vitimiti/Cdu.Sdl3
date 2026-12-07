namespace Cdu.Sdl3.IO;

/// <summary>
/// Represents the set of API callbacks used for interacting with a storage interface.
/// </summary>
/// <param name="Close">The callback invoked to close the storage interface.</param>
/// <param name="Ready">The callback invoked to check if the storage interface is ready.</param>
/// <param name="Enumerate">The callback invoked to enumerate the contents of a directory, or <see langword="null"/> if not applicable.</param>
/// <param name="Info">The callback invoked to retrieve information about a path, or <see langword="null"/> if not applicable.</param>
/// <param name="ReadFile">The callback invoked to read the contents of a file, or <see langword="null"/> if not applicable.</param>
/// <param name="WriteFile">The callback invoked to write data to a file, or <see langword="null"/> if not applicable.</param>
/// <param name="CreateDirectory">The callback invoked to create a new directory, or <see langword="null"/> if not applicable.</param>
/// <param name="RemovePath">The callback invoked to remove a file or directory, or <see langword="null"/> if not applicable.</param>
/// <param name="RenamePath">The callback invoked to rename a file or directory, or <see langword="null"/> if not applicable.</param>
/// <param name="CopyFile">The callback invoked to copy a file, or <see langword="null"/> if not applicable.</param>
/// <param name="SpaceRemaining">The callback invoked to check the remaining space in the storage interface, or <see langword="null"/> if not applicable.</param>
public record StorageApiCallbacks(
    Action Close,
    Func<bool> Ready,
    Action<string, FileSystem.EnumerateDirectoryCallback>? Enumerate = null,
    Func<string, PathInfo>? Info = null,
    Action<string, Span<byte>>? ReadFile = null,
    Action<string, ReadOnlySpan<byte>>? WriteFile = null,
    Action<string>? CreateDirectory = null,
    Action<string>? RemovePath = null,
    Action<string, string>? RenamePath = null,
    Action<string, string>? CopyFile = null,
    Func<ulong>? SpaceRemaining = null
);
