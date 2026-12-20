using System.Collections.ObjectModel;
using System.Drawing;
using System.Text;
using Cdu.Sdl3.Extensions;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.IO;
using Cdu.Sdl3.Properties;
using Cdu.Sdl3.Utilities;

namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents a 2D surface that can be manipulated and rendered.
/// </summary>
public sealed unsafe class Surface : IDisposable, ICloneable
{
    private readonly bool _ownsHandle = true;

    private bool _disposed;

    /// <summary>
    /// Gets the handle to the underlying SDL surface.
    /// </summary>
    internal Sdl.Surface* Handle { get; }

    /// <summary>
    /// Gets a value indicating whether the surface must be locked before access.
    /// </summary>
    public bool MustLock
    {
        get
        {
            ThrowIfDisposed();
            return (Handle->Flags & SurfaceModes.LockNeeded) == SurfaceModes.LockNeeded;
        }
    }

    /// <summary>
    /// Gets the flags associated with the surface.
    /// </summary>
    public SurfaceModes Flags
    {
        get
        {
            ThrowIfDisposed();
            return Handle->Flags;
        }
    }

    /// <summary>
    /// Gets the pixel format of the surface.
    /// </summary>
    public PixelFormat Format
    {
        get
        {
            ThrowIfDisposed();
            return Handle->Format;
        }
    }

    /// <summary>
    /// Gets the size of the surface.
    /// </summary>
    public Size Size
    {
        get
        {
            ThrowIfDisposed();
            return new Size(Handle->Width, Handle->Height);
        }
    }

    /// <summary>
    /// Gets the pitch (number of bytes per row) of the surface.
    /// </summary>
    public int Pitch
    {
        get
        {
            ThrowIfDisposed();
            return Handle->Pitch;
        }
    }

    /// <summary>
    /// Gets or sets the pixel data of the surface.
    /// </summary>
    public ICollection<byte> Pixels
    {
        get
        {
            ThrowIfDisposed();
            return new ReadOnlyCollection<byte>(
                new Span<byte>(Handle->Pixels, Handle->Pitch * Handle->Height).ToArray()
            );
        }
        set
        {
            ThrowIfDisposed();
            if (Handle->Pixels is null)
            {
                return;
            }

            var span = new Span<byte>(Handle->Pixels, Handle->Pitch * Handle->Height);
            var pixels = value.ToArray();
            pixels.AsSpan(0, int.Min(pixels.Length, span.Length)).CopyTo(span);
        }
    }

