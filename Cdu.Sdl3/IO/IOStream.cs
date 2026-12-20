using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.IO;

/// <summary>
/// Represents an IO stream compatible with SDL.
/// </summary>
public sealed unsafe class IOStream : Stream
{
    private readonly GCHandle _streamHandle;

    private MemoryHandle _memoryHandle;
    private bool _disposed;

    internal Sdl.IOStream* Handle { get; }

    private IOStream(Sdl.IOStream* context)
    {
        Handle = context;
    }

    private IOStream(Sdl.IOStream* context, GCHandle streamHandle)
    {
        Handle = context;
        _streamHandle = streamHandle;
    }

    private IOStream(Sdl.IOStream* context, MemoryHandle memoryHandle)
    {
        Handle = context;
        _memoryHandle = memoryHandle;
    }

    /// <summary>
    /// Gets a value indicating whether the stream can be read.
    /// </summary>
    public override bool CanRead =>
        Handle is not null && !_disposed && Sdl.GetIOStatus(Handle) is not Sdl.IOStatus.WriteOnly;

    /// <summary>
    /// Gets a value indicating whether the stream can be sought.
    /// </summary>
    public override bool CanSeek => Handle is not null && !_disposed;

    /// <summary>
    /// Gets a value indicating whether the stream can be written to.
    /// </summary>
    public override bool CanWrite =>
        Handle is not null && !_disposed && Sdl.GetIOStatus(Handle) is not Sdl.IOStatus.ReadOnly;

    /// <summary>
    /// Gets the length of the stream.
    /// </summary>
    public override long Length
    {
        get
        {
            ThrowIfDisposed();
            var result = Sdl.GetIOSize(Handle);
            return result < 0
                ? throw new InvalidOperationException(
                    $"Unable to get the size of the stream: {Sdl.GetError()}."
                )
                : result;
        }
    }

    /// <summary>
    /// Gets or sets the current position within the stream.
    /// </summary>
    public override long Position
    {
        get => Tell();
        set => Seek(value, SeekOrigin.Begin);
    }

