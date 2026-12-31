namespace Cdu.Sdl3.Video;

/// <summary>
/// Flags for releasing an OpenGL context.
/// </summary>
public enum GLContextReleaseFlag : uint
{
    /// <summary>
    /// No release flag.
    /// </summary>
    None = 0x0000,

    /// <summary>
    /// Flush release flag.
    /// </summary>
    Flush = 0x0001,
}
