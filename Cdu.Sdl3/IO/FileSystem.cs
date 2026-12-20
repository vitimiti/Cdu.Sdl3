using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.IO;

/// <summary>
/// Provides methods for interacting with the file system, such as retrieving paths, creating directories, and enumerating directories.
/// </summary>
public static unsafe class FileSystem
{
    /// <summary>
    /// A callback delegate used for enumerating directories.
    /// </summary>
    /// <param name="directoryName">The name of the directory being enumerated.</param>
    /// <param name="fileName">The name of the file within the directory.</param>
    /// <returns>An <see cref="EnumerationResult"/> indicating how the enumeration should proceed.</returns>
    public delegate EnumerationResult EnumerateDirectoryCallback(
        string? directoryName,
        string? fileName
    );

    /// <summary>
    /// Retrieves the base path of the application.
    /// </summary>
    /// <returns>The base path of the application as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the base path cannot be retrieved.</exception>
    public static string GetBasePath()
    {
        var path = Sdl.GetBasePath();
        return path is null
            ? throw new InvalidOperationException(
                $"Unable to retrieve the base path: {Sdl.GetError()}"
            )
            : Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
    }

    /// <summary>
    /// Attempts to retrieve the base path of the application.
    /// </summary>
    /// <param name="path">The base path of the application if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the base path was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetBasePath(out string? path, out string? error)
    {
        try
        {
            path = GetBasePath();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            path = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Retrieves the preference path for the specified organization and application.
    /// </summary>
    /// <param name="org">The name of the organization. It may be <see langword="null"/> if not applicable.</param>
    /// <param name="app">The name of the application.</param>
    /// <returns>The preference path as a string.</returns>
    /// <exception cref="ArgumentException">Thrown if the application name is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the preference path cannot be retrieved.</exception>
    public static string GetPrefPath(string? org, string app)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(app);
        var orgPtr = (byte*)Marshal.StringToCoTaskMemUTF8(org);
        var appPtr = (byte*)Marshal.StringToCoTaskMemUTF8(app);
        try
        {
            var path = Sdl.GetPrefPath(orgPtr, appPtr);
            if (path is null)
            {
                throw new InvalidOperationException(
                    $"Unable to retrieve the preference path for org '{org}' and app '{app}': {Sdl.GetError()}"
                );
            }

            try
            {
                return Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            }
            finally
            {
                Sdl.Free(path);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)appPtr);
            Marshal.FreeCoTaskMem((nint)orgPtr);
        }
    }

