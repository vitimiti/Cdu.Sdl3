using System.Drawing;
using System.Numerics;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a region of a GPU texture.
/// </summary>
/// <param name="Texture">The GPU texture.</param>
/// <param name="MipLevel">The mip level of the texture.</param>
/// <param name="Layer">The layer of the texture.</param>
/// <param name="Position">The position of the region within the texture.</param>
/// <param name="Size">The size of the region.</param>
/// <param name="Depth">The depth of the region.</param>
public record GpuTextureRegion(
    GpuTexture Texture,
    uint MipLevel,
    uint Layer,
    Vector3 Position,
    Size Size,
    uint Depth
);
