namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a read-write binding for a GPU storage texture.
/// </summary>
/// <param name="Texture">The GPU texture associated with this binding.</param>
/// <param name="MipLevel">The mip level of the texture.</param>
/// <param name="Layer">The layer of the texture.</param>
/// <param name="Cycle">Indicates whether the texture should be cycled.</param>
public record GpuStorageTextureReadWriteBinding(
    GpuTexture Texture,
    uint MipLevel,
    uint Layer,
    bool Cycle
);