    /// <summary>
    /// Attempts to retrieve the preference path for the specified organization and application.
    /// </summary>
    /// <param name="org">The name of the organization. It may be <see langword="null"/> if not applicable.</param>
    /// <param name="app">The name of the application.</param>
    /// <param name="path">The preference path if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the preference path was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetPrefPath(string? org, string app, out string? path, out string? error)
    {
        try
        {
            path = GetPrefPath(org, app);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            path = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Retrieves the user folder for the specified folder type.
    /// </summary>
    /// <param name="folder">The type of user folder to retrieve.</param>
    /// <returns>The path to the user folder as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the user folder cannot be retrieved.</exception>
    public static string GetUserFolder(Folder folder)
    {
        var path = Sdl.GetUserFolder(folder);
        return path is null
            ? throw new InvalidOperationException(
                $"Unable to retrieve the user folder '{folder}': {Sdl.GetError()}"
            )
            : Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
    }

    /// <summary>
    /// Attempts to retrieve the user folder for the specified folder type.
    /// </summary>
    /// <param name="folder">The type of user folder to retrieve.</param>
    /// <param name="path">The path to the user folder if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the user folder was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetUserFolder(Folder folder, out string? path, out string? error)
    {
        try
        {
            path = GetUserFolder(folder);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            path = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates a directory at the specified path.
    /// </summary>
    /// <param name="path">The path where the directory should be created.</param>
    /// <exception cref="ArgumentException">Thrown if the path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the directory cannot be created.</exception>
    public static void CreateDirectory(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            if (!Sdl.CreateDirectory(pathPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to create directory '{path}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Attempts to create a directory at the specified path.
    /// </summary>
    /// <param name="path">The path where the directory should be created.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the directory was successfully created; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreateDirectory(string path, out string? error)
    {
        try
        {
            CreateDirectory(path);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Enumerates the contents of the specified directory, invoking the provided callback for each entry.
    /// </summary>
    /// <param name="path">The path of the directory to enumerate.</param>
    /// <param name="callback">The callback to invoke for each entry in the directory.</param>
    /// <exception cref="ArgumentException">Thrown if the path is <see langword="null"/> or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the callback is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the directory cannot be enumerated.</exception>
    public static void EnumerateDirectory(string path, EnumerateDirectoryCallback callback)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(callback);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            var handle = GCHandle.Alloc(callback);
            if (
                !Sdl.EnumerateDirectory(
                    pathPtr,
                    &EnumerateDirectoryHandler,
                    (void*)GCHandle.ToIntPtr(handle)
                )
            )
            {
                throw new InvalidOperationException(
                    $"Unable to enumerate directory '{path}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Attempts to enumerate the contents of the specified directory, invoking the provided callback for each entry. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="path">The path of the directory to enumerate.</param>
    /// <param name="callback">The callback to invoke for each entry in the directory.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the directory was successfully enumerated; otherwise, <see langword="false"/>.</returns>
    public static bool TryEnumerateDirectory(
        string path,
        EnumerateDirectoryCallback callback,
        out string? error
    )
    {
        try
        {
            EnumerateDirectory(path, callback);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Removes the specified path, which can be a file or directory.
    /// </summary>
    /// <param name="path">The path of the file or directory to remove.</param>
    /// <exception cref="ArgumentException">Thrown if the path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path cannot be removed.</exception>
    public static void RemovePath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            if (!Sdl.RemovePath(pathPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to remove path '{path}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Attempts to remove the specified path, which can be a file or directory. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="path">The path of the file or directory to remove.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the path was successfully removed; otherwise, <see langword="false"/>.</returns>
    public static bool TryRemovePath(string path, out string? error)
    {
        try
        {
            RemovePath(path);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Renames the specified path from the old path to the new path.
    /// </summary>
    /// <param name="oldPath">The current path of the file or directory.</param>
    /// <param name="newPath">The new path for the file or directory.</param>
    /// <exception cref="ArgumentException">Thrown if either path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path cannot be renamed.</exception>
    public static void RenamePath(string oldPath, string newPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(oldPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(newPath);
        var oldPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(oldPath);
        var newPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(newPath);
        try
        {
            if (!Sdl.RenamePath(oldPathPtr, newPathPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to rename path from '{oldPath}' to '{newPath}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)oldPathPtr);
            Marshal.FreeCoTaskMem((nint)newPathPtr);
        }
    }

    /// <summary>
    /// Attempts to rename the specified path from the old path to the new path. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="oldPath">The current path of the file or directory.</param>
    /// <param name="newPath">The new path for the file or directory.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the path was successfully renamed; otherwise, <see langword="false"/>.</returns>
    public static bool TryRenamePath(string oldPath, string newPath, out string? error)
    {
        try
        {
            RenamePath(oldPath, newPath);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Copies a file from the old path to the new path.
    /// </summary>
    /// <param name="oldPath">The current path of the file.</param>
    /// <param name="newPath">The new path for the file.</param>
    /// <exception cref="ArgumentException">Thrown if either path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be copied.</exception>
    public static void CopyFile(string oldPath, string newPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(oldPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(newPath);
        var oldPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(oldPath);
        var newPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(newPath);
        try
        {
            if (!Sdl.CopyFile(oldPathPtr, newPathPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to copy file from '{oldPath}' to '{newPath}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)oldPathPtr);
            Marshal.FreeCoTaskMem((nint)newPathPtr);
        }
    }

    /// <summary>
    /// Attempts to copy a file from the old path to the new path. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="oldPath">The current path of the file.</param>
    /// <param name="newPath">The new path for the file.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the file was successfully copied; otherwise, <see langword="false"/>.</returns>
    public static bool TryCopyFile(string oldPath, string newPath, out string? error)
    {
        try
        {
            CopyFile(oldPath, newPath);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Retrieves information about the specified path.
    /// </summary>
    /// <param name="path">The path to retrieve information for.</param>
    /// <returns>A <see cref="PathInfo"/> object containing information about the path.</returns>
    /// <exception cref="ArgumentException">Thrown if the path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path information cannot be retrieved.</exception>
    public static PathInfo GetPathInfo(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            if (!Sdl.GetPathInfo(pathPtr, out var info))
            {
                throw new InvalidOperationException(
                    $"Unable to get path info for '{path}': {Sdl.GetError()}"
                );
            }

            return InternalUtilities.CreatePathInfoFromNative(info);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Attempts to retrieve information about the specified path. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="path">The path to retrieve information for.</param>
    /// <param name="info">The <see cref="PathInfo"/> object containing information about the path if successful; otherwise, <c>default</c>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the path information was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetPathInfo(string path, out PathInfo info, out string? error)
    {
        try
        {
            info = GetPathInfo(path);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            info = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Globs the specified directory for files matching the given pattern.
    /// </summary>
    /// <param name="path">The directory path to search.</param>
    /// <param name="pattern">The search pattern (e.g., "*.txt").</param>
    /// <param name="isCaseInsensitive">Indicates whether the search should be case-insensitive.</param>
    /// <returns>An array of matching file paths.</returns>
    public static string[] GlobDirectory(
        string path,
        string? pattern = null,
        bool isCaseInsensitive = true
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        var patternPtr = (byte*)Marshal.StringToCoTaskMemUTF8(pattern);
        try
        {
            var result = Sdl.GlobDirectory(
                pathPtr,
                patternPtr,
                isCaseInsensitive ? Sdl.GlobFlags.CaseInsenitive : Sdl.GlobFlags.None,
                out var count
            );
            if (result is null)
            {
                throw new InvalidOperationException(
                    $"Unable to glob directory '{path}': {Sdl.GetError()}"
                );
            }

            try
            {
                if (count == 0)
                {
                    return [];
                }

                var paths = new string[count];
                for (var i = 0; i < count; i++)
                {
                    paths[i] = Marshal.PtrToStringUTF8((nint)result[i]) ?? string.Empty;
                }

                return paths;
            }
            finally
            {
                Sdl.Free(result);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)patternPtr);
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Attempts to glob the specified directory for files matching the given pattern. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="path">The directory path to search.</param>
    /// <param name="paths">An array of matching file paths if successful; otherwise, <c>null</c>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <param name="pattern">The search pattern (e.g., "*.txt").</param>
    /// <param name="isCaseInsensitive">Indicates whether the search should be case-insensitive.</param>
    /// <returns><see langword="true"/> if the directory was successfully globbed; otherwise, <see langword="false"/>.</returns>
    public static bool TryGlobDirectory(
        string path,
        out string[]? paths,
        out string? error,
        string? pattern = null,
        bool isCaseInsensitive = true
    )
    {
        try
        {
            paths = GlobDirectory(path, pattern, isCaseInsensitive);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            paths = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Retrieves the current working directory.
    /// </summary>
    /// <returns>The current working directory as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the current directory cannot be retrieved.</exception>
    public static string GetCurrentDirectory()
    {
        var result = Sdl.GetCurrentDirectory();
        if (result is null)
        {
            throw new InvalidOperationException(
                $"Unable to get current directory: {Sdl.GetError()}"
            );
        }

        try
        {
            return Marshal.PtrToStringUTF8((nint)result) ?? string.Empty;
        }
        finally
        {
            Sdl.Free(result);
        }
    }

    /// <summary>
    /// Attempts to retrieve the current working directory. Returns a boolean indicating success or failure.
    /// </summary>
    /// <param name="path">The current working directory if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the operation fails; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the current directory was successfully retrieved; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetCurrentDirectory(out string? path, out string? error)
    {
        try
        {
            path = GetCurrentDirectory();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            path = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Handles the enumeration of a directory entry during a directory traversal operation.
    /// </summary>
    /// <param name="userData">A pointer to user-defined data passed to the callback.</param>
    /// <param name="dirName">The name of the directory being enumerated.</param>
    /// <param name="fName">The name of the file or subdirectory within the directory.</param>
    /// <returns>An <see cref="EnumerationResult"/> indicating the outcome of the enumeration.</returns>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static EnumerationResult EnumerateDirectoryHandler(
        void* userData,
        byte* dirName,
        byte* fName
    )
    {
        if (userData is null)
        {
            return EnumerationResult.Failure;
        }

        var handle = GCHandle.FromIntPtr((nint)userData);
        if (handle.Target is not EnumerateDirectoryCallback callback)
        {
            return EnumerationResult.Failure;
        }

        var directoryName = Marshal.PtrToStringUTF8((nint)dirName);
        var fileName = Marshal.PtrToStringUTF8((nint)fName);
        var result = callback(directoryName, fileName);
        if (result is not EnumerationResult.Continue && handle.IsAllocated)
        {
            handle.Free();
        }

        return result;
    }
}
