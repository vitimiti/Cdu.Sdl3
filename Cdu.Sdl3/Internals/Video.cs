using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cdu.Sdl3.Utilities;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Internals;

internal static unsafe partial class Sdl
{
    public static ReadOnlySpan<byte> PropGlobalVideoWaylandWLDisplayPointer =>
        "SDL.video.wayland.wl_display\0"u8;

    [StructLayout(LayoutKind.Sequential)]
    public struct DisplayModeData;

    [StructLayout(LayoutKind.Sequential)]
    public struct DisplayMode
    {
        public DisplayID DisplayID;
        public PixelFormat Format;
        public int W;
        public int H;
        public float PixelDensity;
        public float RefreshRate;
        public int RefreshRateNumerator;
        public int RefreshRateDenominator;
        public DisplayModeData* Internal;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Window;

    public static int WindowPosUndefined => unchecked((int)0x1FFF_0000U);

    public static bool WindowPosIsUndefined(int x) => (x & 0xFFFF_0000) == 0x1FFF_0000;

    public static bool WindowPosIsCentered(int x) => (x & 0xFFFF_0000) == 0x2FFF_0000;

    public static int WindowPosCentered => unchecked((int)0x2FFF_0000U);

    public enum GLAttr
    {
        RedSize,
        GreenSize,
        BlueSize,
        AlphaSize,
        BufferSize,
        DoubleBuffer,
        DepthSize,
        StencilSize,
        AccumRedSize,
        AccumGreenSize,
        AccumBlueSize,
        AccumAlphaSize,
        Stereo,
        MultisampleBuffers,
        MultisampleSamples,
        AcceleratedVisual,
        ContextMajorVersion = 17,
        ContextMinorVersion,
        ContextFlags,
        ContextProfileMask,
        ShareWithCurrentContext,
        FrameBufferSrgbCapable,
        ContextReleaseBehavior,
        ContextResetNotification,
        ContextNoError,
        FloatBuffers,
        EglPlatform,
    }

