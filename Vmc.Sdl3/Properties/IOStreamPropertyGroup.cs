using System.Runtime.InteropServices;
using System.Text;
using Vmc.Sdl3.Internals;

namespace Vmc.Sdl3.Properties;

/// <summary>
/// Provides access to properties related to IO streams.
/// </summary>
public class IOStreamPropertyGroup : PropertyGroup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IOStreamPropertyGroup"/> class.
    /// </summary>
    /// <param name="id">The ID of the property group.</param>
    internal IOStreamPropertyGroup(Sdl.PropertiesID id)
        : base(id, ownsProperties: false) { }

    /// <summary>
    /// Gets the Windows handle associated with the IO stream.
    /// </summary>
    public nint WindowsHandle =>
        GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamWindowsHandlePointer));

    /// <summary>
    /// Gets the standard IO file associated with the IO stream.
    /// </summary>
    public nint StdIOFile =>
        GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamStdIOFilePointer));

    /// <summary>
    /// Gets the file descriptor associated with the IO stream.
    /// </summary>
    public long FileDescriptor =>
        GetNumberProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamFileDescriptorNumber));

    /// <summary>
    /// Gets the Android AAsset associated with the IO stream.
    /// </summary>
    public nint AndroidAAsset =>
        GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamAndroidAAssetPointer));

    /// <summary>
    /// Gets the memory pointer associated with the IO stream.
    /// </summary>
    public nint Memory =>
        GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamMemoryPointer));

    /// <summary>
    /// Gets the size of the memory associated with the IO stream.
    /// </summary>
    public long MemorySize =>
        GetNumberProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamMemorySizeNumber));

    /// <summary>
    /// Gets the dynamic memory pointer associated with the IO stream.
    /// </summary>
    public nint DynamicMemory =>
        GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamDynamicMemoryPointer));

    /// <summary>
    /// Gets the size of the dynamic memory chunk associated with the IO stream.
    /// </summary>
    public long DynamicChunkSize =>
        GetNumberProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamDynamicChunkSizeNumber));

    /// <summary>
    /// Gets the memory free function associated with the IO stream.
    /// </summary>
    /// <typeparam name="T">The type of the delegate.</typeparam>
    /// <returns>The memory free function delegate.</returns>
    public T GetMemoryFreeFunc<T>()
        where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(
            GetPointerProperty(Encoding.UTF8.GetString(Sdl.PropIOStreamMemoryFreeFuncPointer))
        );
}
