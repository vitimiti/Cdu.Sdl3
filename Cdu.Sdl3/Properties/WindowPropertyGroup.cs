using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of properties related to a window.
/// </summary>
public sealed class WindowPropertyGroup : PropertyGroup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WindowPropertyGroup"/> class with the specified properties ID.
    /// </summary>
    /// <param name="id">The properties ID associated with the window.</param>
    internal WindowPropertyGroup(Sdl.PropertiesID id)
        : base(id, ownsProperties: false) { }

    /// <summary>
    /// Gets the shape of the window as a surface.
    /// </summary>
    public unsafe Surface? WindowShape
    {
        get
        {
            var ptr = GetPointerProperty(Sdl.PropWindowShapePointer);
            return ptr == 0 ? null : new Surface((Sdl.Surface*)ptr, ownsHandle: false);
        }
    }

    /// <summary>
    /// Gets a value indicating whether HDR is enabled for the window.
    /// </summary>
    public bool HdrEnabled => GetBooleanProperty(Sdl.PropWindowHdrEnabledBoolean);

    /// <summary>
    /// Gets the SDR white level for the window.
    /// </summary>
    public float SdrWhiteLevel => GetFloatProperty(Sdl.PropWindowSdrWhiteLevelFloat);

    /// <summary>
    /// Gets the HDR headroom for the window.
    /// </summary>
    public float HdrHeadroom => GetFloatProperty(Sdl.PropWindowHdrHeadroomFloat);

    /// <summary>
    /// Gets the Android window pointer for the window.
    /// </summary>
    public nint AndroidWindow => GetPointerProperty(Sdl.PropWindowAndroidWindowPointer);

    /// <summary>
    /// Gets the Android surface pointer for the window.
    /// </summary>
    public nint AndroidSurface => GetPointerProperty(Sdl.PropWindowAndroidSurfacePointer);

    /// <summary>
    /// Gets the UIKit window pointer for the window.
    /// </summary>
    public nint UIKitWindow => GetPointerProperty(Sdl.PropWindowUIKitWindowPointer);

    /// <summary>
    /// Gets the UIKit metal view tag for the window.
    /// </summary>
    public long UIKitMetalViewTag => GetNumberProperty(Sdl.PropWindowUIKitMetalViewTagNumber);

    /// <summary>
    /// Gets the UIKit OpenGL frame buffer for the window.
    /// </summary>
    public long UIKitOpenGLFrameBuffer =>
        GetNumberProperty(Sdl.PropWindowUIKitOpenGLFrameBufferNumber);

    /// <summary>
    /// Gets the UIKit OpenGL render buffer for the window.
    /// </summary>
    public long UIKitOpenGLRenderBuffer =>
        GetNumberProperty(Sdl.PropWindowUIKitOpenGLRenderbufferNumber);

    /// <summary>
    /// Gets the UIKit OpenGL resolve frame buffer for the window.
    /// </summary>
    public long UIKitOpenGLResolveFramebuffer =>
        GetNumberProperty(Sdl.PropWindowUIKitOpenGLResolveFramebufferNumber);

    /// <summary>
    /// Gets the KMS DRM device index for the window.
    /// </summary>
    public long KmsDrmDeviceIndex => GetNumberProperty(Sdl.PropWindowKmsDrmDeviceIndexNumber);

    /// <summary>
    /// Gets the KMS DRM file descriptor number for the window.
    /// </summary>
    public long KmsDrmDrmFDNumber => GetNumberProperty(Sdl.PropWindowKmsDrmDrmFDNumber);

    /// <summary>
    /// Gets the KMS DRM GBM device pointer for the window.
    /// </summary>
    public nint KmsDrmGbmDevice => GetPointerProperty(Sdl.PropWindowKmsDrmGbmDevicePointer);

    /// <summary>
    /// Gets the Cocoa window pointer for the window.
    /// </summary>
    public nint CocoaWindow => GetPointerProperty(Sdl.PropWindowCocoaWindowPointer);

    /// <summary>
    /// Gets the Cocoa metal view tag for the window.
    /// </summary>
    public long CocoaMetalViewTag => GetNumberProperty(Sdl.PropWindowCocoaMetalViewTagNumber);

    /// <summary>
    /// Gets the OpenVR overlay ID for the window.
    /// </summary>
    public long OpenVROverlayID => GetNumberProperty(Sdl.PropWindowOpenVROverlayIDNumber);

    /// <summary>
    /// Gets the Vivante display pointer for the window.
    /// </summary>
    public nint VivanteDisplay => GetPointerProperty(Sdl.PropWindowVivanteDisplayPointer);

    /// <summary>
    /// Gets the Vivante window pointer for the window.
    /// </summary>
    public nint VivanteWindow => GetPointerProperty(Sdl.PropWindowVivanteWindowPointer);

    /// <summary>
    /// Gets the Vivante surface pointer for the window.
    /// </summary>
    public nint VivanteSurface => GetPointerProperty(Sdl.PropWindowVivanteSurfacePointer);

    /// <summary>
    /// Gets the Win32 HWND pointer for the window.
    /// </summary>
    public nint Win32Hwnd => GetPointerProperty(Sdl.PropWindowWin32HwndPointer);

    /// <summary>
    /// Gets the Win32 HDC pointer for the window.
    /// </summary>
    public nint Win32Hdc => GetPointerProperty(Sdl.PropWindowWin32HdcPointer);

    /// <summary>
    /// Gets the Win32 instance pointer for the window.
    /// </summary>
    public nint Win32Instance => GetPointerProperty(Sdl.PropWindowWin32InstancePointer);

    /// <summary>
    /// Gets the Wayland display pointer for the window.
    /// </summary>
    public nint WaylandDisplay => GetPointerProperty(Sdl.PropWindowWaylandDisplayPointer);

    /// <summary>
    /// Gets the Wayland surface pointer for the window.
    /// </summary>
    public nint WaylandSurface => GetPointerProperty(Sdl.PropWindowWaylandSurfacePointer);

    /// <summary>
    /// Gets the Wayland viewport pointer for the window.
    /// </summary>
    public nint WaylandViewport => GetPointerProperty(Sdl.PropWindowWaylandViewportPointer);

    /// <summary>
    /// Gets the Wayland EGL window pointer for the window.
    /// </summary>
    public nint WaylandEglWindow => GetPointerProperty(Sdl.PropWindowWaylandEglWindowPointer);

    /// <summary>
    /// Gets the Wayland XDG surface pointer for the window.
    /// </summary>
    public nint WaylandXdgSurface => GetPointerProperty(Sdl.PropWindowWaylandXdgSurfacePointer);

    /// <summary>
    /// Gets the Wayland XDG toplevel pointer for the window.
    /// </summary>
    public nint WaylandXdgToplevel => GetPointerProperty(Sdl.PropWindowWaylandXdgToplevelPointer);

    /// <summary>
    /// Gets the Wayland XDG toplevel export handle for the window.
    /// </summary>
    public string? WaylandXdgToplevelExportHandle =>
        GetStringProperty(Sdl.PropWindowWaylandXdgToplevelExportHandleString);

    /// <summary>
    /// Gets the Wayland XDG popup pointer for the window.
    /// </summary>
    public nint WaylandXdgPopup => GetPointerProperty(Sdl.PropWindowWaylandXdgPopupPointer);

    /// <summary>
    /// Gets the Wayland XDG positioner pointer for the window.
    /// </summary>
    public nint WaylandXdgPositioner =>
        GetPointerProperty(Sdl.PropWindowWaylandXdgPositionerPointer);

    /// <summary>
    /// Gets the X11 display pointer for the window.
    /// </summary>
    public nint X11Display => GetPointerProperty(Sdl.PropWindowX11DisplayPointer);

    /// <summary>
    /// Gets the X11 screen number for the window.
    /// </summary>
    public long X11Screen => GetNumberProperty(Sdl.PropWindowX11ScreenNumber);

    /// <summary>
    /// Gets the X11 window number for the window.
    /// </summary>
    public long X11Window => GetNumberProperty(Sdl.PropWindowX11WindowNumber);

    /// <summary>
    /// Gets the Emscripten canvas ID for the window.
    /// </summary>
    public string? EmscriptenCanvasId => GetStringProperty(Sdl.PropWindowEmscriptenCanvasIdString);

    /// <summary>
    /// Gets the Emscripten keyboard element for the window.
    /// </summary>
    public string? EmscriptenKeyboardElement =>
        GetStringProperty(Sdl.PropWindowEmscriptenKeyboardElementString);
}
