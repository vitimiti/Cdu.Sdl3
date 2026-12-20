using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents a palette of colors in SDL.
/// </summary>
public sealed unsafe class Palette : IDisposable
{
    private readonly bool _ownsHandle = true;

    private bool _disposed;

    /// <summary>
    /// Gets the number of colors in the palette.
    /// </summary>
    public int ColorCount
    {
        get
        {
            ThrowIfDisposed();
            return Handle->NColors;
        }
    }

    /// <summary>
    /// Gets the colors in the palette.
    /// </summary>
    public IReadOnlyCollection<Color> Colors
    {
        get
        {
            ThrowIfDisposed();
            return InternalUtilities.CreateManagedColors(
                new ReadOnlySpan<Sdl.Color>(Handle->Colors, Handle->NColors)
            );
        }
    }

    /// <summary>
    /// Gets the version of the palette.
    /// </summary>
    public uint Version
    {
        get
        {
            ThrowIfDisposed();
            return Handle->Version;
        }
    }

    /// <summary>
    /// Gets the reference count of the palette.
    /// </summary>
    public int ReferenceCount
    {
        get
        {
            ThrowIfDisposed();
            return Handle->RefCount;
        }
    }

    /// <summary>
    /// Gets the native handle of the palette.
    /// </summary>
    internal Sdl.Palette* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Palette"/> class with the specified number of colors.
    /// </summary>
    /// <param name="colorCount">The number of colors in the palette.</param>
    /// <exception cref="InvalidOperationException">Thrown if the palette cannot be created.</exception>
    public Palette(int colorCount)
    {
        Handle = Sdl.CreatePalette(colorCount);
        if (Handle is null)
        {
            throw new InvalidOperationException(
                $"Unable to create a palette with {colorCount} colors: {Sdl.GetError()}"
            );
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Palette"/> class with the specified native handle and ownership flag.
    /// </summary>
    /// <param name="handle">The native handle of the palette.</param>
    /// <param name="ownsHandle">Indicates whether the palette owns the native handle.</param>
    internal Palette(Sdl.Palette* handle, bool ownsHandle = true)
    {
        Handle = handle;
        _ownsHandle = ownsHandle;
    }

    /// <summary>
    /// Tries to create a new instance of the <see cref="Palette"/> class with the specified number of colors.
    /// </summary>
    /// <param name="colorCount">The number of colors in the palette.</param>
    /// <param name="result">The created palette if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if creation fails; otherwise, <see langword="null" />.</param>
    public static bool TryCreate(int colorCount, out Palette? result, out string? error)
    {
        try
        {
            result = new Palette(colorCount);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            result = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Releases the resources used by the palette.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_ownsHandle)
        {
            Sdl.DestroyPalette(Handle);
        }
    }

    /// <summary>
    /// Sets the colors in the palette.
    /// </summary>
    /// <param name="colors">The array of colors to set.</param>
    /// <param name="offset">The offset in the array to start from.</param>
    /// <param name="count">The number of colors to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the palette has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the colors array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the offset or count is out of range.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the colors fails.</exception>
    public void SetColors(Color[] colors, int offset, int count)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(colors);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset + count, colors.Length);
        SetColors(new ReadOnlySpan<Color>(colors, offset, count));
    }

    /// <summary>
    /// Sets the colors in the palette using a read-only span of colors.
    /// </summary>
    /// <param name="colors">The read-only span of colors to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the palette has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the colors fails.</exception>
    public void SetColors(ReadOnlySpan<Color> colors)
    {
        ThrowIfDisposed();
        fixed (Sdl.Color* colorPtr = InternalUtilities.CreateNativeColors(colors))
        {
            if (!Sdl.SetPaletteColors(Handle, colorPtr, 0, colors.Length))
            {
                throw new InvalidOperationException(
                    $"Unable to set palette colors: {Sdl.GetError()}"
                );
            }
        }
    }

    /// <summary>
    /// Tries to set the colors in the palette.
    /// </summary>
    /// <param name="colors">The array of colors to set.</param>
    /// <param name="offset">The offset in the array to start from.</param>
    /// <param name="count">The number of colors to set.</param>
    /// <param name="error">The error message if setting the colors fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> the colors were set successfully; otherwise, <see langword="false" />.</returns>
    public bool TrySetColors(Color[] colors, int offset, int count, out string? error)
    {
        try
        {
            SetColors(colors, offset, count);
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
    /// Tries to set the colors in the palette using a read-only span of colors.
    /// </summary>
    /// <param name="colors">The read-only span of colors to set.</param>
    /// <param name="error">The error message if setting the colors fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> the colors were set successfully; otherwise, <see langword="false" />.</returns>
    public bool TrySetColors(ReadOnlySpan<Color> colors, out string? error)
    {
        try
        {
            SetColors(colors);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
