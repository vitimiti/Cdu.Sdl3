namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the packed layout of pixel formats in SDL.
/// </summary>
public enum PackedLayout
{
    /// <summary>
    /// No packed layout.
    /// </summary>
    None,

    /// <summary>
    /// 3-3-2 layout.
    /// </summary>
    Layout332,

    /// <summary>
    /// 4-4-4-4 layout.
    /// </summary>
    Layout4444,

    /// <summary>
    /// 1-5-5-5 layout.
    /// </summary>
    Layout1555,

    /// <summary>
    /// 5-5-5-1 layout.
    /// </summary>
    Layout5551,

    /// <summary>
    /// 5-6-5 layout.
    /// </summary>
    Layout565,

    /// <summary>
    /// 8-8-8-8 layout.
    /// </summary>
    Layout8888,

    /// <summary>
    /// 2-10-10-10 layout.
    /// </summary>
    Layout2101010,

    /// <summary>
    /// 10-10-10-2 layout.
    /// </summary>
    Layout1010102,
}
