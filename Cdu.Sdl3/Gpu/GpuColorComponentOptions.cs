namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Specifies the color component options for a GPU.
/// </summary>
[Flags]
public enum GpuColorComponentOptions : uint
{
    /// <summary>
    /// No color component specified.
    /// </summary>
    None = 0U,

    /// <summary>
    /// Red color component.
    /// </summary>
    R = 1U << 0,

    /// <summary>
    /// Green color component.
    /// </summary>
    G = 1U << 1,

    /// <summary>
    /// Blue color component.
    /// </summary>
    B = 1U << 2,

    /// <summary>
    /// Alpha color component.
    /// </summary>
    A = 1U << 3,
}
