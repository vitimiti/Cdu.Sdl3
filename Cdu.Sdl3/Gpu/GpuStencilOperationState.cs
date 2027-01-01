namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the state of stencil operations for a GPU.
/// </summary>
/// <param name="FailOperation">The stencil operation to perform when the stencil test fails.</param>
/// <param name="PassOperation">The stencil operation to perform when the stencil test passes.</param>
/// <param name="DepthFailOperation">The stencil operation to perform when the depth test fails.</param>
/// <param name="CompareOperation">The comparison operation for the stencil test.</param>
public readonly record struct GpuStencilOperationState(
    GpuStencilOperation FailOperation,
    GpuStencilOperation PassOperation,
    GpuStencilOperation DepthFailOperation,
    GpuCompareOperation CompareOperation
);
