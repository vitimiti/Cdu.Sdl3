namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the vertical synchronization (VSync) mode.
/// </summary>
/// <remarks>
/// You may add further specifications, such as synhronizing once every vertical trace, or every other, or every third, by doing: <c>(VSync)1</c>, or <c>(VSync)2</c>, or <c>(VSync)3</c> respectively.
/// </remarks>
public enum VSync
{
    /// <summary>
    /// Adaptive VSync mode.
    /// </summary>
    Adaptive = -1,

    /// <summary>
    /// Disabled VSync mode.
    /// </summary>
    Disabled,
}
