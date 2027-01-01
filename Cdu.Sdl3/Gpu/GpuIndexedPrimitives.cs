namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents indexed primitives for GPU rendering.
/// </summary>
/// <param name="IndicesCount">The number of indices in the indexed primitives.</param>
/// <param name="InstancesCount">The number of instances for the indexed primitives.</param>
/// <param name="FirstIndex">The first index to use from the index buffer.</param>
/// <param name="VertexOffset">The vertex offset to apply to the indices.</param>
/// <param name="FirstInstance">The first instance to use for instanced rendering.</param>
public readonly record struct GpuIndexedPrimitives(
    uint IndicesCount,
    uint InstancesCount,
    uint FirstIndex,
    int VertexOffset,
    uint FirstInstance
);
