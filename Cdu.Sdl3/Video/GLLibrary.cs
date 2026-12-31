using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents an OpenGL library.
/// </summary>
public sealed unsafe class GLLibrary : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Loads an OpenGL library from the specified path.
    /// </summary>
    /// <param name="path">The path to the OpenGL library, or <see langword="null"/> to use the default library.</param>
    /// <returns>A <see cref="GLLibrary"/> instance representing the loaded library.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static GLLibrary Load(string? path)
    {
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            return !Sdl.GLLoadLibrary(pathPtr)
                ? throw new InvalidOperationException(
                    $"Failed to load OpenGL library from path '{path}': {Sdl.GetError()}."
                )
                : new GLLibrary();
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Tries to load an OpenGL library from the specified path.
    /// </summary>
    /// <param name="path">The path to the OpenGL library, or <see langword="null"/> to use the default library.</param>
    /// <param name="library">When this method returns, contains the loaded <see cref="GLLibrary"/> instance if successful; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the library was loaded successfully; otherwise, <see langword="false"/>.</returns>
    public static bool TryLoad(string? path, out GLLibrary? library)
    {
        try
        {
            library = Load(path);
            return true;
        }
        catch
        {
            library = null;
            return false;
        }
    }

    /// <summary>
    /// Disposes the OpenGL library.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.GLUnloadLibrary();
    }

    /// <summary>
    /// Gets an OpenGL function pointer as a delegate of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the delegate representing the OpenGL function.</typeparam>
    /// <param name="functionName">The name of the OpenGL function.</param>
    /// <returns>A delegate of type <typeparamref name="T"/> representing the OpenGL function.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the library has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the OpenGL function could not be retrieved.</exception>
    public T GetFunction<T>(string functionName)
        where T : Delegate
    {
        ThrowIfDisposed();
        var functionNamePtr = (byte*)Marshal.StringToCoTaskMemUTF8(functionName);
        try
        {
            var functionPtr = Sdl.GLGetProcAddress(functionNamePtr);
            return functionPtr is null
                ? throw new InvalidOperationException(
                    $"Failed to get OpenGL function '{functionName}': {Sdl.GetError()}."
                )
                : Marshal.GetDelegateForFunctionPointer<T>((nint)functionPtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)functionNamePtr);
        }
    }

    /// <summary>
    /// Gets an EGL function pointer as a delegate of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the delegate representing the EGL function.</typeparam>
    /// <param name="functionName">The name of the EGL function.</param>
    /// <returns>A delegate of type <typeparamref name="T"/> representing the EGL function.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the library has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the EGL function could not be retrieved.</exception>
    public T GetEglFunction<T>(string functionName)
        where T : Delegate
    {
        ThrowIfDisposed();
        var functionNamePtr = (byte*)Marshal.StringToCoTaskMemUTF8(functionName);
        try
        {
            var functionPtr = Sdl.EglGetProcAddress(functionNamePtr);
            return functionPtr is null
                ? throw new InvalidOperationException(
                    $"Failed to get EGL function '{functionName}': {Sdl.GetError()}."
                )
                : Marshal.GetDelegateForFunctionPointer<T>((nint)functionPtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)functionNamePtr);
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
