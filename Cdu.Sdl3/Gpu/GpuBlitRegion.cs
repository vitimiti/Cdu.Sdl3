using System.Drawing;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a region of a GPU texture used in a blit operation.
/// </summary>
/// <param name="Texture">The GPU texture associated with this region.</param>
/// <param name="MipLevel">The mip level of the texture.</param>
/// <param name="LayerOrDepthPlane">The layer or depth plane of the texture.</param>
/// <param name="Position">The position of the region within the texture.</param>
/// <param name="Size">The size of the region.</param>
public record GpuBlitRegion(
    GpuTexture Texture,
    uint MipLevel,
    uint LayerOrDepthPlane,
    Point Position,
    Size Size
);
