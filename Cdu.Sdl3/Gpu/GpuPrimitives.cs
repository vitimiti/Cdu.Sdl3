namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the primitive parameters for a GPU draw call.
/// </summary>
/// <param name="VerticesCount">The number of vertices to draw.</param>
/// <param name="InstancesCount">The number of instances to draw.</param>
/// <param name="FirstVertex">The index of the first vertex to draw.</param>
/// <param name="FirstInstance">The index of the first instance to draw.</param>
public readonly record struct GpuPrimitives(
    uint VerticesCount,
    uint InstancesCount,
    uint FirstVertex,
    uint FirstInstance
);
