using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.IO;

/// <summary>
/// Represents a device storage and allows access and manipulation of its files.
/// </summary>
public sealed unsafe class Storage : IDisposable
{
    private readonly Sdl.Storage* _handle;
    private readonly GCHandle _callbacksHandle;

    private bool _disposed;

    /// <summary>
    /// Gets a value indicating whether the storage device is ready for use.
    /// </summary>
    public bool IsReady
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.StorageReady(_handle);
        }
    }

    /// <summary>
    /// Gets the remaining space on the storage device in bytes.
    /// </summary>
    public ulong SpaceRemainingInBytes
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetStorageSpaceRemaining(_handle);
        }
    }

    private Storage(Sdl.Storage* handle)
    {
        _handle = handle;
    }

    private Storage(Sdl.Storage* handle, GCHandle callbacksHandle)
    {
        _handle = handle;
        _callbacksHandle = callbacksHandle;
    }

    /// <summary>
    /// Opens the title storage for the specified override and properties.
    /// </summary>
    /// <param name="override">The override for the title storage, or <c>null</c> for the default.</param>
    /// <param name="properties">The property group for the storage, or <c>null</c> for default properties.</param>
    /// <returns>A <see cref="Storage"/> instance representing the opened title storage.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the title storage cannot be opened.</exception>
    public static Storage OpenTitle(string? @override, PropertyGroup? properties = null)
    {
        var overridePtr = (byte*)Marshal.StringToCoTaskMemUTF8(@override);
        try
        {
            var handle = Sdl.OpenTitleStorage(overridePtr, properties is null ? 0 : properties.ID);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Unable to open title storage '{(@override is null ? "default" : @override)}: {Sdl.GetError()}."
                )
                : new Storage(handle);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)overridePtr);
        }
    }

    /// <summary>
    /// Opens the user storage for the specified organization and application.
    /// </summary>
    /// <param name="org">The organization name.</param>
    /// <param name="app">The application name.</param>
    /// <param name="properties">The property group for the storage, or <c>null</c> for default properties.</param>
    /// <returns>A <see cref="Storage"/> instance representing the opened user storage.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the user storage cannot be opened.</exception>
    public static Storage OpenUser(string org, string app, PropertyGroup? properties = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(org);
        ArgumentException.ThrowIfNullOrWhiteSpace(app);
        var orgPtr = (byte*)Marshal.StringToCoTaskMemUTF8(org);
        var appPtr = (byte*)Marshal.StringToCoTaskMemUTF8(app);
        try
        {
            var handle = Sdl.OpenUserStorage(
                orgPtr,
                appPtr,
                properties is null ? 0 : properties.ID
            );
            return handle is null
                ? throw new InvalidOperationException(
                    $"Unable to open user storage '{org}/{app}': {Sdl.GetError()}."
                )
                : new Storage(handle);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)appPtr);
            Marshal.FreeCoTaskMem((nint)orgPtr);
        }
    }

    /// <summary>
    /// Opens the file storage at the specified path.
    /// </summary>
    /// <param name="path">The path to the file storage.</param>
    /// <returns>A <see cref="Storage"/> instance representing the opened file storage.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the file storage cannot be opened.</exception>
    public static Storage OpenFile(string? path)
    {
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            var handle = Sdl.OpenFileStorage(pathPtr);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Unable to open file storage '{path}': {Sdl.GetError()}."
                )
                : new Storage(handle);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Opens a storage interface using the specified API callbacks.
    /// </summary>
    /// <param name="callbacks">The API callbacks to use for the storage interface.</param>
    /// <returns>A <see cref="Storage"/> instance representing the opened storage interface.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the callbacks or required callback methods are null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the storage interface cannot be opened.</exception>
    public static Storage Open(StorageApiCallbacks callbacks)
    {
        ArgumentNullException.ThrowIfNull(callbacks);
        ArgumentNullException.ThrowIfNull(callbacks.Close);
        ArgumentNullException.ThrowIfNull(callbacks.Ready);
        var callbacksHandle = GCHandle.Alloc(callbacks);
        Sdl.StorageInterface iface = default;
        Sdl.InitInterface(&iface);

        iface.Close = &StorageCloseHandler;
        iface.Ready = &StorageReadyHandler;
        iface.Enumerate = &StorageEnumerateHandler;
        iface.Info = &StorageInfoHandler;
        iface.ReadFile = &StorageReadFileHandler;
        iface.WriteFile = &StorageWriteFileHandler;
        iface.MkDir = &StorageMkDirHandler;
        iface.Remove = &StorageRemoveHandler;
        iface.Rename = &StorageRenameHandler;
        iface.Copy = &StorageCopyHandler;
        iface.SpaceRemaining = &StorageSpaceRemainingHandler;

        var handle = Sdl.OpenStorage(&iface, (void*)GCHandle.ToIntPtr(callbacksHandle));
        return handle is null
            ? throw new InvalidOperationException($"Unable to open storage: {Sdl.GetError()}.")
            : new Storage(handle, callbacksHandle);
    }

    /// <summary>
    /// Disposes the storage, releasing any associated resources.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the storage cannot be closed.</exception>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_callbacksHandle.IsAllocated)
        {
            _callbacksHandle.Free();
        }

        if (!Sdl.CloseStorage(_handle))
        {
            throw new InvalidOperationException(
                $"Failed to close the open storage device: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Gets the size of the specified file within the storage.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <returns>The size of the file in bytes.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file size cannot be retrieved.</exception>
    public ulong GetFileSize(string path)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            return !Sdl.GetStorageFileSize(_handle, pathPtr, out var length)
                ? throw new InvalidOperationException(
                    $"Failed to get file size for '{path}': {Sdl.GetError()}."
                )
                : length;
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Reads the contents of the specified file into the provided destination buffer.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="destination">The buffer to receive the file contents.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be read.</exception>
    public void ReadFile(string path, Span<byte> destination)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            fixed (byte* destinationPtr = destination)
            {
                if (
                    !Sdl.ReadStorageFile(
                        _handle,
                        pathPtr,
                        destinationPtr,
                        (ulong)destination.Length
                    )
                )
                {
                    throw new InvalidOperationException(
                        $"Failed to read file '{path}': {Sdl.GetError()}."
                    );
                }
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Writes the contents of the provided source buffer to the specified file.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="source">The buffer containing the data to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be written.</exception>
    public void WriteFile(string path, ReadOnlySpan<byte> source)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            fixed (byte* sourcePtr = source)
            {
                if (!Sdl.WriteStorageFile(_handle, pathPtr, sourcePtr, (ulong)source.Length))
                {
                    throw new InvalidOperationException(
                        $"Failed to write file '{path}': {Sdl.GetError()}."
                    );
                }
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Creates a directory at the specified path within the storage.
    /// </summary>
    /// <param name="path">The path to the directory to create.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the directory cannot be created.</exception>
    public void CreateDirectory(string path)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            if (!Sdl.CreateStorageDirectory(_handle, pathPtr))
            {
                throw new InvalidOperationException(
                    $"Failed to create directory '{path}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Enumerates the contents of the specified directory within the storage.
    /// </summary>
    /// <param name="path">The path to the directory to enumerate.</param>
    /// <param name="callback">The callback to invoke for each directory entry.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the callback is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the directory cannot be enumerated.</exception>
    public void EnumerateDirectory(string path, FileSystem.EnumerateDirectoryCallback callback)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(callback);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            var handle = GCHandle.Alloc(callback);
            if (
                !Sdl.EnumerateStorageDirectory(
                    _handle,
                    pathPtr,
                    &FileSystem.EnumerateDirectoryHandler,
                    (void*)GCHandle.ToIntPtr(handle)
                )
            )
            {
                throw new InvalidOperationException(
                    $"Failed to enumerate directory '{path}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Removes the specified path (file or directory) from the storage.
    /// </summary>
    /// <param name="path">The path to remove.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path cannot be removed.</exception>
    public void RemovePath(string path)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            if (!Sdl.RemoveStoragePath(_handle, pathPtr))
            {
                throw new InvalidOperationException(
                    $"Failed to remove storage path '{path}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Renames a path within the storage.
    /// </summary>
    /// <param name="oldPath">The current path of the file or directory.</param>
    /// <param name="newPath">The new path for the file or directory.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the old or new path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path cannot be renamed.</exception>
    public void RenamePath(string oldPath, string newPath)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(oldPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(newPath);
        var oldPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(oldPath);
        var newPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(newPath);
        try
        {
            if (!Sdl.RenameStoragePath(_handle, oldPathPtr, newPathPtr))
            {
                throw new InvalidOperationException(
                    $"Failed to rename storage path from '{oldPath}' to '{newPath}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)newPathPtr);
            Marshal.FreeCoTaskMem((nint)oldPathPtr);
        }
    }

    /// <summary>
    /// Copies a file within the storage.
    /// </summary>
    /// <param name="oldPath">The current path of the file.</param>
    /// <param name="newPath">The new path for the file.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the old or new path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be copied.</exception>
    public void CopyFile(string oldPath, string newPath)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(oldPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(newPath);
        var oldPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(oldPath);
        var newPathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(newPath);
        try
        {
            if (!Sdl.CopyStorageFile(_handle, oldPathPtr, newPathPtr))
            {
                throw new InvalidOperationException(
                    $"Failed to copy storage path from '{oldPath}' to '{newPath}': {Sdl.GetError()}."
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
    /// Retrieves information about a path within the storage.
    /// </summary>
    /// <param name="path">The path to the file or directory.</param>
    /// <returns>A <see cref="PathInfo"/> instance containing information about the path.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the path information cannot be retrieved.</exception>
    public PathInfo GetPathInfo(string path)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            return !Sdl.GetStoragePathInfo(_handle, pathPtr, out var info)
                ? throw new InvalidOperationException(
                    $"Failed to get storage path info for '{path}': {Sdl.GetError()}."
                )
                : InternalUtilities.CreatePathInfoFromNative(info);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Globs the specified directory within the storage for files matching the given pattern.
    /// </summary>
    /// <param name="path">The directory path to search.</param>
    /// <param name="pattern">The search pattern (e.g., "*.txt").</param>
    /// <param name="isCaseInsensitive">Indicates whether the search should be case-insensitive.</param>
    /// <returns>An array of matching file paths.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the storage has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the path is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the directory cannot be globbed.</exception>
    public string[] GlobDirectory(
        string path,
        string? pattern = null,
        bool isCaseInsensitive = true
    )
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        var patternPtr = (byte*)Marshal.StringToCoTaskMemUTF8(pattern);
        try
        {
            var result = Sdl.GlobStorageDirectory(
                _handle,
                pathPtr,
                patternPtr,
                isCaseInsensitive ? Sdl.GlobFlags.CaseInsenitive : Sdl.GlobFlags.None,
                out var count
            );
            if (result is null)
            {
                throw new InvalidOperationException(
                    $"Failed to glob storage directory for path '{path}' with pattern '{pattern}': {Sdl.GetError()}."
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

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageCloseHandler(void* userdata)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        try
        {
            callbacks.Close();
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageReadyHandler(void* userdata)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        try
        {
            return callbacks.Ready() ? (sbyte)1 : (sbyte)0; // true or false
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageEnumerateHandler(
        void* userdata,
        byte* path,
        delegate* unmanaged[Cdecl]<void*, byte*, byte*, EnumerationResult> callback,
        void* callbackUserdata
    )
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.Enumerate is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            var result = EnumerationResult.Continue;
            callbacks.Enumerate(pathStr, (directory, file) =>
            {
                if (result is not EnumerationResult.Continue)
                {
                    return result;
                }

                var directoryPtr = (byte*)Marshal.StringToCoTaskMemUTF8(directory);
                var filePtr = (byte*)Marshal.StringToCoTaskMemUTF8(file);
                try
                {
                    result = callback(callbackUserdata, directoryPtr, filePtr);
                    return result;
                }
                finally
                {
                    Marshal.FreeCoTaskMem((nint)filePtr);
                    Marshal.FreeCoTaskMem((nint)directoryPtr);
                }
            });

            return result is not EnumerationResult.Failure ? (sbyte)1 : (sbyte)0; // true or false
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageInfoHandler(void* userdata, byte* path, Sdl.PathInfo* info)
    {
        *info = default;
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.Info is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            var result = callbacks.Info(pathStr);
            *info = InternalUtilities.CreateNativePathInfoFromManaged(result);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageReadFileHandler(
        void* userdata,
        byte* path,
        void* destination,
        ulong length
    )
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.ReadFile is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            var buffer = new Span<byte>(destination, (int)length);
            callbacks.ReadFile(pathStr, buffer);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageWriteFileHandler(
        void* userdata,
        byte* path,
        void* source,
        ulong length
    )
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.WriteFile is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            var buffer = new ReadOnlySpan<byte>(source, (int)length);
            callbacks.WriteFile(pathStr, buffer);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageMkDirHandler(void* userdata, byte* path)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.CreateDirectory is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            callbacks.CreateDirectory(pathStr);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageRemoveHandler(void* userdata, byte* path)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.RemovePath is null)
        {
            return 1; // true
        }

        try
        {
            var pathStr = Marshal.PtrToStringUTF8((nint)path) ?? string.Empty;
            callbacks.RemovePath(pathStr);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageRenameHandler(void* userdata, byte* oldPath, byte* newPath)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.RenamePath is null)
        {
            return 1; // true
        }

        try
        {
            var oldPathStr = Marshal.PtrToStringUTF8((nint)oldPath) ?? string.Empty;
            var newPathStr = Marshal.PtrToStringUTF8((nint)newPath) ?? string.Empty;
            callbacks.RenamePath(oldPathStr, newPathStr);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte StorageCopyHandler(void* userdata, byte* srcPath, byte* destPath)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0; // false
        }

        if (callbacks.CopyFile is null)
        {
            return 1; // true
        }

        try
        {
            var srcPathStr = Marshal.PtrToStringUTF8((nint)srcPath) ?? string.Empty;
            var destPathStr = Marshal.PtrToStringUTF8((nint)destPath) ?? string.Empty;
            callbacks.CopyFile(srcPathStr, destPathStr);
            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static ulong StorageSpaceRemainingHandler(void* userdata)
    {
        if (userdata is null)
        {
            return 0;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not StorageApiCallbacks callbacks)
        {
            return 0;
        }

        if (callbacks.SpaceRemaining is null)
        {
            return 0;
        }

        try
        {
            return callbacks.SpaceRemaining();
        }
        catch
        {
            return 0;
        }
    }
}
