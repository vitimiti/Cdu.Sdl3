using System.Drawing;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents a viewport for a GPU pipeline.
/// </summary>
/// <param name="Dimensions">The dimensions of the viewport.</param>
/// <param name="Depth">The depth range of the viewport.</param>
public readonly record struct GpuViewport(
    Rectangle Dimensions,
    (float Minimum, float Maximum) Depth
);
