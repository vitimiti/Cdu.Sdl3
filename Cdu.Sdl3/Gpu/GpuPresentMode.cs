namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the present mode for a GPU swap chain.
/// </summary>
public enum GpuPresentMode
{
    /// <summary>
    /// Synchronize presentation with the vertical refresh rate.
    /// </summary>
    VSync,

    /// <summary>
    /// Present immediately, without waiting for vertical refresh.
    /// </summary>
    Immediate,

    /// <summary>
    /// Use mailbox mode for presentation.
    /// </summary>
    Mailbox,
}
