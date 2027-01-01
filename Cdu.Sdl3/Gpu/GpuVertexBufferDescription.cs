namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the description of a GPU vertex buffer.
/// </summary>
/// <param name="Slot">The slot of the vertex buffer.</param>
/// <param name="Pitch">The pitch (stride) of the vertex buffer.</param>
/// <param name="InputRate">The input rate of the vertex buffer.</param>
/// <param name="InstanceStepRate">The instance step rate of the vertex buffer.</param>
public readonly record struct GpuVertexBufferDescription(
    uint Slot,
    uint Pitch,
    GpuVertexInputRate InputRate,
    uint InstanceStepRate
);
