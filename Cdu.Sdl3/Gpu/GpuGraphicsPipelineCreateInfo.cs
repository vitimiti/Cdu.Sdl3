using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the creation information for a GPU graphics pipeline.
/// </summary>
/// <param name="VertexShader">The vertex shader for the graphics pipeline.</param>
/// <param name="FragmentShader">The fragment shader for the graphics pipeline.</param>
/// <param name="VertexInputState">The vertex input state for the graphics pipeline.</param>
/// <param name="PrimitiveType">The primitive type for the graphics pipeline.</param>
/// <param name="RasterizerState">The rasterizer state for the graphics pipeline.</param>
/// <param name="MultisampleState">The multisample state for the graphics pipeline.</param>
/// <param name="DepthStencilState">The depth-stencil state for the graphics pipeline.</param>
/// <param name="TargetInfo">The target information for the graphics pipeline.</param>
/// <param name="Properties">Optional property group for the graphics pipeline.</param>
public record GpuGraphicsPipelineCreateInfo(
    GpuShader VertexShader,
    GpuShader FragmentShader,
    GpuVertexInputState VertexInputState,
    GpuPrimitiveType PrimitiveType,
    GpuRasterizerState RasterizerState,
    GpuMultisampleState MultisampleState,
    GpuDepthStencilState DepthStencilState,
    GpuGraphicsPipelineTargetInfo TargetInfo,
    GpuGraphicsPipelinePropertyGroup? Properties = null
);
