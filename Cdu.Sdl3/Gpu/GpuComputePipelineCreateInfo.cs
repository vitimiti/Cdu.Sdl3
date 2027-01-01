using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU compute pipeline.
/// </summary>
/// <param name="Code">The shader code for the compute pipeline.</param>
/// <param name="EntryPoint">The entry point function name in the shader code.</param>
/// <param name="Format">The shader format.</param>
/// <param name="SamplersCount">The number of samplers used by the pipeline.</param>
/// <param name="ReadOnlyStorageTexturesCount">The number of read-only storage textures used by the pipeline.</param>
/// <param name="ReadWriteStorageTexturesCount">The number of read-write storage textures used by the pipeline.</param>
/// <param name="ReadWriteStorageBuffersCount">The number of read-write storage buffers used by the pipeline.</param>
/// <param name="UniformBuffersCount">The number of uniform buffers used by the pipeline.</param>
/// <param name="ThreadCount">The number of threads per workgroup in each dimension.</param>
/// <param name="Properties">Optional properties for the compute pipeline.</param>
public readonly record struct GpuComputePipelineCreateInfo(
    IReadOnlyCollection<byte> Code,
    string EntryPoint,
    GpuShaderFormats Format,
    uint SamplersCount = 0,
    uint ReadOnlyStorageTexturesCount = 0,
    uint ReadWriteStorageTexturesCount = 0,
    uint ReadWriteStorageBuffersCount = 0,
    uint UniformBuffersCount = 0,
    (uint X, uint Y, uint Z) ThreadCount = default,
    GpuComputePipelinePropertyGroup? Properties = null
);