    /// <summary>
    /// Creates an IO stream from a file.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="access">The file access mode.</param>
    /// <param name="mode">The file mode.</param>
    /// <param name="binaryMode">Indicates whether to open the file in binary mode.</param>
    /// <returns>An IO stream representing the file.</returns>
    /// <exception cref="ArgumentException">Thrown if the path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be opened.</exception>
    public static IOStream FromFile(
        string path,
        FileAccess access,
        FileMode mode,
        bool binaryMode = false
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var fmode = ConstructFOpenMode(access, mode, binaryMode);
        var pathPtr = (byte*)Marshal.StringToCoTaskMemUTF8(path);
        var fmodePtr = (byte*)Marshal.StringToCoTaskMemUTF8(fmode);
        try
        {
            var context = Sdl.IOFromFile(pathPtr, fmodePtr);
            return context is null
                ? throw new InvalidOperationException(
                    $"Unable to open the file in path '{path}' with access '{access}' and mode '{mode}': {Sdl.GetError()}."
                )
                : new IOStream(context);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)fmodePtr);
            Marshal.FreeCoTaskMem((nint)pathPtr);
        }
    }

    /// <summary>
    /// Creates an IO stream from a memory block.
    /// </summary>
    /// <param name="memory">The memory block.</param>
    /// <returns>An IO stream representing the memory block.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the memory stream cannot be created.</exception>
    public static IOStream FromMemory<T>(Memory<T> memory)
    {
        var memoryHandle = memory.Pin();
        var context = Sdl.IOFromMem(
            memoryHandle.Pointer,
            (nuint)(memory.Length * Marshal.SizeOf<T>())
        );

        return context is null
            ? throw new InvalidOperationException(
                $"Unable to create {nameof(IOStream)} from memory: {Sdl.GetError()}."
            )
            : new IOStream(context, memoryHandle);
    }

    /// <summary>
    /// Creates an IO stream from a read-only memory block.
    /// </summary>
    /// <param name="memory">The read-only memory block.</param>
    /// <returns>An IO stream representing the read-only memory block.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the memory stream cannot be created.</exception>
    public static IOStream FromMemory<T>(ReadOnlyMemory<T> memory)
    {
        var memoryHandle = memory.Pin();
        var context = Sdl.IOFromMem(
            memoryHandle.Pointer,
            (nuint)(memory.Length * Marshal.SizeOf<T>())
        );

        return context is null
            ? throw new InvalidOperationException(
                $"Unable to create {nameof(IOStream)} from memory: {Sdl.GetError()}."
            )
            : new IOStream(context, memoryHandle);
    }

    /// <summary>
    /// Creates an IO stream from dynamic memory.
    /// </summary>
    /// <returns>An IO stream representing the dynamic memory.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the dynamic memory stream cannot be created.</exception>
    public static IOStream FromDynamicMemory()
    {
        var context = Sdl.IOFromDynamicMem();
        return context is null
            ? throw new InvalidOperationException(
                $"Unable to create {nameof(IOStream)} from dynamic memory: {Sdl.GetError()}."
            )
            : new IOStream(context);
    }

    /// <summary>
    /// Creates an IO stream from a .NET stream.
    /// </summary>
    /// <param name="stream">The .NET stream.</param>
    /// <returns>An IO stream representing the .NET stream.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the stream is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the IO stream cannot be created from the .NET stream.</exception>
    public static IOStream FromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var streamHandle = GCHandle.Alloc(stream);
        Sdl.IOStreamInterface iface = default;
        Sdl.InitInterface(&iface);
        iface.Size = &IFaceSizeHandler;
        iface.Seek = &IFaceSeekHandler;
        iface.Read = &IFaceReadHandler;
        iface.Write = &IFaceWriteHandler;
        iface.Flush = &IFaceFlushHandler;
        iface.Close = &IFaceCloseHandler;

        var context = Sdl.OpenIO(&iface, (void*)GCHandle.ToIntPtr(streamHandle));
        return context is null
            ? throw new InvalidOperationException(
                $"Unable to create {nameof(IOStream)} from stream: {Sdl.GetError()}."
            )
            : new IOStream(context, streamHandle);
    }

    /// <summary>
    /// Loads the contents of a file into a byte array.
    /// </summary>
    /// <param name="file">The path to the file.</param>
    /// <returns>A byte array containing the file's contents.</returns>
    /// <exception cref="ArgumentException">Thrown if the file path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be loaded.</exception>
    public static byte[] LoadFile(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        var filePtr = (byte*)Marshal.StringToCoTaskMemUTF8(file);
        try
        {
            var data = Sdl.LoadFile(filePtr, out var datasize);
            if (data is null)
            {
                throw new InvalidOperationException(
                    $"Unable to load the file '{file}': {Sdl.GetError()}."
                );
            }

            try
            {
                var result = new byte[datasize];
                Marshal.Copy((nint)data, result, 0, (int)datasize);
                return result;
            }
            finally
            {
                Sdl.Free(data);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)filePtr);
        }
    }

    /// <summary>
    /// Saves a byte array to a file.
    /// </summary>
    /// <param name="file">The path to the file.</param>
    /// <param name="data">The data to save.</param>
    /// <exception cref="ArgumentException">Thrown if the file path is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be saved.</exception>
    public static void SaveFile(string file, ReadOnlySpan<byte> data)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        var filePtr = (byte*)Marshal.StringToCoTaskMemUTF8(file);
        try
        {
            fixed (byte* dataPtr = data)
            {
                if (!Sdl.SaveFile(filePtr, dataPtr, (nuint)data.Length))
                {
                    throw new InvalidOperationException(
                        $"Unable to save the file '{file}': {Sdl.GetError()}."
                    );
                }
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)filePtr);
        }
    }

    /// <summary>
    /// Flushes the stream, ensuring all buffered data is written.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be flushed.</exception>
    public override void Flush()
    {
        ThrowIfDisposed();
        if (!Sdl.FlushIO(Handle))
        {
            throw new InvalidOperationException($"Unable to flush the stream: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Reads data from the stream into the specified buffer.
    /// </summary>
    /// <param name="buffer">The buffer to read data into.</param>
    /// <param name="offset">The zero-based byte offset in the buffer at which to begin storing data.</param>
    /// <param name="count">The maximum number of bytes to read.</param>
    /// <returns>The number of bytes read.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be read.</exception>
    public override int Read(byte[] buffer, int offset, int count) =>
        Read(buffer.AsSpan(offset, count));

    /// <summary>
    /// Reads data from the stream into the specified span.
    /// </summary>
    /// <param name="buffer">The span to read data into.</param>
    /// <returns>The number of bytes read.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be read.</exception>
    public override int Read(Span<byte> buffer)
    {
        ThrowIfDisposed();
        fixed (byte* bufferPtr = buffer)
        {
            var result = Sdl.ReadIO(Handle, bufferPtr, (nuint)buffer.Length);
            var status = Sdl.GetIOStatus(Handle);
            return result == 0 && status is not Sdl.IOStatus.Eof
                ? throw new InvalidOperationException(
                    $"Unable to read from the stream: {Sdl.GetError()}."
                )
                : (int)result;
        }
    }

    /// <summary>
    /// Seeks to the specified position in the stream.
    /// </summary>
    /// <param name="offset">The offset to seek to.</param>
    /// <param name="origin">The reference point for the offset.</param>
    /// <returns>The new position in the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be seeked.</exception>
    public override long Seek(long offset, SeekOrigin origin)
    {
        ThrowIfDisposed();
        var result = Sdl.SeekIO(
            Handle,
            offset,
            origin switch
            {
                SeekOrigin.Begin => Sdl.IOWhence.Set,
                SeekOrigin.Current => Sdl.IOWhence.Cur,
                SeekOrigin.End => Sdl.IOWhence.End,
                _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, null),
            }
        );

        return result < 0
            ? throw new InvalidOperationException(
                $"Unable to seek in the stream: {Sdl.GetError()}."
            )
            : result;
    }

    /// <summary>
    /// Gets the current position in the stream.
    /// </summary>
    /// <returns>The current position in the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the position cannot be determined.</exception>
    public long Tell()
    {
        ThrowIfDisposed();
        var result = Sdl.TellIO(Handle);
        return result < 0
            ? throw new InvalidOperationException(
                $"Unable to tell the position in the stream: {Sdl.GetError()}."
            )
            : result;
    }

    /// <summary>
    /// Sets the length of the stream.
    /// </summary>
    /// <param name="value">The desired length of the stream.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="NotSupportedException">Thrown as setting the length is not supported.</exception>
    /// <remarks>
    /// This stream does not support setting the length, and attempting to do so will always throw a <see cref="NotSupportedException"/>.
    /// </remarks>
    public override void SetLength(long value)
    {
        ThrowIfDisposed();
        throw new NotSupportedException();
    }

    /// <summary>
    /// Writes data to the stream from the specified buffer.
    /// </summary>
    /// <param name="buffer">The buffer containing data to write.</param>
    /// <param name="offset">The zero-based byte offset in the buffer at which to begin writing data.</param>
    /// <param name="count">The number of bytes to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be written to.</exception>
    public override void Write(byte[] buffer, int offset, int count) =>
        Write(buffer.AsSpan(offset, count));

    /// <summary>
    /// Writes data to the stream from the specified span.
    /// </summary>
    /// <param name="buffer">The span containing data to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be written to.</exception>
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        ThrowIfDisposed();
        fixed (byte* bufferPtr = buffer)
        {
            var result = (int)Sdl.WriteIO(Handle, bufferPtr, (nuint)buffer.Length);
            if (result < buffer.Length)
            {
                throw new InvalidOperationException(
                    $"Unable to write to the stream: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Writes a string message to the stream.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <exception cref="ArgumentNullException">Thrown if the message is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the message cannot be written to the stream.</exception>
    public void Write(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ThrowIfDisposed();
        ReadOnlySpan<byte> fmt = "%s\0"u8;
        var messageBytes = Encoding.UTF8.GetBytes(message);
        fixed (byte* messagePtr = messageBytes)
        fixed (byte* fmtPtr = fmt)
        {
            var result = (int)Sdl.IOprintf(Handle, fmtPtr, messagePtr);
            if (result < messageBytes.Length)
            {
                throw new InvalidOperationException(
                    $"Unable to write the message to the stream: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Closes the stream.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the stream cannot be closed.</exception>
    public override void Close()
    {
        ThrowIfDisposed();
        if (!Sdl.CloseIO(Handle))
        {
            throw new InvalidOperationException(
                $"Unable to close {nameof(IOStream)}: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Gets the properties of the stream.
    /// </summary>
    /// <returns>An <see cref="IOStreamPropertyGroup"/> representing the stream's properties.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the properties cannot be retrieved.</exception>
    public IOStreamPropertyGroup GetProperties()
    {
        ThrowIfDisposed();
        var id = Sdl.GetIOProperties(Handle);
        return id == 0
            ? throw new InvalidOperationException(
                $"Unable to get the {nameof(IOStream)} properties: {Sdl.GetError()}."
            )
            : new IOStreamPropertyGroup(id);
    }

    /// <summary>
    /// Loads the entire file from the stream into a byte array.
    /// </summary>
    /// <param name="closeIO">Indicates whether to close the stream after loading the file.</param>
    /// <returns>A byte array containing the file's contents.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be loaded from the stream.</exception>
    public byte[] LoadFile(bool closeIO = false)
    {
        ThrowIfDisposed();
        var data = Sdl.LoadFileIO(Handle, out var datasize, closeIO);
        if (data is null)
        {
            throw new InvalidOperationException(
                $"Unable to load the file from the stream: {Sdl.GetError()}."
            );
        }

        try
        {
            var result = new byte[datasize];
            Marshal.Copy((nint)data, result, 0, (int)datasize);
            return result;
        }
        finally
        {
            Sdl.Free(data);
        }
    }

    /// <summary>
    /// Saves the specified data to the stream as a file.
    /// </summary>
    /// <param name="data">The data to save.</param>
    /// <param name="closeIO">Indicates whether to close the stream after saving the file.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the file cannot be saved to the stream.</exception>
    public void SaveFile(ReadOnlySpan<byte> data, bool closeIO = false)
    {
        ThrowIfDisposed();
        fixed (byte* dataPtr = data)
        {
            if (!Sdl.SaveFileIO(Handle, dataPtr, (nuint)data.Length, closeIO))
            {
                throw new InvalidOperationException(
                    $"Unable to save the file to the stream: {Sdl.GetError()}."
                );
            }
        }
    }

    /// <summary>
    /// Reads a byte from the stream.
    /// </summary>
    /// <returns>The byte read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a byte cannot be read from the stream.</exception>
    public new byte ReadByte()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU8(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a byte from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a signed byte from the stream.
    /// </summary>
    /// <returns>The signed byte read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a signed byte cannot be read from the stream.</exception>
    public sbyte ReadSByte()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS8(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a signed byte from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 16-bit unsigned integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 16-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 16-bit unsigned integer cannot be read from the stream.</exception>
    public ushort ReadUInt16LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU16LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 16-bit unsigned integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 16-bit signed integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 16-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 16-bit signed integer cannot be read from the stream.</exception>
    public short ReadInt16LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS16LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 16-bit signed integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 16-bit unsigned integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 16-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 16-bit unsigned integer cannot be read from the stream.</exception>
    public ushort ReadUInt16BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU16BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 16-bit unsigned integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 16-bit signed integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 16-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 16-bit signed integer cannot be read from the stream.</exception>
    public short ReadInt16BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS16BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 16-bit signed integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 32-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 32-bit unsigned integer cannot be read from the stream.</exception>
    public uint ReadUInt32LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU32LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 32-bit unsigned integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 32-bit signed integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 32-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 32-bit signed integer cannot be read from the stream.</exception>
    public int ReadInt32LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS32LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 32-bit signed integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 32-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 32-bit unsigned integer cannot be read from the stream.</exception>
    public uint ReadUInt32BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU32BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 32-bit unsigned integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 32-bit signed integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 32-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 32-bit signed integer cannot be read from the stream.</exception>
    public int ReadInt32BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS32BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 32-bit signed integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 64-bit signed integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 64-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 64-bit signed integer cannot be read from the stream.</exception>
    public long ReadInt64LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS64LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 64-bit signed integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 64-bit signed integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 64-bit signed integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 64-bit signed integer cannot be read from the stream.</exception>
    public long ReadInt64BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadS64BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 64-bit signed integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 64-bit unsigned integer (little-endian) from the stream.
    /// </summary>
    /// <returns>The 64-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 64-bit unsigned integer cannot be read from the stream.</exception>
    public ulong ReadUInt64LittleEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU64LE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 64-bit unsigned integer (little-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Reads a 64-bit unsigned integer (big-endian) from the stream.
    /// </summary>
    /// <returns>The 64-bit unsigned integer read from the stream.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a 64-bit unsigned integer cannot be read from the stream.</exception>
    public ulong ReadUInt64BigEndian()
    {
        ThrowIfDisposed();
        return !Sdl.ReadU64BE(Handle, out var value)
            ? throw new InvalidOperationException(
                $"Unable to read a 64-bit unsigned integer (big-endian) from the stream: {Sdl.GetError()}."
            )
            : value;
    }

    /// <summary>
    /// Writes a byte to the stream.
    /// </summary>
    /// <param name="value">The byte value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the byte cannot be written to the stream.</exception>
    public override void WriteByte(byte value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU8(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a byte to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a signed byte to the stream.
    /// </summary>
    /// <param name="value">The signed byte value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the signed byte cannot be written to the stream.</exception>
    public void WriteSByte(sbyte value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS8(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a signed byte to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 16-bit unsigned integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 16-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 16-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt16LittleEndian(ushort value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU16LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 16-bit unsigned integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 16-bit signed integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 16-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 16-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt16LittleEndian(short value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS16LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 16-bit signed integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 16-bit unsigned integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 16-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 16-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt16BigEndian(ushort value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU16BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 16-bit unsigned integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 16-bit signed integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 16-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 16-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt16BigEndian(short value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS16BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 16-bit signed integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 32-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 32-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt32LittleEndian(uint value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU32LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 32-bit unsigned integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 32-bit signed integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 32-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 32-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt32LittleEndian(int value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS32LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 32-bit signed integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 32-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 32-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt32BigEndian(uint value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU32BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 32-bit unsigned integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 32-bit signed integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 32-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 32-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt32BigEndian(int value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS32BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 32-bit signed integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 64-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 64-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt64LittleEndian(ulong value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU64LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 64-bit unsigned integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 64-bit signed integer (little-endian) to the stream.
    /// </summary>
    /// <param name="value">The 64-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 64-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt64LittleEndian(long value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS64LE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 64-bit signed integer (little-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 64-bit unsigned integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 64-bit unsigned integer cannot be written to the stream.</exception>
    public void WriteUInt64BigEndian(ulong value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteU64BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 64-bit unsigned integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Writes a 64-bit signed integer (big-endian) to the stream.
    /// </summary>
    /// <param name="value">The 64-bit signed integer value to write.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the stream has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the 64-bit signed integer cannot be written to the stream.</exception>
    public void WriteInt64BigEndian(long value)
    {
        ThrowIfDisposed();
        if (!Sdl.WriteS64BE(Handle, value))
        {
            throw new InvalidOperationException(
                $"Unable to write a 64-bit signed integer (big-endian) to the stream: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Loads a surface from the stream.
    /// </summary>
    /// <param name="closeIO">Indicates whether to close the underlying IO stream after loading the surface.</param>
    /// <returns>The loaded surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the surface cannot be loaded from the stream.</exception>
    public Surface LoadSurface(bool closeIO = false)
    {
        var handle = Sdl.LoadSurfaceIO(Handle, closeIO);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to load surface from stream: {Sdl.GetError()}."
            )
            : new Surface(handle);
    }

    /// <summary>
    /// Loads a BMP image from the stream.
    /// </summary>
    /// <param name="closeIO">Indicates whether to close the underlying IO stream after loading the BMP image.</param>
    /// <returns>The loaded BMP image as a surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the BMP image cannot be loaded from the stream.</exception>
    public Surface LoadBmp(bool closeIO = false)
    {
        var handle = Sdl.LoadBmpIO(Handle, closeIO);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to load BMP from stream: {Sdl.GetError()}."
            )
            : new Surface(handle);
    }

    /// <summary>
    /// Loads a PNG image from the stream.
    /// </summary>
    /// <param name="closeIO">Indicates whether to close the underlying IO stream after loading the PNG image.</param>
    /// <returns>The loaded PNG image as a surface.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the PNG image cannot be loaded from the stream.</exception>
    public Surface LoadPng(bool closeIO = false)
    {
        var handle = Sdl.LoadPngIO(Handle, closeIO);
        return handle is null
            ? throw new InvalidOperationException(
                $"Failed to load PNG from stream: {Sdl.GetError()}."
            )
            : new Surface(handle);
    }

    /// <inheritdoc cref="Stream.Dispose(bool)"/>
    protected override void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            // no-op
        }

        _disposed = true;
        if (_streamHandle.IsAllocated)
        {
            _streamHandle.Free();
        }

        _memoryHandle.Dispose();
        Close();
    }

    private static string ConstructFOpenMode(FileAccess access, FileMode mode, bool binaryMode)
    {
        string result = (mode, access) switch
        {
            (FileMode.Open, FileAccess.Read) => "r",
            (FileMode.Create, FileAccess.Write) => "w",
            (FileMode.CreateNew, FileAccess.Write) => "wx",
            (FileMode.Append, FileAccess.Write) => "a",
            (FileMode.Open, FileAccess.ReadWrite) => "r+",
            (FileMode.Create, FileAccess.ReadWrite) => "w+",
            (FileMode.CreateNew, FileAccess.ReadWrite) => "w+x",
            (FileMode.Append, FileAccess.ReadWrite) => "a+",
            _ => throw new ArgumentException(
                $"Invalid combination of file mode '{mode}' and file access '{access}'."
            ),
        };

        return binaryMode ? result.Insert(1, "b") : result;
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static long IFaceSizeHandler(void* userdata)
    {
        if (userdata is null)
        {
            return -1;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        try
        {
            return handle.Target is not Stream stream ? -1 : stream.Length;
        }
        catch
        {
            return -1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static long IFaceSeekHandler(void* userdata, long offset, Sdl.IOWhence whence)
    {
        if (userdata is null)
        {
            return -1;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Stream stream)
        {
            return -1;
        }

        try
        {
            return stream.Seek(
                offset,
                whence switch
                {
                    Sdl.IOWhence.Set => SeekOrigin.Begin,
                    Sdl.IOWhence.Cur => SeekOrigin.Current,
                    Sdl.IOWhence.End => SeekOrigin.End,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(whence),
                        $"Invalid IOWhence value: {whence}"
                    ),
                }
            );
        }
        catch
        {
            return -1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nuint IFaceReadHandler(
        void* userdata,
        void* ptr,
        nuint size,
        Sdl.IOStatus* status
    )
    {
        if (userdata is null)
        {
            return 0;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Stream stream)
        {
            return 0;
        }

        var buffer = new Span<byte>(ptr, (int)size);
        try
        {
            *status = Sdl.IOStatus.Ready;
            return (nuint)stream.Read(buffer);
        }
        catch
        {
            *status = Sdl.IOStatus.Error;
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nuint IFaceWriteHandler(
        void* userdata,
        void* ptr,
        nuint size,
        Sdl.IOStatus* status
    )
    {
        if (userdata is null)
        {
            return 0;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Stream stream)
        {
            return 0;
        }

        var buffer = new ReadOnlySpan<byte>(ptr, (int)size);
        try
        {
            *status = Sdl.IOStatus.Ready;
            stream.Write(buffer);
            return size;
        }
        catch
        {
            *status = Sdl.IOStatus.Error;
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte IFaceFlushHandler(void* userdata, Sdl.IOStatus* status)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Stream stream)
        {
            return 0; // false
        }

        try
        {
            *status = Sdl.IOStatus.Ready;
            stream.Flush();
            return 1; // true
        }
        catch
        {
            *status = Sdl.IOStatus.Error;
            return 0; // false
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static sbyte IFaceCloseHandler(void* userdata)
    {
        if (userdata is null)
        {
            return 0; // false
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Stream stream)
        {
            return 0; // false
        }

        try
        {
            stream.Dispose();
            if (handle.IsAllocated)
            {
                handle.Free();
            }

            return 1; // true
        }
        catch
        {
            return 0; // false
        }
    }
}