    /// <summary>
    /// Gets the reference count of the surface.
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
    /// Gets the colorspace of the surface.
    /// </summary>
    public Colorspace Colorspace
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.GetSurfaceColorspace(Handle);
        }
    }

    /// <summary>
    /// Gets the palette of the surface, if it has one.
    /// </summary>
    public Palette? Palette
    {
        get
        {
            ThrowIfDisposed();
            var handle = Sdl.GetSurfacePalette(Handle);
            return handle is null ? null : new Palette(handle, ownsHandle: false);
        }
    }

    /// <summary>
    /// Gets a value indicating whether the surface has alternate images.
    /// </summary>
    public bool HasAlternateImages
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.SurfaceHasAlternateImages(Handle);
        }
    }

    /// <summary>
    /// Gets a value indicating whether the surface has RLE acceleration.
    /// </summary>
    public bool HasRle
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.SurfaceHasRle(Handle);
        }
    }

    /// <summary>
    /// Gets a value indicating whether the surface has a color key.
    /// </summary>
    public bool HasColorKey
    {
        get
        {
            ThrowIfDisposed();
            return Sdl.SurfaceHasColorKey(Handle);
        }
    }

    /// <summary>
    /// Initializes a new surface with the specified size and pixel format.
    /// </summary>
    /// <param name="size">The size of the surface.</param>
    /// <param name="format">The pixel format of the surface.</param>
    /// <exception cref="InvalidOperationException">Thrown if the surface could not be created.</exception>
    public Surface(Size size, PixelFormat format)
    {
        Handle = Sdl.CreateSurface(size.Width, size.Height, format);
        if (Handle is null)
        {
            throw new InvalidOperationException(
                $"Failed to create surface with size {size} and format {format}: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Initializes a new surface with the specified size, pixel format, pixel data, and pitch.
    /// </summary>
    /// <param name="size">The size of the surface.</param>
    /// <param name="format">The pixel format of the surface.</param>
    /// <param name="pixels">The pixel data for the surface.</param>
    /// <param name="pitch">The pitch (number of bytes per row) of the surface.</param>
    /// <exception cref="InvalidOperationException">Thrown if the surface could not be created.</exception>
    public Surface(Size size, PixelFormat format, ReadOnlySpan<byte> pixels, int pitch)
    {
        fixed (byte* pixelsPtr = pixels)
        {
            Handle = Sdl.CreateSurfaceFrom(size.Width, size.Height, format, pixelsPtr, pitch);
        }

        if (Handle is null)
        {
            throw new InvalidOperationException(
                $"Failed to create surface with size {size} and format {format} with the given pixels and a pitch of {pitch}: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Surface"/> class with the specified handle and ownership flag.
    /// </summary>
    /// <param name="handle">The handle to the SDL surface.</param>
    /// <param name="ownsHandle">Indicates whether this instance owns the handle and is responsible for freeing it.</param>
    internal Surface(Sdl.Surface* handle, bool ownsHandle = true)
    {
        Handle = handle;
        _ownsHandle = ownsHandle;
    }

    /// <summary>
    /// Loads a surface from the specified file.
    /// </summary>
    /// <param name="file">The path to the file.</param>
    /// <returns>The loaded surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the surface could not be loaded from the file.</exception>
    public static Surface Load(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        fixed (byte* filePtr = System.Text.Encoding.UTF8.GetBytes(file + '\0'))
        {
            var handle = Sdl.LoadSurface(filePtr);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Failed to load surface from file '{file}': {Sdl.GetError()}."
                )
                : new Surface(handle);
        }
    }

    /// <summary>
    /// Loads a BMP surface from the specified file.
    /// </summary>
    /// <param name="file">The path to the BMP file.</param>
    /// <returns>The loaded surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the BMP surface could not be loaded from the file.</exception>
    public static Surface LoadBmp(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        fixed (byte* filePtr = System.Text.Encoding.UTF8.GetBytes(file + '\0'))
        {
            var handle = Sdl.LoadBmp(filePtr);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Failed to load BMP from file '{file}': {Sdl.GetError()}."
                )
                : new Surface(handle);
        }
    }

    /// <summary>
    /// Loads a PNG surface from the specified file.
    /// </summary>
    /// <param name="file">The path to the PNG file.</param>
    /// <returns>The loaded surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the PNG surface could not be loaded from the file.</exception>
    public static Surface LoadPng(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        fixed (byte* filePtr = System.Text.Encoding.UTF8.GetBytes(file + '\0'))
        {
            var handle = Sdl.LoadPng(filePtr);
            return handle is null
                ? throw new InvalidOperationException(
                    $"Failed to load PNG from file '{file}': {Sdl.GetError()}."
                )
                : new Surface(handle);
        }
    }

    /// <summary>
    /// Converts pixels from the source format to the destination format.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data and format.</param>
    /// <param name="destination">The destination pixel data and format.</param>
    /// <exception cref="InvalidOperationException">Thrown if the pixel conversion fails.</exception>
    public static void ConvertPixels(
        Size size,
        (PixelFormat Format, IReadOnlyCollection<byte> Pixels, int Pitch) source,
        (PixelFormat Format, ICollection<byte> Pixels, int Pitch) destination
    )
    {
        fixed (byte* srcPtr = source.Pixels.ToArray())
        fixed (byte* dstPtr = destination.Pixels.ToArray())
        {
            if (
                !Sdl.ConvertPixels(
                    size.Width,
                    size.Height,
                    source.Format,
                    srcPtr,
                    source.Pitch,
                    destination.Format,
                    dstPtr,
                    destination.Pitch
                )
            )
            {
                throw new InvalidOperationException($"Failed to convert pixels: {Sdl.GetError()}.");
            }
        }
    }

    /// <summary>
    /// Converts pixels and colorspace from the source format to the destination format.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data, format, colorspace, and properties.</param>
    /// <param name="destination">The destination pixel data, format, colorspace, and properties.</param>
    /// <exception cref="InvalidOperationException">Thrown if the pixel and colorspace conversion fails.</exception>
    public static void ConvertPixels(
        Size size,
        (
            PixelFormat Format,
            Colorspace Colorspace,
            IReadOnlyCollection<byte> Pixels,
            int Pitch,
            PropertyGroup? Properties
        ) source,
        (
            PixelFormat Format,
            Colorspace Colorspace,
            ICollection<byte> Pixels,
            int Pitch,
            PropertyGroup? Properties
        ) destination
    )
    {
        fixed (byte* srcPtr = source.Pixels.ToArray())
        fixed (byte* dstPtr = destination.Pixels.ToArray())
        {
            if (
                !Sdl.ConvertPixelsAndColorspace(
                    size.Width,
                    size.Height,
                    source.Format,
                    source.Colorspace,
                    source.Properties is null ? 0 : source.Properties.ID,
                    srcPtr,
                    source.Pitch,
                    destination.Format,
                    destination.Colorspace,
                    destination.Properties is null ? 0 : destination.Properties.ID,
                    dstPtr,
                    destination.Pitch
                )
            )
            {
                throw new InvalidOperationException($"Failed to convert pixels: {Sdl.GetError()}.");
            }
        }
    }

    /// <summary>
    /// Tries to convert pixels from the source format to the destination format.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data and format.</param>
    /// <param name="destination">The destination pixel data and format.</param>
    /// <param name="error">The error message if the conversion fails.</param>
    /// <returns><see langword="true"/> if the conversion succeeds; otherwise, false.</returns>
    public static bool TryConvertPixels(
        Size size,
        (PixelFormat Format, IReadOnlyCollection<byte> Pixels, int Pitch) source,
        (PixelFormat Format, ICollection<byte> Pixels, int Pitch) destination,
        out string? error
    )
    {
        try
        {
            ConvertPixels(size, source, destination);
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
    /// Tries to convert pixels and colorspace from the source format to the destination format.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data, format, colorspace, and properties.</param>
    /// <param name="destination">The destination pixel data, format, colorspace, and properties.</param>
    /// <param name="error">The error message if the conversion fails.</param>
    /// <returns><see langword="true"/> if the conversion succeeds; otherwise, <see langword="false"/>.</returns>
    public static bool TryConvertPixels(
        Size size,
        (
            PixelFormat Format,
            Colorspace Colorspace,
            IReadOnlyCollection<byte> Pixels,
            int Pitch,
            PropertyGroup? Properties
        ) source,
        (
            PixelFormat Format,
            Colorspace Colorspace,
            ICollection<byte> Pixels,
            int Pitch,
            PropertyGroup? Properties
        ) destination,
        out string? error
    )
    {
        try
        {
            ConvertPixels(size, source, destination);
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
    /// Premultiplies the alpha channel of the pixel data.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data and format.</param>
    /// <param name="destination">The destination pixel data and format.</param>
    /// <param name="linear">Whether to use linear color space.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the alpha premultiplication fails.</exception>
    public void PremultiplyAlpha(
        Size size,
        (PixelFormat Format, IReadOnlyCollection<byte> Pixels, int Pitch) source,
        (PixelFormat Format, ICollection<byte> Pixels, int Pitch) destination,
        bool linear = true
    )
    {
        ThrowIfDisposed();
        fixed (byte* srcPtr = source.Pixels.ToArray())
        fixed (byte* dstPtr = destination.Pixels.ToArray())
        {
            if (
                !Sdl.PremultiplyAlpha(
                    size.Width,
                    size.Height,
                    source.Format,
                    srcPtr,
                    source.Pitch,
                    destination.Format,
                    dstPtr,
                    destination.Pitch,
                    linear
                )
            )
            {
                throw new InvalidOperationException(
                    $"Failed to premultiply alpha: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Attempts to premultiply the alpha channel of the pixel data.
    /// </summary>
    /// <param name="size">The size of the pixel data.</param>
    /// <param name="source">The source pixel data and format.</param>
    /// <param name="destination">The destination pixel data and format.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <param name="linear">Whether to use linear color space.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryPremultiplyAlpha(
        Size size,
        (PixelFormat Format, IReadOnlyCollection<byte> Pixels, int Pitch) source,
        (PixelFormat Format, ICollection<byte> Pixels, int Pitch) destination,
        out string? error,
        bool linear = true
    )
    {
        try
        {
            PremultiplyAlpha(size, source, destination, linear);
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
    /// Disposes the surface and releases its resources.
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
            Sdl.DestroySurface(Handle);
        }
    }

    /// <summary>
    /// Creates a duplicate of the surface.
    /// </summary>
    /// <returns>A new <see cref="Surface"/> instance that is a duplicate of the current surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface duplication fails.</exception>
    public object Clone()
    {
        ThrowIfDisposed();
        var handle = Sdl.DuplicateSurface(Handle);
        return handle is null
            ? throw new InvalidOperationException($"Failed to duplicate surface: {Sdl.GetError()}.")
            : new Surface(handle);
    }

    /// <summary>
    /// Sets the colorspace of the surface.
    /// </summary>
    /// <param name="colorspace">The colorspace to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the colorspace fails.</exception>
    public void SetColorspace(Colorspace colorspace)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceColorspace(Handle, colorspace))
        {
            throw new InvalidOperationException(
                $"Failed to set surface colorspace to {colorspace}: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the colorspace of the surface.
    /// </summary>
    /// <param name="colorspace">The colorspace to set.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TrySetColorspace(Colorspace colorspace, out string? error)
    {
        try
        {
            SetColorspace(colorspace);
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
    /// Creates a palette for the surface.
    /// </summary>
    /// <returns>A new <see cref="Palette"/> instance associated with the surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if creating the palette fails.</exception>
    public Palette CreatePalette()
    {
        ThrowIfDisposed();
        var handle = Sdl.CreateSurfacePalette(Handle);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to create palette for the surface: {Sdl.GetError()}."
            )
            : new Palette(handle, ownsHandle: false);
    }

    /// <summary>
    /// Attempts to create a palette for the surface.
    /// </summary>
    /// <param name="result">The resulting <see cref="Palette"/> if the operation succeeds; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryCreatePalette(out Palette? result, out string? error)
    {
        try
        {
            result = CreatePalette();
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
    /// Sets the palette for the surface.
    /// </summary>
    /// <param name="palette">The palette to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the palette fails.</exception>
    public void SetPalette(Palette palette)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(palette);
        if (!Sdl.SetSurfacePalette(Handle, palette.Handle))
        {
            throw new InvalidOperationException(
                $"Failed to set surface palette: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the palette for the surface.
    /// </summary>
    /// <param name="palette">The palette to set.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TrySetPalette(Palette palette, out string? error)
    {
        try
        {
            SetPalette(palette);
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
    /// Adds an alternate image to the surface.
    /// </summary>
    /// <param name="image">The alternate image to add.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if adding the alternate image fails.</exception>
    public void AddAlternateImage(Surface image)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(image);
        if (!Sdl.AddSurfaceAlternateImage(Handle, image.Handle))
        {
            throw new InvalidOperationException(
                $"Failed to add alternate image to the surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to add an alternate image to the surface.
    /// </summary>
    /// <param name="image">The alternate image to add.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryAddAlternateImage(Surface image, out string? error)
    {
        try
        {
            AddAlternateImage(image);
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
    /// Gets all images associated with the surface.
    /// </summary>
    /// <returns>An array of images associated with the surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if retrieving the images fails.</exception>
    public Surface[] GetImages()
    {
        ThrowIfDisposed();
        var ptr = Sdl.GetSurfaceImages(Handle, out int count);
        if (ptr is null)
        {
            throw new InvalidOperationException($"Failed to get surface images: {Sdl.GetError()}.");
        }

        try
        {
            var images = new Surface[count];
            for (int i = 0; i < count; i++)
            {
                images[i] = new Surface(ptr[i]);
            }

            return images;
        }
        finally
        {
            Sdl.Free(ptr);
        }
    }

    /// <summary>
    /// Attempts to get all images associated with the surface.
    /// </summary>
    /// <param name="images">The array of images if the operation succeeds.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryGetImages(out Surface[]? images, out string? error)
    {
        try
        {
            images = GetImages();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            images = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Removes all alternate images associated with the surface.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    public void RemoveAlternateImages()
    {
        ThrowIfDisposed();
        Sdl.RemoveSurfaceAlternateImages(Handle);
    }

    /// <summary>
    /// Locks the surface for direct pixel access.
    /// </summary>
    /// <returns>A <see cref="LockedSurface"/> representing the locked surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if locking the surface fails.</exception>
    public LockedSurface Lock()
    {
        ThrowIfDisposed();
        return !Sdl.LockSurface(Handle)
            ? throw new InvalidOperationException($"Failed to lock surface: {Sdl.GetError()}.")
            : new LockedSurface(this);
    }

    /// <summary>
    /// Attempts to lock the surface for direct pixel access.
    /// </summary>
    /// <param name="lockedSurface">The locked surface if the operation succeeds.</param>
    /// <param name="error">The error message if the operation fails.</param>
    /// <returns><see langword="true"/> if the operation succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryLock(out LockedSurface? lockedSurface, out string? error)
    {
        try
        {
            lockedSurface = Lock();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            lockedSurface = null;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Saves the surface as a BMP image to the specified stream.
    /// </summary>
    /// <param name="dst">The destination stream.</param>
    /// <param name="closeIO">Whether to close the stream after saving.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if the destination stream is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if saving the BMP fails.</exception>
    public void SaveBmp(IOStream dst, bool closeIO = false)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(dst);
        if (!Sdl.SaveBmpIO(Handle, dst.Handle, closeIO))
        {
            throw new InvalidOperationException($"Failed to save BMP to stream: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Saves the surface as a BMP image to the specified file.
    /// </summary>
    /// <param name="file">The destination file path.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if the file path is <see langword="null"/> or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Thrown if saving the BMP fails.</exception>
    public void SaveBmp(string file)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        var fileBytes = Encoding.UTF8.GetBytes(file);
        fixed (byte* filePtr = fileBytes)
        {
            if (!Sdl.SaveBmp(Handle, filePtr))
            {
                throw new InvalidOperationException(
                    $"Failed to save BMP to file: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Saves the surface as a PNG image to the specified stream.
    /// </summary>
    /// <param name="dst">The destination stream.</param>
    /// <param name="closeIO">Whether to close the stream after saving.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="dst"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if saving the PNG fails.</exception>
    public void SavePng(IOStream dst, bool closeIO = false)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(dst);
        if (!Sdl.SavePngIO(Handle, dst.Handle, closeIO))
        {
            throw new InvalidOperationException($"Failed to save PNG to stream: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Saves the surface as a PNG image to the specified file.
    /// </summary>
    /// <param name="file">The destination file path.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="file"/> is <see langword="null"/> or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Thrown if saving the PNG fails.</exception>
    public void SavePng(string file)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        var fileBytes = Encoding.UTF8.GetBytes(file);
        fixed (byte* filePtr = fileBytes)
        {
            if (!Sdl.SavePng(Handle, filePtr))
            {
                throw new InvalidOperationException(
                    $"Failed to save PNG to file: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Enables or disables run-length encoding (RLE) acceleration for the surface.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable RLE; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the RLE setting cannot be changed.</exception>
    public void SetRle(bool enabled)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceRle(Handle, enabled))
        {
            throw new InvalidOperationException(
                $"Failed to set RLE for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to enable or disable run-length encoding (RLE) acceleration for the surface.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable RLE; otherwise, <see langword="false"/>.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the setting succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TrySetRle(bool enabled, out string? error)
    {
        try
        {
            SetRle(enabled);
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
    /// Enables or disables the surface color key.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable the color key; otherwise, <see langword="false"/>.</param>
    /// <param name="key">The pixel value to use as the color key.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the color key cannot be changed.</exception>
    public void SetColorKey(bool enabled, PixelValue key)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceColorKey(Handle, enabled, key))
        {
            throw new InvalidOperationException(
                $"Failed to set color key for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to enable or disable the surface color key.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> to enable the color key; otherwise, <see langword="false"/>.</param>
    /// <param name="key">The pixel value to use as the color key.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the setting succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TrySetColorKey(bool enabled, PixelValue key, out string? error)
    {
        try
        {
            SetColorKey(enabled, key);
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
    /// Gets the surface color key.
    /// </summary>
    /// <returns>The pixel value used as the color key.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface has no color key or it cannot be retrieved.</exception>
    public PixelValue GetColorKey()
    {
        ThrowIfDisposed();
        return !Sdl.GetSurfaceColorKey(Handle, out var key)
            ? throw new InvalidOperationException(
                $"Failed to get color key for surface: {Sdl.GetError()}."
            )
            : key;
    }

    /// <summary>
    /// Attempts to get the surface color key.
    /// </summary>
    /// <param name="key">Receives the color key if the operation succeeds; otherwise, the default value.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the color key is retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetColorKey(out PixelValue key, out string? error)
    {
        try
        {
            key = GetColorKey();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            key = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the surface color modifier.
    /// </summary>
    /// <param name="color">The color whose RGB components will modulate the surface.</param>
    /// <param name="useAlpha"><see langword="true"/> to also set the surface alpha modifier from <paramref name="color"/>; otherwise, <see langword="false"/>.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting a color modifier fails.</exception>
    public void SetColorModifier(Color color, bool useAlpha = false)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceColorMod(Handle, color.R, color.G, color.B))
        {
            throw new InvalidOperationException(
                $"Failed to set color modifier for surface: {Sdl.GetError()}."
            );
        }

        if (useAlpha && !Sdl.SetSurfaceAlphaMod(Handle, color.A))
        {
            throw new InvalidOperationException(
                $"Failed to set alpha modifier for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the surface color modifier.
    /// </summary>
    /// <param name="color">The color whose RGB components will modulate the surface.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="useAlpha"><see langword="true"/> to also set the surface alpha modifier from <paramref name="color"/>; otherwise, <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if the modifier is set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetColorModifier(Color color, out string? error, bool useAlpha = false)
    {
        try
        {
            SetColorModifier(color, useAlpha);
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
    /// Gets the surface color modifier.
    /// </summary>
    /// <param name="useAlpha"><see langword="true"/> to include the surface alpha modifier in the result; otherwise, returns an opaque color.</param>
    /// <returns>The current surface color modifier.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a color modifier cannot be retrieved.</exception>
    public Color GetColorModifier(bool useAlpha = false)
    {
        ThrowIfDisposed();
        return !Sdl.GetSurfaceColorMod(Handle, out var r, out var g, out var b)
                ? throw new InvalidOperationException(
                    $"Failed to get color modifier for surface: {Sdl.GetError()}."
                )
            : !useAlpha ? Color.FromArgb(r, g, b)
            : !Sdl.GetSurfaceAlphaMod(Handle, out var a)
                ? throw new InvalidOperationException(
                    $"Failed to get alpha modifier for surface: {Sdl.GetError()}."
                )
            : Color.FromArgb(a, r, g, b);
    }

    /// <summary>
    /// Attempts to get the surface color modifier.
    /// </summary>
    /// <param name="color">Receives the modifier if the operation succeeds; otherwise, the default color.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="useAlpha"><see langword="true"/> to include the surface alpha modifier in the result; otherwise, returns an opaque color.</param>
    /// <returns><see langword="true"/> if the modifier is retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetColorModifier(out Color color, out string? error, bool useAlpha = false)
    {
        try
        {
            color = GetColorModifier(useAlpha);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            color = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the surface alpha modifier.
    /// </summary>
    /// <param name="alpha">The alpha value to apply to the surface.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the alpha modifier fails.</exception>
    public void SetAlphaModifier(byte alpha)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceAlphaMod(Handle, alpha))
        {
            throw new InvalidOperationException(
                $"Failed to set alpha modifier for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the surface alpha modifier.
    /// </summary>
    /// <param name="alpha">The alpha value to apply to the surface.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the modifier is set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetAlphaModifier(byte alpha, out string? error)
    {
        try
        {
            SetAlphaModifier(alpha);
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
    /// Gets the surface alpha modifier.
    /// </summary>
    /// <returns>The current surface alpha modifier.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the alpha modifier cannot be retrieved.</exception>
    public byte GetAlphaModifier()
    {
        ThrowIfDisposed();
        return !Sdl.GetSurfaceAlphaMod(Handle, out var alpha)
            ? throw new InvalidOperationException(
                $"Failed to get alpha modifier for surface: {Sdl.GetError()}."
            )
            : alpha;
    }

    /// <summary>
    /// Attempts to get the surface alpha modifier.
    /// </summary>
    /// <param name="alpha">Receives the modifier if the operation succeeds; otherwise, the default value.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the modifier is retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetAlphaModifier(out byte alpha, out string? error)
    {
        try
        {
            alpha = GetAlphaModifier();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            alpha = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the surface blend mode.
    /// </summary>
    /// <param name="blendMode">The blend mode to use.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the blend mode cannot be set.</exception>
    public void SetBlendMode(BlendModes blendMode)
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceBlendMode(Handle, blendMode))
        {
            throw new InvalidOperationException(
                $"Failed to set blend mode {blendMode} for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the surface blend mode.
    /// </summary>
    /// <param name="blendMode">The blend mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the blend mode is set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetBlendMode(BlendModes blendMode, out string? error)
    {
        try
        {
            SetBlendMode(blendMode);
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
    /// Gets the surface blend mode.
    /// </summary>
    /// <returns>The current surface blend mode.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the blend mode cannot be retrieved.</exception>
    public BlendModes GetBlendMode()
    {
        ThrowIfDisposed();
        return !Sdl.GetSurfaceBlendMode(Handle, out var blendMode)
            ? throw new InvalidOperationException(
                $"Failed to get blend mode for surface: {Sdl.GetError()}."
            )
            : blendMode;
    }

    /// <summary>
    /// Attempts to get the surface blend mode.
    /// </summary>
    /// <param name="blendMode">Receives the blend mode if the operation succeeds; otherwise, the default value.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the blend mode is retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBlendMode(out BlendModes blendMode, out string? error)
    {
        try
        {
            blendMode = GetBlendMode();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            blendMode = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the clipping rectangle used for drawing operations on the surface.
    /// </summary>
    /// <param name="rectangle">The clipping rectangle in surface coordinates.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the clipping rectangle cannot be set.</exception>
    public void SetClipRectangle(Rectangle rectangle)
    {
        ThrowIfDisposed();
        var rect = rectangle.ToRect();
        if (!Sdl.SetSurfaceClipRect(Handle, &rect))
        {
            throw new InvalidOperationException(
                $"Failed to set clip rectangle for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to set the clipping rectangle used for drawing operations on the surface.
    /// </summary>
    /// <param name="rectangle">The clipping rectangle in surface coordinates.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the clipping rectangle is set; otherwise, <see langword="false"/>.</returns>
    public bool TrySetClipRectangle(Rectangle rectangle, out string? error)
    {
        try
        {
            SetClipRectangle(rectangle);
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
    /// Removes the clipping rectangle from the surface.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the clipping rectangle cannot be removed.</exception>
    public void UnsetClipRectangle()
    {
        ThrowIfDisposed();
        if (!Sdl.SetSurfaceClipRect(Handle, null))
        {
            throw new InvalidOperationException(
                $"Failed to unset clip rectangle for surface: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to remove the clipping rectangle from the surface.
    /// </summary>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the clipping rectangle is removed; otherwise, <see langword="false"/>.</returns>
    public bool TryUnsetClipRectangle(out string? error)
    {
        try
        {
            UnsetClipRectangle();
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
    /// Gets the current clipping rectangle of the surface.
    /// </summary>
    /// <returns>The clipping rectangle in surface coordinates.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the clipping rectangle cannot be retrieved.</exception>
    public Rectangle GetClipRectangle()
    {
        ThrowIfDisposed();
        return !Sdl.GetSurfaceClipRect(Handle, out var rect)
            ? throw new InvalidOperationException(
                $"Failed to get clip rectangle for surface: {Sdl.GetError()}."
            )
            : Rectangle.FromRect(rect);
    }

    /// <summary>
    /// Attempts to get the current clipping rectangle of the surface.
    /// </summary>
    /// <param name="result">Receives the clipping rectangle if the operation succeeds; otherwise, the default rectangle.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the clipping rectangle is retrieved; otherwise, <see langword="false"/>.</returns>
    public bool TryGetClipRectangle(out Rectangle result, out string? error)
    {
        try
        {
            result = GetClipRectangle();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            result = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Flips the surface in the specified direction.
    /// </summary>
    /// <param name="flip">The direction in which to flip the surface.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be flipped.</exception>
    public void Flip(FlipMode flip)
    {
        ThrowIfDisposed();
        if (!Sdl.FlipSurface(Handle, flip))
        {
            throw new InvalidOperationException($"Failed to flip surface: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to flip the surface in the specified direction.
    /// </summary>
    /// <param name="flip">The direction in which to flip the surface.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the surface is flipped; otherwise, <see langword="false"/>.</returns>
    public bool TryFlip(FlipMode flip, out string? error)
    {
        try
        {
            Flip(flip);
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
    /// Rotates the surface by the specified angle.
    /// </summary>
    /// <param name="angle">The rotation angle in degrees.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be rotated.</exception>
    public void Rotate(float angle)
    {
        ThrowIfDisposed();
        if (!Sdl.RotateSurface(Handle, angle))
        {
            throw new InvalidOperationException($"Failed to rotate surface: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to rotate the surface by the specified angle.
    /// </summary>
    /// <param name="angle">The rotation angle in degrees.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the surface is rotated; otherwise, <see langword="false"/>.</returns>
    public bool TryRotate(float angle, out string? error)
    {
        try
        {
            Rotate(angle);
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
    /// Scales the surface to the specified size.
    /// </summary>
    /// <param name="size">The new surface size.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be scaled.</exception>
    public void Scale(Size size, ScaleMode scaleMode)
    {
        ThrowIfDisposed();
        if (!Sdl.ScaleSurface(Handle, size.Width, size.Height, scaleMode))
        {
            throw new InvalidOperationException($"Failed to scale surface: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to scale the surface to the specified size.
    /// </summary>
    /// <param name="size">The new surface size.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the surface is scaled; otherwise, <see langword="false"/>.</returns>
    public bool TryScale(Size size, ScaleMode scaleMode, out string? error)
    {
        try
        {
            Scale(size, scaleMode);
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
    /// Creates a copy of the surface converted to the specified pixel format.
    /// </summary>
    /// <param name="format">The pixel format for the converted surface.</param>
    /// <returns>The converted surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the source surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be converted.</exception>
    public Surface Convert(PixelFormat format)
    {
        ThrowIfDisposed();
        var handle = Sdl.ConvertSurface(Handle, format);
        return handle is null
            ? throw new InvalidOperationException($"Failed to convert surface: {Sdl.GetError()}.")
            : new Surface(handle);
    }

    /// <summary>
    /// Creates a copy of the surface converted to the specified pixel format and colorspace.
    /// </summary>
    /// <param name="format">The pixel format for the converted surface.</param>
    /// <param name="colorspace">The colorspace for the converted surface.</param>
    /// <param name="palette">The palette to use, or <see langword="null"/> to use no palette.</param>
    /// <param name="props">The properties to apply during conversion, or <see langword="null"/> to use no additional properties.</param>
    /// <returns>The converted surface.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the source surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be converted.</exception>
    public Surface Convert(
        PixelFormat format,
        Colorspace colorspace,
        Palette? palette = null,
        PropertyGroup? props = null
    )
    {
        ThrowIfDisposed();
        var handle = Sdl.ConvertSurfaceAndColorspace(
            Handle,
            format,
            palette is null ? null : palette.Handle,
            colorspace,
            props is null ? 0 : props.ID
        );

        return handle is null
            ? throw new InvalidOperationException($"Failed to convert surface: {Sdl.GetError()}.")
            : new Surface(handle);
    }

    /// <summary>
    /// Attempts to convert the surface to the specified pixel format.
    /// </summary>
    /// <param name="format">The pixel format to convert to.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if conversion succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryConvert(PixelFormat format, out string? error)
    {
        try
        {
            Convert(format);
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
    /// Attempts to convert the surface to the specified pixel format and colorspace.
    /// </summary>
    /// <param name="format">The pixel format to convert to.</param>
    /// <param name="colorspace">The colorspace to convert to.</param>
    /// <param name="palette">The palette to use, or <see langword="null"/> to use no palette.</param>
    /// <param name="props">The properties to apply during conversion, or <see langword="null"/> to use no additional properties.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if conversion succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryConvert(
        PixelFormat format,
        Colorspace colorspace,
        Palette? palette,
        PropertyGroup? props,
        out string? error
    )
    {
        try
        {
            Convert(format, colorspace, palette, props);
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
    /// Premultiplies the alpha channel of the surface pixels.
    /// </summary>
    /// <param name="linear"><see langword="true"/> to premultiply in linear color space; otherwise, uses the default color space.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if alpha premultiplication fails.</exception>
    public void PremultiplyAlpha(bool linear = true)
    {
        ThrowIfDisposed();
        if (!Sdl.PremultiplySurfaceAlpha(Handle, linear))
        {
            throw new InvalidOperationException(
                $"Failed to premultiply surface alpha: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to premultiply the alpha channel of the surface pixels.
    /// </summary>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="linear"><see langword="true"/> to premultiply in linear color space; otherwise, uses the default color space.</param>
    /// <returns><see langword="true"/> if alpha premultiplication succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryPremultiplyAlpha(out string? error, bool linear = true)
    {
        try
        {
            PremultiplyAlpha(linear);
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
    /// Fills the entire surface with the specified color.
    /// </summary>
    /// <param name="color">The color to fill the surface with.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be cleared.</exception>
    public void Clear(Color color)
    {
        ThrowIfDisposed();
        if (
            !Sdl.ClearSurface(
                Handle,
                (float)(color.R / 255F),
                (float)(color.G / 255F),
                (float)(color.B / 255F),
                (float)(color.A / 255F)
            )
        )
        {
            throw new InvalidOperationException($"Failed to clear surface: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to fill the entire surface with the specified color.
    /// </summary>
    /// <param name="color">The color to fill the surface with.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the surface is cleared; otherwise, <see langword="false"/>.</returns>
    public bool TryClear(Color color, out string? error)
    {
        try
        {
            Clear(color);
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
    /// Fills the entire surface with the specified pixel value.
    /// </summary>
    /// <param name="color">The pixel value to fill the surface with.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be filled.</exception>
    public void FillRectangle(PixelValue color)
    {
        ThrowIfDisposed();
        if (!Sdl.FillSurfaceRect(Handle, null, color))
        {
            throw new InvalidOperationException($"Failed to fill surface rect: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Fills the specified rectangle on the surface.
    /// </summary>
    /// <param name="rectangle">The rectangle to fill, in surface coordinates.</param>
    /// <param name="color">The pixel value to fill the rectangle with.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the rectangle cannot be filled.</exception>
    public void FillRectangle(Rectangle rectangle, PixelValue color)
    {
        ThrowIfDisposed();
        var rect = rectangle.ToRect();
        if (!Sdl.FillSurfaceRect(Handle, &rect, color))
        {
            throw new InvalidOperationException($"Failed to fill surface rect: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to fill the entire surface with the specified pixel value.
    /// </summary>
    /// <param name="color">The pixel value to fill the surface with.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the surface is filled; otherwise, <see langword="false"/>.</returns>
    public bool TryFillRectangle(PixelValue color, out string? error)
    {
        try
        {
            FillRectangle(color);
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
    /// Attempts to fill the specified rectangle on the surface.
    /// </summary>
    /// <param name="rectangle">The rectangle to fill, in surface coordinates.</param>
    /// <param name="color">The pixel value to fill the rectangle with.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the rectangle is filled; otherwise, <see langword="false"/>.</returns>
    public bool TryFillRectangle(Rectangle rectangle, PixelValue color, out string? error)
    {
        try
        {
            FillRectangle(rectangle, color);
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
    /// Fills multiple rectangles on the surface.
    /// </summary>
    /// <param name="rectangles">The rectangles to fill, in surface coordinates.</param>
    /// <param name="color">The pixel value to fill the rectangles with.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the rectangles cannot be filled.</exception>
    public void FillRectangles(ReadOnlySpan<Rectangle> rectangles, PixelValue color)
    {
        ThrowIfDisposed();
        var sdlRects = new Sdl.Rect[rectangles.Length];
        for (var i = 0; i < rectangles.Length; i++)
        {
            sdlRects[i] = rectangles[i].ToRect();
        }

        fixed (Sdl.Rect* rects = sdlRects)
        {
            if (!Sdl.FillSurfaceRects(Handle, rects, rectangles.Length, color))
            {
                throw new InvalidOperationException(
                    $"Failed to fill surface rects: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Attempts to fill multiple rectangles on the surface.
    /// </summary>
    /// <param name="rectangles">The rectangles to fill, in surface coordinates.</param>
    /// <param name="color">The pixel value to fill the rectangles with.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the rectangles are filled; otherwise, <see langword="false"/>.</returns>
    public bool TryFillRectangles(
        ReadOnlySpan<Rectangle> rectangles,
        PixelValue color,
        out string? error
    )
    {
        try
        {
            FillRectangles(rectangles, color);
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
    /// Copies this surface to a destination surface, optionally restricting the source and destination rectangles.
    /// </summary>
    /// <param name="destination">The surface to copy pixels to.</param>
    /// <param name="sourceClip">The source rectangle to copy, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to copy into, or <see langword="null"/> for the default destination position.</param>
    /// <param name="uncheckedBlit"><see langword="true"/> to use the unchecked blit operation; otherwise, uses the clipped operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the blit operation fails.</exception>
    public void Blit(
        Surface destination,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null,
        bool uncheckedBlit = false
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (uncheckedBlit)
        {
            if (
                !Sdl.BlitSurfaceUnchecked(
                    Handle,
                    srcRect.HasValue ? &srcRectVal : null,
                    destination.Handle,
                    dstRect.HasValue ? &dstRectVal : null
                )
            )
            {
                throw new InvalidOperationException(
                    $"Failed to blit surface unchecked: {Sdl.GetError()}."
                );
            }
        }
        else
        {
            if (
                !Sdl.BlitSurface(
                    Handle,
                    srcRect.HasValue ? &srcRectVal : null,
                    destination.Handle,
                    dstRect.HasValue ? &dstRectVal : null
                )
            )
            {
                throw new InvalidOperationException($"Failed to blit surface: {Sdl.GetError()}.");
            }
        }
    }

    /// <summary>
    /// Copies and scales this surface to a destination surface, optionally restricting the source and destination rectangles.
    /// </summary>
    /// <param name="destination">The surface to copy pixels to.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="sourceClip">The source rectangle to copy, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to copy into, or <see langword="null"/> for the default destination position.</param>
    /// <param name="uncheckedBlit"><see langword="true"/> to use the unchecked scaled blit operation; otherwise, uses the clipped operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the blit operation fails.</exception>
    public void Blit(
        Surface destination,
        ScaleMode scaleMode,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null,
        bool uncheckedBlit = false
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (uncheckedBlit)
        {
            if (
                !Sdl.BlitSurfaceScaledUnchecked(
                    Handle,
                    srcRect.HasValue ? &srcRectVal : null,
                    destination.Handle,
                    dstRect.HasValue ? &dstRectVal : null,
                    scaleMode
                )
            )
            {
                throw new InvalidOperationException(
                    $"Failed to blit surface scaled unchecked: {Sdl.GetError()}."
                );
            }
        }
        else
        {
            if (
                !Sdl.BlitSurfaceScaled(
                    Handle,
                    srcRect.HasValue ? &srcRectVal : null,
                    destination.Handle,
                    dstRect.HasValue ? &dstRectVal : null,
                    scaleMode
                )
            )
            {
                throw new InvalidOperationException(
                    $"Failed to blit surface scaled: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Attempts to copy this surface to a destination surface.
    /// </summary>
    /// <param name="destination">The surface to copy pixels to.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle to copy, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to copy into, or <see langword="null"/> for the default destination position.</param>
    /// <param name="uncheckedBlit"><see langword="true"/> to use the unchecked blit operation; otherwise, uses the clipped operation.</param>
    /// <returns><see langword="true"/> if the blit succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBlit(
        Surface destination,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null,
        bool uncheckedBlit = false
    )
    {
        try
        {
            Blit(destination, sourceClip, destinationClip, uncheckedBlit);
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
    /// Attempts to copy and scale this surface to a destination surface.
    /// </summary>
    /// <param name="destination">The surface to copy pixels to.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle to copy, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to copy into, or <see langword="null"/> for the default destination position.</param>
    /// <param name="uncheckedBlit"><see langword="true"/> to use the unchecked scaled blit operation; otherwise, uses the clipped operation.</param>
    /// <returns><see langword="true"/> if the blit succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBlit(
        Surface destination,
        ScaleMode scaleMode,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null,
        bool uncheckedBlit = false
    )
    {
        try
        {
            Blit(destination, scaleMode, sourceClip, destinationClip, uncheckedBlit);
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
    /// Tiles this surface across a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw the tiles onto.</param>
    /// <param name="sourceClip">The source rectangle to tile, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to fill, or <see langword="null"/> for the whole destination surface.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the tiled blit fails.</exception>
    public void BlitTiled(
        Surface destination,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (
            !Sdl.BlitSurfaceTiled(
                Handle,
                srcRect.HasValue ? &srcRectVal : null,
                destination.Handle,
                dstRect.HasValue ? &dstRectVal : null
            )
        )
        {
            throw new InvalidOperationException($"Failed to blit surface tiled: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Scales and tiles this surface across a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw the tiles onto.</param>
    /// <param name="scale">The scale factor to apply to the source tiles.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="sourceClip">The source rectangle to tile, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to fill, or <see langword="null"/> for the whole destination surface.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the scaled tiled blit fails.</exception>
    public void BlitTiled(
        Surface destination,
        float scale,
        ScaleMode scaleMode,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (
            !Sdl.BlitSurfaceTiledWithScale(
                Handle,
                srcRect.HasValue ? &srcRectVal : null,
                scale,
                scaleMode,
                destination.Handle,
                dstRect.HasValue ? &dstRectVal : null
            )
        )
        {
            throw new InvalidOperationException(
                $"Failed to blit surface tiled with scale: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to tile this surface across a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw the tiles onto.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle to tile, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to fill, or <see langword="null"/> for the whole destination surface.</param>
    /// <returns><see langword="true"/> if the tiled blit succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBlitTiled(
        Surface destination,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        try
        {
            BlitTiled(destination, sourceClip, destinationClip);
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
    /// Attempts to scale and tile this surface across a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw the tiles onto.</param>
    /// <param name="scale">The scale factor to apply to the source tiles.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle to tile, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle to fill, or <see langword="null"/> for the whole destination surface.</param>
    /// <returns><see langword="true"/> if the scaled tiled blit succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBlitTiled(
        Surface destination,
        float scale,
        ScaleMode scaleMode,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        try
        {
            BlitTiled(destination, scale, scaleMode, sourceClip, destinationClip);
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
    /// Draws this surface onto a destination using nine-grid scaling, preserving the corner regions while scaling the center and edges.
    /// </summary>
    /// <param name="destination">The surface to draw onto.</param>
    /// <param name="width">The left and right source border widths.</param>
    /// <param name="height">The top and bottom source border heights.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="sourceClip">The source rectangle, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle, or <see langword="null"/> for the default destination rectangle.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the nine-grid blit fails.</exception>
    public void Blit9Grid(
        Surface destination,
        (int Left, int Right) width,
        (int Top, int Bottomt) height,
        ScaleMode scaleMode,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (
            !Sdl.BlitSurface9Grid(
                Handle,
                srcRect.HasValue ? &srcRectVal : null,
                width.Left,
                width.Right,
                height.Top,
                height.Bottomt,
                scaleMode,
                destination.Handle,
                dstRect.HasValue ? &dstRectVal : null
            )
        )
        {
            throw new InvalidOperationException(
                $"Failed to blit surface 9-grid: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to draw this surface using nine-grid scaling.
    /// </summary>
    /// <param name="destination">The surface to draw onto.</param>
    /// <param name="width">The left and right source border widths.</param>
    /// <param name="height">The top and bottom source border heights.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle, or <see langword="null"/> for the default destination rectangle.</param>
    /// <returns><see langword="true"/> if the nine-grid blit succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryBlit9Grid(
        Surface destination,
        (int Left, int Right) width,
        (int Top, int Bottomt) height,
        ScaleMode scaleMode,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        try
        {
            Blit9Grid(destination, width, height, scaleMode, sourceClip, destinationClip);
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
    /// Stretches this surface to a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw onto.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="sourceClip">The source rectangle to stretch, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle, or <see langword="null"/> for the whole destination surface.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if stretching the surface fails.</exception>
    public void Stretch(
        Surface destination,
        ScaleMode scaleMode,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        ThrowIfDisposed();
        var srcRect = sourceClip?.ToRect();
        var dstRect = destinationClip?.ToRect();
        Sdl.Rect srcRectVal = srcRect ?? default;
        Sdl.Rect dstRectVal = dstRect ?? default;
        if (
            !Sdl.StretchSurface(
                Handle,
                srcRect.HasValue ? &srcRectVal : null,
                destination.Handle,
                dstRect.HasValue ? &dstRectVal : null,
                scaleMode
            )
        )
        {
            throw new InvalidOperationException($"Failed to stretch surface: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to stretch this surface to a destination surface.
    /// </summary>
    /// <param name="destination">The surface to draw onto.</param>
    /// <param name="scaleMode">The scaling mode to use.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <param name="sourceClip">The source rectangle to stretch, or <see langword="null"/> for the whole source surface.</param>
    /// <param name="destinationClip">The destination rectangle, or <see langword="null"/> for the whole destination surface.</param>
    /// <returns><see langword="true"/> if stretching succeeds; otherwise, <see langword="false"/>.</returns>
    public bool TryStretch(
        Surface destination,
        ScaleMode scaleMode,
        out string? error,
        Rectangle? sourceClip = null,
        Rectangle? destinationClip = null
    )
    {
        try
        {
            Stretch(destination, scaleMode, sourceClip, destinationClip);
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
    /// Maps an RGB color to a pixel value in this surface's pixel format.
    /// </summary>
    /// <param name="color">The RGB color to map.</param>
    /// <returns>The pixel value corresponding to <paramref name="color"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    public PixelValue MapRgb(Color color)
    {
        ThrowIfDisposed();
        return Sdl.MapSurfaceRgb(Handle, color.R, color.G, color.B);
    }

    /// <summary>
    /// Maps an RGBA color to a pixel value in this surface's pixel format.
    /// </summary>
    /// <param name="color">The RGBA color to map.</param>
    /// <returns>The pixel value corresponding to <paramref name="color"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    public PixelValue MapRgba(Color color)
    {
        ThrowIfDisposed();
        return Sdl.MapSurfaceRgba(Handle, color.R, color.G, color.B, color.A);
    }

    /// <summary>
    /// Reads a pixel from the specified position on the surface.
    /// </summary>
    /// <param name="position">The pixel coordinates to read.</param>
    /// <returns>The color of the pixel at <paramref name="position"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the pixel cannot be read.</exception>
    public Color ReadPixel(Point position)
    {
        ThrowIfDisposed();
        return !Sdl.ReadSurfacePixel(
            Handle,
            position.X,
            position.Y,
            out byte r,
            out byte g,
            out byte b,
            out byte a
        )
            ? throw new InvalidOperationException(
                $"Failed to read surface pixel: {Sdl.GetError()}."
            )
            : Color.FromArgb(a, r, g, b);
    }

    /// <summary>
    /// Attempts to read a pixel from the specified position on the surface.
    /// </summary>
    /// <param name="position">The pixel coordinates to read.</param>
    /// <param name="color">Receives the pixel color if the operation succeeds; otherwise, the default color.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the pixel is read; otherwise, <see langword="false"/>.</returns>
    public bool TryReadPixel(Point position, out Color color, out string? error)
    {
        try
        {
            color = ReadPixel(position);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            color = default;
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Writes a color to the pixel at the specified position on the surface.
    /// </summary>
    /// <param name="position">The pixel coordinates to write.</param>
    /// <param name="color">The color to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the surface has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the pixel cannot be written.</exception>
    public void WritePixel(Point position, Color color)
    {
        ThrowIfDisposed();
        if (
            !Sdl.WriteSurfacePixel(
                Handle,
                position.X,
                position.Y,
                color.R,
                color.G,
                color.B,
                color.A
            )
        )
        {
            throw new InvalidOperationException(
                $"Failed to write surface pixel: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Attempts to write a color to the pixel at the specified position on the surface.
    /// </summary>
    /// <param name="position">The pixel coordinates to write.</param>
    /// <param name="color">The color to write.</param>
    /// <param name="error">Receives the error message on failure; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the pixel is written; otherwise, <see langword="false"/>.</returns>
    public bool TryWritePixel(Point position, Color color, out string? error)
    {
        try
        {
            WritePixel(position, color);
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
