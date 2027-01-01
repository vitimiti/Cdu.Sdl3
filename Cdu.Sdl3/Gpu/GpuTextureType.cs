namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the type of a GPU texture.
/// </summary>
public enum GpuTextureType
{
    /// <summary>
    /// 2D texture.
    /// </summary>
    Type2D,

    /// <summary>
    /// 2D texture array.
    /// </summary>
    Type2DArray,

    /// <summary>
    /// 3D texture.
    /// </summary>
    Type3D,

    /// <summary>
    /// Cube texture.
    /// </summary>
    Cube,

    /// <summary>
    /// Cube texture array.
    /// </summary>
    CubeArray,
}
