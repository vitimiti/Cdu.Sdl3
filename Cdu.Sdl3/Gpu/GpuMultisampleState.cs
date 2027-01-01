namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the multisample state for a GPU pipeline.
/// </summary>
/// <param name="SampleCount">The number of samples per pixel.</param>
/// <param name="SampleMask">The sample mask for multisampling.</param>
/// <param name="EnableMask">Indicates whether sample masking is enabled.</param>
/// <param name="EnableAlphaToCoverage">Indicates whether alpha-to-coverage is enabled.</param>
public readonly record struct GpuMultisampleState(
    GpuSampleCount SampleCount,
    uint SampleMask = 0,
    bool EnableMask = false,
    bool EnableAlphaToCoverage = false
);
