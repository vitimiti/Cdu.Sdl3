namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the rate at which vertex input data is consumed.
/// </summary>
public enum GpuVertexInputRate
{
    /// <summary>
    /// The vertex input data is consumed per vertex.
    /// </summary>
    Vertex,

    /// <summary>
    /// The vertex input data is consumed per instance.
    /// </summary>
    Instance,
}