    [LibraryImport(DllName, EntryPoint = "SDL_GetNumVideoDrivers")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int GetNumVideoDrivers();

    [LibraryImport(DllName, EntryPoint = "SDL_GetVideoDriver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetVideoDriver(int index);

    [LibraryImport(DllName, EntryPoint = "SDL_GetCurrentVideoDriver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetCurrentVideoDriver();

    [LibraryImport(DllName, EntryPoint = "SDL_GetSystemTheme")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial SystemTheme GetSystemTheme();

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplays")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayID* GetDisplays(out int count);

    [LibraryImport(DllName, EntryPoint = "SDL_GetPrimaryDisplay")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayID GetPrimaryDisplay();

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PropertiesID GetDisplayProperties(DisplayID displayID);

    public static ReadOnlySpan<byte> PropDisplayHdrEnabledBoolean => "SDL.display.HDR_enabled\0"u8;
    public static ReadOnlySpan<byte> PropDisplayKmsDrmPanelOrientationNumber =>
        "SDL.display.KMSDRM.panel_orientation\0"u8;
    public static ReadOnlySpan<byte> PropDisplayWaylandWLOutputPointer =>
        "SDL.display.wayland.wl_output\0"u8;
    public static ReadOnlySpan<byte> PropDisplayWindowsHMonitorPointer =>
        "SDL.display.windows.hmonitor\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayName")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetDisplayName(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayBounds")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetDisplayBounds(DisplayID displayID, out Rect rect);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayUsableBounds")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetDisplayUsableBounds(DisplayID displayID, out Rect rect);

    [LibraryImport(DllName, EntryPoint = "SDL_GetNaturalDisplayOrientation")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayOrientation GetNaturalDisplayOrientation(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetCurrentDisplayOrientation")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayOrientation GetCurrentDisplayOrientation(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayContentScale")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetDisplayContentScale(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetFullscreenDisplayModes")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayMode** GetFullscreenDisplayModes(
        DisplayID displayID,
        out int count
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetClosestFullscreenDisplayMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetClosestFullscreenDisplayMode(
        DisplayID displayID,
        int w,
        int h,
        float refreshRate,
        [MarshalAs(UnmanagedType.I1)] bool includeHighDensityModes,
        out DisplayMode closest
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetDesktopDisplayMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayMode* GetDesktopDisplayMode(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetCurrentDisplayMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayMode* GetCurrentDisplayMode(DisplayID displayID);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayForPoint")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayID GetDisplayForPoint(Point point);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayForRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayID GetDisplayForRect(Rect rect);

    [LibraryImport(DllName, EntryPoint = "SDL_GetDisplayForWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayID GetDisplayForWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowPixelDensity")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetWindowPixelDensity(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowDisplayScale")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetWindowDisplayScale(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowFullscreenMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowFullscreenMode(Window* window, DisplayMode* mode);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowFullscreenMode")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial DisplayMode* GetWindowFullscreenMode(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowICCProfile")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* GetWindowICCProfile(Window* window, out nuint size);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowPixelFormat")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PixelFormat GetWindowPixelFormat(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindows")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window** GetWindows(out int count);

    [LibraryImport(DllName, EntryPoint = "SDL_CreateWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* CreateWindow(byte* title, int w, int h, WindowOptions flags);

    [LibraryImport(DllName, EntryPoint = "SDL_CreatePopupWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* CreatePopupWindow(
        Window* parent,
        int offsetX,
        int offsetY,
        int w,
        int h,
        WindowOptions flags
    );

    [LibraryImport(DllName, EntryPoint = "SDL_CreateWindowWithProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* CreateWindowWithProperties(PropertiesID props);

    public static ReadOnlySpan<byte> PropWindowCreateAlwaysOnTopBoolean =>
        "SDL.window.create.always_on_top\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateBorderlessBoolean =>
        "SDL.window.create.borderless\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateConstrainPopupBoolean =>
        "SDL.window.create.constrain_popup\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateFocusableBoolean =>
        "SDL.window.create.focusable\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateExternalGraphicsContextBoolean =>
        "SDL.window.create.external_graphics_context\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateFlagsNumber => "SDL.window.create.flags\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateFullscreenBoolean =>
        "SDL.window.create.fullscreen\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateHeightNumber => "SDL.window.create.height\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateHiddenBoolean =>
        "SDL.window.create.hidden\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateHighPixelDensityBoolean =>
        "SDL.window.create.high_pixel_density\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateMaximizedBoolean =>
        "SDL.window.create.maximized\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateMenuBoolean => "SDL.window.create.menu\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateMetalBoolean => "SDL.window.create.metal\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateMinimizedBoolean =>
        "SDL.window.create.minimized\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateModalBoolean => "SDL.window.create.modal\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateMouseGrabbedBoolean =>
        "SDL.window.create.mouse_grabbed\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateOpenGLBoolean =>
        "SDL.window.create.opengl\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateParentPointer =>
        "SDL.window.create.parent\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateResizableBoolean =>
        "SDL.window.create.resizable\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateTitleString => "SDL.window.create.title\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateTransparentBoolean =>
        "SDL.window.create.transparent\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateTooltipBoolean =>
        "SDL.window.create.tooltip\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateUtilityBoolean =>
        "SDL.window.create.utility\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateVulkanBoolean =>
        "SDL.window.create.vulkan\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWidthNumber => "SDL.window.create.width\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateXNumber => "SDL.window.create.x\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateYNumber => "SDL.window.create.y\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateCocoaWindowPointer =>
        "SDL.window.create.cocoa.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateCocoaViewPointer =>
        "SDL.window.create.cocoa.view\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWindowScenePointer =>
        "SDL.window.create.uikit.windowscene\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWaylandSurfaceRoleCustomBoolean =>
        "SDL.window.create.wayland.surface_role_custom\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWaylandCreateEglWindowBoolean =>
        "SDL.window.create.wayland.create_egl_window\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWaylandWLSurfacePointer =>
        "SDL.window.create.wayland.wl_surface\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWin32HwndPointer =>
        "SDL.window.create.win32.hwnd\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateWin32PixelFormatHwndPointer =>
        "SDL.window.create.win32.pixel_format_hwnd\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateX11WindowNumber =>
        "SDL.window.create.x11.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateEmscriptenCanvasIdString =>
        "SDL.window.create.emscripten.canvas_id\0"u8;
    public static ReadOnlySpan<byte> PropWindowCreateEmscriptenKeyboardElementString =>
        "SDL.window.create.emscripten.keyboard_element\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowID")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial WindowID GetWindowID(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowFromID")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* GetWindowFromID(WindowID id);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowParent")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* GetWindowParent(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowProperties")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial PropertiesID GetWindowProperties(Window* window);

    public static ReadOnlySpan<byte> PropWindowShapePointer => "SDL.window.shape\0"u8;
    public static ReadOnlySpan<byte> PropWindowHdrEnabledBoolean => "SDL.window.HDR_enabled\0"u8;
    public static ReadOnlySpan<byte> PropWindowSdrWhiteLevelFloat =>
        "SDL.window.SDR_white_level\0"u8;
    public static ReadOnlySpan<byte> PropWindowHdrHeadroomFloat => "SDL.window.HDR_headroom\0"u8;
    public static ReadOnlySpan<byte> PropWindowAndroidWindowPointer =>
        "SDL.window.android.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowAndroidSurfacePointer =>
        "SDL.window.android.surface\0"u8;
    public static ReadOnlySpan<byte> PropWindowUIKitWindowPointer => "SDL.window.uikit.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowUIKitMetalViewTagNumber =>
        "SDL.window.uikit.metal_view_tag\0"u8;
    public static ReadOnlySpan<byte> PropWindowUIKitOpenGLFrameBufferNumber =>
        "SDL.window.uikit.opengl.framebuffer\0"u8;
    public static ReadOnlySpan<byte> PropWindowUIKitOpenGLRenderbufferNumber =>
        "SDL.window.uikit.opengl.renderbuffer\0"u8;
    public static ReadOnlySpan<byte> PropWindowUIKitOpenGLResolveFramebufferNumber =>
        "SDL.window.uikit.opengl.resolve_framebuffer\0"u8;
    public static ReadOnlySpan<byte> PropWindowKmsDrmDeviceIndexNumber =>
        "SDL.window.kmsdrm.dev_index\0"u8;
    public static ReadOnlySpan<byte> PropWindowKmsDrmDrmFDNumber => "SDL.window.kmsdrm.drm_fd\0"u8;
    public static ReadOnlySpan<byte> PropWindowKmsDrmGbmDevicePointer =>
        "SDL.window.kmsdrm.gbm_dev\0"u8;
    public static ReadOnlySpan<byte> PropWindowCocoaWindowPointer => "SDL.window.cocoa.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowCocoaMetalViewTagNumber =>
        "SDL.window.cocoa.metal_view_tag\0"u8;
    public static ReadOnlySpan<byte> PropWindowOpenVROverlayIDNumber =>
        "SDL.window.openvr.overlay_id\0"u8;
    public static ReadOnlySpan<byte> PropWindowVivanteDisplayPointer =>
        "SDL.window.vivante.display\0"u8;
    public static ReadOnlySpan<byte> PropWindowVivanteWindowPointer =>
        "SDL.window.vivante.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowVivanteSurfacePointer =>
        "SDL.window.vivante.surface\0"u8;
    public static ReadOnlySpan<byte> PropWindowWin32HwndPointer => "SDL.window.win32.hwnd\0"u8;
    public static ReadOnlySpan<byte> PropWindowWin32HdcPointer => "SDL.window.win32.hdc\0"u8;
    public static ReadOnlySpan<byte> PropWindowWin32InstancePointer =>
        "SDL.window.win32.instance\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandDisplayPointer =>
        "SDL.window.wayland.display\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandSurfacePointer =>
        "SDL.window.wayland.surface\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandViewportPointer =>
        "SDL.window.wayland.viewport\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandEglWindowPointer =>
        "SDL.window.wayland.egl_window\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandXdgSurfacePointer =>
        "SDL.window.wayland.xdg_surface\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandXdgToplevelPointer =>
        "SDL.window.wayland.xdg_toplevel\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandXdgToplevelExportHandleString =>
        "SDL.window.wayland.xdg_toplevel_export_handle\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandXdgPopupPointer =>
        "SDL.window.wayland.xdg_popup\0"u8;
    public static ReadOnlySpan<byte> PropWindowWaylandXdgPositionerPointer =>
        "SDL.window.wayland.xdg_positioner\0"u8;
    public static ReadOnlySpan<byte> PropWindowX11DisplayPointer => "SDL.window.x11.display\0"u8;
    public static ReadOnlySpan<byte> PropWindowX11ScreenNumber => "SDL.window.x11.screen\0"u8;
    public static ReadOnlySpan<byte> PropWindowX11WindowNumber => "SDL.window.x11.window\0"u8;
    public static ReadOnlySpan<byte> PropWindowEmscriptenCanvasIdString =>
        "SDL.window.emscripten.canvas_id\0"u8;
    public static ReadOnlySpan<byte> PropWindowEmscriptenKeyboardElementString =>
        "SDL.window.emscripten.keyboard_element\0"u8;

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowFlags")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial WindowOptions GetWindowFlags(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowTitle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowTitle(Window* window, byte* title);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowTitle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial byte* GetWindowTitle(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowIcon")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowIcon(Window* window, Surface* icon);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowPosition(Window* window, int x, int y);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowPosition")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowPosition(Window* window, out int x, out int y);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowSize(Window* window, int width, int height);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowSize(Window* window, out int width, out int height);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowSafeArea")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowSafeArea(Window* window, out Rect rect);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowAspectRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowAspectRatio(
        Window* window,
        float minAspect,
        float maxAspect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowAspectRatio")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowAspectRatio(
        Window* window,
        out float minAspect,
        out float maxAspect
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowBorderSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowBorderSize(
        Window* window,
        out int top,
        out int left,
        out int bottom,
        out int right
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowSizeInPixels")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowSizeInPixels(Window* window, out int width, out int height);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowMinimumSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowMinimumSize(Window* window, int minWidth, int minHeight);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowMinimumSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowMinimumSize(
        Window* window,
        out int minWidth,
        out int minHeight
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowMaximumSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowMaximumSize(Window* window, int maxWidth, int maxHeight);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowMaximumSize")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowMaximumSize(
        Window* window,
        out int maxWidth,
        out int maxHeight
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowBordered")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowBordered(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool bordered
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowResizable")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowResizable(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool resizable
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowAlwaysOnTop")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowAlwaysOnTop(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool alwaysOnTop
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowFillDocument")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowFillDocument(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool fillDocument
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ShowWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ShowWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_HideWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool HideWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_RaiseWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RaiseWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_MaximizeWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool MaximizeWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_MinimizeWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool MinimizeWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_RestoreWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool RestoreWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowFullscreen")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowFullscreen(
        Window* window,
        [MarshalAs(UnmanagedType.U1)] bool fullscreen
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SyncWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SyncWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_WindowHasSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool WindowHasSurface(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Surface* GetWindowSurface(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowSurfaceVSync")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowSurfaceVSync(Window* window, int vsync);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowSurfaceVSync")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowSurfaceVSync(Window* window, out int vsync);

    [LibraryImport(DllName, EntryPoint = "SDL_UpdateWindowSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool UpdateWindowSurface(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_UpdateWindowSurfaceRects")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool UpdateWindowSurfaceRects(Window* window, Rect* rects, int numRects);

    [LibraryImport(DllName, EntryPoint = "SDL_DestroyWindowSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool DestroyWindowSurface(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowKeyboardGrab")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowKeyboardGrab(
        Window* window,
        [MarshalAs(UnmanagedType.U1)] bool grabbed
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowMouseGrab")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowMouseGrab(
        Window* window,
        [MarshalAs(UnmanagedType.U1)] bool grabbed
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowKeyboardGrab")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowKeyboardGrab(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowMouseGrab")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GetWindowMouseGrab(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GetGrabbedWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* GetGrabbedWindow();

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowMouseRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowMouseRect(Window* window, Rect* rect);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowMouseRect")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Rect* GetWindowMouseRect(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowOpacity")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowOpacity(Window* window, float opacity);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowOpacity")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetWindowOpacity(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowParent")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowParent(Window* window, Window* parent);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowModal")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowModal(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool modal
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowFocusable")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowFocusable(
        Window* window,
        [MarshalAs(UnmanagedType.I1)] bool focusable
    );

    [LibraryImport(DllName, EntryPoint = "SDL_ShowWindowSystemMenu")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ShowWindowSystemMenu(Window* window, int x, int y);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowHitTest")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowHitTest(
        Window* window,
        delegate* unmanaged[Cdecl]<Window*, Point*, void*, HitTestResult> callback,
        void* callbackData
    );

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowShape")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowShape(Window* window, Surface* shapeMode);

    [LibraryImport(DllName, EntryPoint = "SDL_FlashWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool FlashWindow(Window* window, FlashOperation operation);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowProgressState")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowProgressState(Window* window, ProgressState state);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowProgressState")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ProgressState GetWindowProgressState(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_SetWindowProgressValue")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool SetWindowProgressValue(Window* window, float value);

    [LibraryImport(DllName, EntryPoint = "SDL_GetWindowProgressValue")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float GetWindowProgressValue(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_DestroyWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void DestroyWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_ScreenSaverEnabled")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool ScreenSaverEnabled();

    [LibraryImport(DllName, EntryPoint = "SDL_EnableScreenSaver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool EnableScreenSaver();

    [LibraryImport(DllName, EntryPoint = "SDL_DisableScreenSaver")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool DisableScreenSaver();

    [LibraryImport(DllName, EntryPoint = "SDL_GL_LoadLibrary")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLLoadLibrary(byte* path);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_GetProcAddress")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* GLGetProcAddress(byte* proc);

    [LibraryImport(DllName, EntryPoint = "SDL_EGL_GetProcAddress")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void* EglGetProcAddress(byte* proc);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_UnloadLibrary")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GLUnloadLibrary();

    [LibraryImport(DllName, EntryPoint = "SDL_GL_ExtensionSupported")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLExtensionSupported(byte* extension);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_ResetAttributes")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void GLResetAttributes();

    [LibraryImport(DllName, EntryPoint = "SDL_GL_SetAttribute")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLSetAttribute(GLAttr attr, int value);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_GetAttribute")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLGetAttribute(GLAttr attr, out int value);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_CreateContext")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint GLCreateContext(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_MakeCurrent")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLMakeCurrent(Window* window, nint context);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_GetCurrentWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Window* GLGetCurrentWindow();

    [LibraryImport(DllName, EntryPoint = "SDL_GL_GetCurrentContext")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint GLGetCurrentContext();

    [LibraryImport(DllName, EntryPoint = "SDL_EGL_GetCurrentDisplay")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint EglGetCurrentDisplay();

    [LibraryImport(DllName, EntryPoint = "SDL_EGL_GetCurrentConfig")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint EglGetCurrentConfig();

    [LibraryImport(DllName, EntryPoint = "SDL_EGL_GetWindowSurface")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint EglGetWindowSurface(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_EGL_SetAttributeCallbacks")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void EglSetAttributeCallbacks(
        delegate* unmanaged[Cdecl]<void*, nint*> platformAttribCallback,
        delegate* unmanaged[Cdecl]<void*, nint, nint, int*> surfaceAttribCallback,
        delegate* unmanaged[Cdecl]<void*, nint, nint, int*> contextAttribCallback,
        void* userdata
    );

    [LibraryImport(DllName, EntryPoint = "SDL_GL_SetSwapInterval")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLSetSwapInterval(int interval);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_GetSwapInterval")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLGetSwapInterval(out int interval);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_SwapWindow")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLSwapWindow(Window* window);

    [LibraryImport(DllName, EntryPoint = "SDL_GL_DestroyContext")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool GLDestroyContext(nint context);
}
