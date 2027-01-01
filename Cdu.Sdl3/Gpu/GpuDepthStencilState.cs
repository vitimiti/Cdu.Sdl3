namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the depth-stencil state configuration for GPU rendering.
/// </summary>
/// <param name="CompareOperation">The comparison operation for depth testing.</param>
/// <param name="BackStencilState">The stencil operation state for the back face.</param>
/// <param name="FrontStencilState">The stencil operation state for the front face.</param>
/// <param name="CompareMask">The comparison mask for stencil testing.</param>
/// <param name="WriteMask">The write mask for stencil testing.</param>
/// <param name="EnableDepthTest">Indicates whether depth testing is enabled.</param>
/// <param name="EnableDepthWrite">Indicates whether depth writing is enabled.</param>
/// <param name="EnableStencilTest">Indicates whether stencil testing is enabled.</param>
public readonly record struct GpuDepthStencilState(
    GpuCompareOperation CompareOperation,
    GpuStencilOperationState BackStencilState,
    GpuStencilOperationState FrontStencilState,
    byte CompareMask = 0,
    byte WriteMask = 0,
    bool EnableDepthTest = false,
    bool EnableDepthWrite = false,
    bool EnableStencilTest = false
);
