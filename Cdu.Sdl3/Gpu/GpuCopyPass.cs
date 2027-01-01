using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a GPU copy pass.
/// </summary>
public sealed unsafe class GpuCopyPass : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// Gets the handle to the native GPU copy pass.
    /// </summary>
    internal Sdl.GpuCopyPass* Handle { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GpuCopyPass"/> class.
    /// </summary>
    /// <param name="handle">The handle to the native GPU copy pass.</param>
    internal GpuCopyPass(Sdl.GpuCopyPass* handle) => Handle = handle;

    /// <summary>
    /// Disposes the GPU copy pass and releases its resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Sdl.EndGpuCopyPass(Handle);
    }

    /// <summary>
    /// Uploads data from a transfer buffer to a GPU texture.
    /// </summary>
    /// <param name="source">The source transfer buffer information.</param>
    /// <param name="destination">The destination texture region.</param>
    /// <param name="cycle">Indicates whether to cycle the operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void UploadToTexture(
        GpuTextureTransferInfo source,
        GpuTextureRegion destination,
        bool cycle
    )
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuTextureTransferInfo
        {
            TransferBuffer = source.TransferBuffer.Handle,
            Offset = source.Offset,
            PixelsPerRow = source.PixelsPerRow,
            RowsPerLayer = source.RowsPerLayer,
        };

        var nativeDestination = new Sdl.GpuTextureRegion
        {
            Texture = destination.Texture.Handle,
            MipLevel = destination.MipLevel,
            Layer = destination.Layer,
            X = (uint)destination.Position.X,
            Y = (uint)destination.Position.Y,
            Z = (uint)destination.Position.Z,
            W = (uint)destination.Size.Width,
            H = (uint)destination.Size.Height,
            D = destination.Depth,
        };

        Sdl.UploadToGpuTexture(Handle, in nativeSource, in nativeDestination, cycle);
    }

    /// <summary>
    /// Uploads data from a transfer buffer to a GPU buffer.
    /// </summary>
    /// <param name="source">The source transfer buffer location.</param>
    /// <param name="destination">The destination buffer region.</param>
    /// <param name="cycle">Indicates whether to cycle the operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void UploadToBuffer(
        GpuTransferBufferLocation source,
        GpuBufferRegion destination,
        bool cycle
    )
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuTransferBufferLocation
        {
            TransferBuffer = source.TransferBuffer.Handle,
            Offset = source.Offset,
        };

        var nativeDestination = new Sdl.GpuBufferRegion
        {
            Buffer = destination.Buffer.Handle,
            Offset = destination.Offset,
            Size = destination.Size,
        };

        Sdl.UploadToGpuBuffer(Handle, in nativeSource, in nativeDestination, cycle);
    }

    /// <summary>
    /// Copies data from one GPU texture region to another.
    /// </summary>
    /// <param name="source">The source texture region.</param>
    /// <param name="destination">The destination texture region.</param>
    /// <param name="size">The size of the region to copy.</param>
    /// <param name="depth">The depth of the region to copy.</param>
    /// <param name="cycle">Indicates whether to cycle the operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void CopyTextureToTexture(
        GpuTextureRegion source,
        GpuTextureRegion destination,
        Size size,
        uint depth,
        bool cycle
    )
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuTextureRegion
        {
            Texture = source.Texture.Handle,
            MipLevel = source.MipLevel,
            Layer = source.Layer,
            X = (uint)source.Position.X,
            Y = (uint)source.Position.Y,
            Z = (uint)source.Position.Z,
            W = (uint)source.Size.Width,
            H = (uint)source.Size.Height,
            D = source.Depth,
        };

        var nativeDestination = new Sdl.GpuTextureRegion
        {
            Texture = destination.Texture.Handle,
            MipLevel = destination.MipLevel,
            Layer = destination.Layer,
            X = (uint)destination.Position.X,
            Y = (uint)destination.Position.Y,
            Z = (uint)destination.Position.Z,
            W = (uint)destination.Size.Width,
            H = (uint)destination.Size.Height,
            D = destination.Depth,
        };

        Sdl.CopyGpuTextureToTexture(
            Handle,
            in nativeSource,
            in nativeDestination,
            (uint)size.Width,
            (uint)size.Height,
            depth,
            cycle
        );
    }

    /// <summary>
    /// Copies data from one GPU buffer region to another.
    /// </summary>
    /// <param name="source">The source buffer region.</param>
    /// <param name="destination">The destination buffer region.</param>
    /// <param name="size">The size of the region to copy.</param>
    /// <param name="cycle">Indicates whether to cycle the operation.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void CopyBufferToBuffer(
        GpuBufferRegion source,
        GpuBufferRegion destination,
        uint size,
        bool cycle
    )
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuBufferRegion
        {
            Buffer = source.Buffer.Handle,
            Offset = source.Offset,
            Size = source.Size,
        };

        var nativeDestination = new Sdl.GpuBufferRegion
        {
            Buffer = destination.Buffer.Handle,
            Offset = destination.Offset,
            Size = destination.Size,
        };

        Sdl.CopyGpuBufferToBuffer(Handle, in nativeSource, in nativeDestination, size, cycle);
    }

    /// <summary>
    /// Downloads data from a GPU texture region to a transfer buffer.
    /// </summary>
    /// <param name="source">The source texture region.</param>
    /// <param name="destination">The destination transfer buffer info.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void DownloadFromTexture(GpuTextureRegion source, ref GpuTextureTransferInfo destination)
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuTextureRegion
        {
            Texture = source.Texture.Handle,
            MipLevel = source.MipLevel,
            Layer = source.Layer,
            X = (uint)source.Position.X,
            Y = (uint)source.Position.Y,
            Z = (uint)source.Position.Z,
            W = (uint)source.Size.Width,
            H = (uint)source.Size.Height,
            D = source.Depth,
        };

        var nativeDestination = new Sdl.GpuTextureTransferInfo
        {
            TransferBuffer = destination.TransferBuffer.Handle,
            PixelsPerRow = destination.PixelsPerRow,
            RowsPerLayer = destination.RowsPerLayer,
            Offset = destination.Offset,
        };

        Sdl.DownloadFromGpuTexture(Handle, in nativeSource, ref nativeDestination);
        destination.TransferBuffer.Handle = nativeDestination.TransferBuffer;
        destination = destination with
        {
            PixelsPerRow = nativeDestination.PixelsPerRow,
            RowsPerLayer = nativeDestination.RowsPerLayer,
            Offset = nativeDestination.Offset,
        };
    }

    /// <summary>
    /// Downloads data from a GPU buffer region to a transfer buffer location.
    /// </summary>
    /// <param name="source">The source buffer region.</param>
    /// <param name="destination">The destination transfer buffer location.</param>
    /// <exception cref="ObjectDisposedException">Thrown if the GPU copy pass has already been disposed.</exception>
    public void DownloadFromBuffer(
        GpuBufferRegion source,
        ref GpuTransferBufferLocation destination
    )
    {
        ThrowIfDisposed();
        var nativeSource = new Sdl.GpuBufferRegion
        {
            Buffer = source.Buffer.Handle,
            Offset = source.Offset,
            Size = source.Size,
        };

        var nativeDestination = new Sdl.GpuTransferBufferLocation
        {
            TransferBuffer = destination.TransferBuffer.Handle,
            Offset = destination.Offset,
        };

        Sdl.DownloadFromGpuBuffer(Handle, in nativeSource, ref nativeDestination);
        destination.TransferBuffer.Handle = nativeDestination.TransferBuffer;
        destination = destination with { Offset = nativeDestination.Offset };
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
