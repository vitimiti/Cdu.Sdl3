namespace Cdu.Sdl3.Video;

/// <summary>
/// Represents the options for a window.
/// </summary>
[Flags]
public enum WindowOptions : ulong
{
    /// <summary>
    /// No window options.
    /// </summary>
    None = 0x0000_0000_0000_0000UL,

    /// <summary>
    /// Fullscreen window option.
    /// </summary>
    Fullscreen = 0x0000_0000_0000_0001UL,

    /// <summary>
    /// OpenGL window option.
    /// </summary>
    OpenGL = 0x0000_0000_0000_0002UL,

    /// <summary>
    /// Occluded window option.
    /// </summary>
    Occluded = 0x0000_0000_0000_0004UL,

    /// <summary>
    /// Hidden window option.
    /// </summary>
    Hidden = 0x0000_0000_0000_0008UL,

    /// <summary>
    /// Borderless window option.
    /// </summary>
    Borderless = 0x0000_0000_0000_0010UL,

    /// <summary>
    /// Resizable window option.
    /// </summary>
    Resizable = 0x0000_0000_0000_0020UL,

    /// <summary>
    /// Minimized window option.
    /// </summary>
    Minimized = 0x0000_0000_0000_0040UL,

    /// <summary>
    /// Maximized window option.
    /// </summary>
    Maximized = 0x0000_0000_0000_0080UL,

    /// <summary>
    /// Mouse grabbed window option.
    /// </summary>
    MouseGrabbed = 0x0000_0000_0000_0100UL,

    /// <summary>
    /// Input focus window option.
    /// </summary>
    InputFocus = 0x0000_0000_0000_0200UL,

    /// <summary>
    /// Mouse focus window option.
    /// </summary>
    MouseFocus = 0x0000_0000_0000_0400UL,

    /// <summary>
    /// External window option.
    /// </summary>
    External = 0x0000_0000_0000_0800UL,

    /// <summary>
    /// Modal window option.
    /// </summary>
    Modal = 0x0000_0000_0000_1000UL,

    /// <summary>
    /// High pixel density window option.
    /// </summary>
    HighPixelDensity = 0x0000_0000_0000_2000UL,

    /// <summary>
    /// Mouse capture window option.
    /// </summary>
    MouseCapture = 0x0000_0000_0000_4000UL,

    /// <summary>
    /// Mouse relative mode window option.
    /// </summary>
    MouseRelativeMode = 0x0000_0000_0000_8000UL,

    /// <summary>
    /// Always on top window option.
    /// </summary>
    AlwaysOnTop = 0x0000_0000_0001_0000UL,

    /// <summary>
    /// Utility window option.
    /// </summary>
    Utility = 0x0000_0000_0002_0000UL,

    /// <summary>
    /// Tooltip window option.
    /// </summary>
    Tooltip = 0x0000_0000_0004_0000UL,

    /// <summary>
    /// Popup menu window option.
    /// </summary>
    PopupMenu = 0x0000_0000_0008_0000UL,

    /// <summary>
    /// Keyboard grabbed window option.
    /// </summary>
    KeyboardGrabbed = 0x0000_0000_0010_0000UL,

    /// <summary>
    /// Fill document window option.
    /// </summary>
    FillDocument = 0x0000_0000_0020_0000UL,

    /// <summary>
    /// Vulkan window option.
    /// </summary>
    Vulkan = 0x0000_0000_1000_0000UL,

    /// <summary>
    /// Metal window option.
    /// </summary>
    Metal = 0x0000_0000_2000_0000UL,

    /// <summary>
    /// Transparent window option.
    /// </summary>
    Transparent = 0x0000_0000_4000_0000UL,

    /// <summary>
    /// Not focusable window option.
    /// </summary>
    NotFocusable = 0x0000_0000_8000_0000UL,
}
