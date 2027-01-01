using System.Drawing;
using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the information required to create a GPU texture.
/// </summary>
/// <param name="Type">The type of the GPU texture.</param>
/// <param name="Format">The format of the GPU texture.</param>
/// <param name="Usage">The usage options for the GPU texture.</param>
/// <param name="Size">The size of the GPU texture.</param>
/// <param name="LayerCountOrDepth">The number of layers or the depth of the GPU texture.</param>
/// <param name="LevelsCount">The number of mip levels for the GPU texture.</param>
/// <param name="SampleCount">The sample count for the GPU texture.</param>
/// <param name="Properties">Optional properties for the GPU texture.</param>
public readonly record struct GpuTextureCreateInfo(
    GpuTextureType Type,
    GpuTextureFormat Format,
    GpuTextureUsageOptions Usage,
    Size Size,
    uint LayerCountOrDepth,
    uint LevelsCount,
    GpuSampleCount SampleCount,
    GpuTexturePropertyGroup? Properties = null
);
