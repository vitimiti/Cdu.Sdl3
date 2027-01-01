namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the type of primitive for a GPU draw call.
/// </summary>
public enum GpuPrimitiveType
{
    /// <summary>
    /// A list of triangles.
    /// </summary>
    TriangleList,

    /// <summary>
    /// A strip of triangles.
    /// </summary>
    TriangleStrip,

    /// <summary>
    /// A list of lines.
    /// </summary>
    LineList,

    /// <summary>
    /// A strip of lines.
    /// </summary>
    LineStrip,

    /// <summary>
    /// A list of points.
    /// </summary>
    PointList,
}
