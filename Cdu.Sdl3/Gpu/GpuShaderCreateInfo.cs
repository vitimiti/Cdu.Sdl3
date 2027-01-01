using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU shader.
/// </summary>
/// <param name="Code">The shader code as a collection of bytes.</param>
/// <param name="EntryPoint">The entry point function name for the shader.</param>
/// <param name="Format">The format of the shader.</param>
/// <param name="Stage">The stage of the shader (vertex, fragment, etc.).</param>
/// <param name="SamplersCount">The number of samplers used by the shader.</param>
/// <param name="StorageTexturesCount">The number of storage textures used by the shader.</param>
/// <param name="StorageBuffersCount">The number of storage buffers used by the shader.</param>
/// <param name="UniformBuffersCount">The number of uniform buffers used by the shader.</param>
/// <param name="Properties">Additional shader properties.</param>
public readonly record struct GpuShaderCreateInfo(
    IReadOnlyCollection<byte> Code,
    string EntryPoint,
    GpuShaderFormats Format,
    GpuShaderStage Stage,
    uint SamplersCount = 0,
    uint StorageTexturesCount = 0,
    uint StorageBuffersCount = 0,
    uint UniformBuffersCount = 0,
    GpuShaderPropertyGroup? Properties = null
);
