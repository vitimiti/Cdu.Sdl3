namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the usage options for a GPU buffer.
/// </summary>
[Flags]
public enum GpuBufferUsageOptions : uint
{
    /// <summary>
    /// No usage specified.
    /// </summary>
    None = 0U,

    /// <summary>
    /// The buffer will be used as a vertex buffer.
    /// </summary>
    Vertex = 1U << 0,

    /// <summary>
    /// The buffer will be used as an index buffer.
    /// </summary>
    Index = 1U << 1,

    /// <summary>
    /// The buffer will be used for indirect drawing commands.
    /// </summary>
    Indirect = 1U << 2,

    /// <summary>
    /// The buffer will be used for graphics storage read operations.
    /// </summary>
    GraphicsStorageRead = 1U << 3,

    /// <summary>
    /// The buffer will be used for compute storage read operations.
    /// </summary>
    ComputeStorageRead = 1U << 4,

    /// <summary>
    /// The buffer will be used for compute storage write operations.
    /// </summary>
    ComputeStorageWrite = 1U << 5,
}
