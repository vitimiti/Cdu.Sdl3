using System.Drawing;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the information required for a GPU blit operation.
/// </summary>
/// <param name="Source">The source region for the blit operation.</param>
/// <param name="Destination">The destination region for the blit operation.</param>
/// <param name="LoadOperation">The load operation to be performed.</param>
/// <param name="ClearColor">The clear color to use if the load operation requires it.</param>
/// <param name="FlipMode">The flip mode to apply during the blit operation.</param>
/// <param name="Filter">The filter to use for the blit operation.</param>
/// <param name="Cycle">Indicates whether the blit operation should cycle.</param>
public record GpuBlitInfo(
    GpuBlitRegion Source,
    GpuBlitRegion Destination,
    GpuLoadOperation LoadOperation,
    Color ClearColor,
    FlipMode FlipMode,
    GpuFilter Filter,
    bool Cycle
);
