using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Properties;

/// <summary>
/// Represents a group of properties.
/// </summary>
/// <remarks>
/// This class implements <see cref="IDisposable"/> to allow proper cleanup of unmanaged resources.
/// </remarks>
public class PropertyGroup : IDisposable
{
    /// <summary>
    /// Represents a callback for cleaning up a pointer property.
    /// </summary>
    /// <param name="value">The pointer value to clean up.</param>
    public delegate void PointerCleanupCallback(nint value);

    /// <summary>
    /// Represents a callback for enumerating properties.
    /// </summary>
    /// <param name="name">The name of the property being enumerated.</param>
    public delegate void EnumeratePropertiesCallback(string name);

    private static readonly Callbacks CallbacksInstances = new();

    private static GCHandle _callbacksHandle;

    private readonly bool _ownsProperties;

    private bool _disposed;

    /// <summary>
    /// Gets the ID of the property group.
    /// </summary>
    internal Sdl.PropertiesID ID { get; }

    /// <summary>
    /// Creates a new instance of the <see cref="PropertyGroup"/> class.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the property group could not be created.</exception>
    public PropertyGroup()
    {
        ID = Sdl.CreateProperties();
        if (ID == 0)
        {
            throw new InvalidOperationException(
                $"Failed to create a new property group: {Sdl.GetError()}."
            );
        }

        AllocateCallbacks();
    }

    /// <summary>
    /// Creates a new instance of the <see cref="PropertyGroup"/> class with the specified ID and ownership flag.
    /// </summary>
    /// <param name="id">The ID of the property group.</param>
    /// <param name="ownsProperties">Indicates whether this instance owns the properties and is responsible for their cleanup.</param>
    internal PropertyGroup(Sdl.PropertiesID id, bool ownsProperties = true)
    {
        ID = id;
        _ownsProperties = ownsProperties;
        AllocateCallbacks();
    }

    /// <summary>
    /// Finalizes the property group and releases its resources.
    /// </summary>
    ~PropertyGroup()
    {
        Dispose(disposing: false);
    }

    /// <summary>
    /// Attempts to create a new property group.
    /// </summary>
    /// <param name="group">The created property group if successful; otherwise, <see langword="null" />.</param>
    /// <param name="error">The error message if creation failed; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true" /> if the property group was created successfully; otherwise, <see langword="false" />.</returns>
    public static bool TryCreatePropertyGroup(out PropertyGroup? group, out string? error)
    {
        var id = Sdl.CreateProperties();
        if (id == 0)
        {
            error = Sdl.GetError();
            group = null;
            return false;
        }

        error = null;
        group = new PropertyGroup(id);
        return true;
    }

    /// <summary>
    /// Disposes the property group and releases its resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the resources used by the property group.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> if called from the Dispose method; <see langword="false"/> if called from the finalizer.</param>
    /// <remarks>
    /// Override this method to release additional resources if needed, but make sure to always call <c>base.Dispose(disposing)</c>.
    /// </remarks>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_callbacksHandle.IsAllocated)
        {
            _callbacksHandle.Free();
        }

        if (_ownsProperties)
        {
            Sdl.DestroyProperties(ID);
        }
    }

    /// <summary>
    /// Copies the properties from this property group to the specified target property group.
    /// </summary>
    /// <param name="target">The target property group to copy properties to.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the copy operation fails.</exception>
    public void CopyPropertiesTo(PropertyGroup target)
    {
        ThrowIfDisposed();
        if (!Sdl.CopyProperties(ID, target.ID))
        {
            throw new InvalidOperationException($"Failed to copy properties: {Sdl.GetError()}.");
        }
    }

    /// <summary>
    /// Attempts to copy the properties from this property group to the specified target property group.
    /// </summary>
    /// <param name="target">The target property group to copy properties to.</param>
    /// <param name="error">The error message if the copy operation fails; otherwise, <see langword="null" />.</param>
    /// <returns><see langword="true"/> if the properties were copied successfully; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TryCopyPropertiesTo(PropertyGroup target, out string? error)
    {
        ThrowIfDisposed();
        if (!Sdl.CopyProperties(ID, target.ID))
        {
            error = Sdl.GetError();
            return false;
        }

        error = null;
        return true;
    }

    /// <summary>
    /// Locks the properties of this property group, preventing further modifications until the lock is released.
    /// </summary>
    /// <returns>A <see cref="LockedPropertyGroup"/> that releases the lock when disposed.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the lock operation fails.</exception>
    public LockedPropertyGroup Lock()
    {
        ThrowIfDisposed();
        return !Sdl.LockProperties(ID)
            ? throw new InvalidOperationException($"Failed to lock properties: {Sdl.GetError()}.")
            : new LockedPropertyGroup(this);
    }

    /// <summary>
    /// Sets a pointer property for this property group with an optional cleanup callback.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The pointer value to set for the property.</param>
    /// <param name="cleanup">An optional cleanup callback to be invoked when the property is no longer needed.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, nint value, PointerCleanupCallback? cleanup)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (cleanup is null)
            {
                CallbacksInstances.PointerCleanup = null;
                if (!Sdl.SetPointerPropertyWithCleanup(ID, namePtr, (void*)value, null, null))
                {
                    throw new InvalidOperationException(
                        $"Failed to set pointer property '{name}' to '0x{value:x16}': {Sdl.GetError()}."
                    );
                }
            }
            else
            {
                CallbacksInstances.PointerCleanup = cleanup;
                if (
                    !Sdl.SetPointerPropertyWithCleanup(
                        ID,
                        namePtr,
                        (void*)value,
                        &PropertyPointerCleanupHandler,
                        (void*)GCHandle.ToIntPtr(_callbacksHandle)
                    )
                )
                {
                    throw new InvalidOperationException(
                        $"Failed to set pointer property '{name}' to '0x{value:x16}': {Sdl.GetError()}."
                    );
                }
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a pointer property for this property group with an optional cleanup callback.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The pointer value to set for the property.</param>
    /// <param name="cleanup">An optional cleanup callback to be invoked when the property is no longer needed.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(
        string name,
        nint value,
        PointerCleanupCallback? cleanup,
        out string? error
    )
    {
        try
        {
            SetProperty(name, value, cleanup);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a pointer property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The pointer value to set for the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, nint value)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (!Sdl.SetPointerProperty(ID, namePtr, (void*)value))
            {
                throw new InvalidOperationException(
                    $"Failed to set pointer property '{name}' to '0x{value:x16}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a pointer property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The pointer value to set for the property.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(string name, nint value, out string? error)
    {
        try
        {
            SetProperty(name, value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a string property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The string value to set for the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, string? value)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        var valuePtr = value is null ? null : (byte*)Marshal.StringToCoTaskMemUTF8(value);
        try
        {
            if (!Sdl.SetStringProperty(ID, namePtr, valuePtr))
            {
                throw new InvalidOperationException(
                    $"Failed to set string property '{name}' to '{value}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            if (valuePtr is not null)
            {
                Marshal.FreeCoTaskMem((nint)valuePtr);
            }

            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a string property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The string value to set for the property.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(string name, string? value, out string? error)
    {
        try
        {
            SetProperty(name, value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a number property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The number value to set for the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, long value)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (!Sdl.SetNumberProperty(ID, namePtr, value))
            {
                throw new InvalidOperationException(
                    $"Failed to set number property '{name}' to '{value}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a number property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The number value to set for the property.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(string name, long value, out string? error)
    {
        try
        {
            SetProperty(name, value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a float property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The float value to set for the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, float value)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (!Sdl.SetFloatProperty(ID, namePtr, value))
            {
                throw new InvalidOperationException(
                    $"Failed to set float property '{name}' to '{value}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a float property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The float value to set for the property.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(string name, float value, out string? error)
    {
        try
        {
            SetProperty(name, value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a boolean property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The boolean value to set for the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if setting the property fails.</exception>
    public unsafe void SetProperty(string name, bool value)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (!Sdl.SetBooleanProperty(ID, namePtr, value))
            {
                throw new InvalidOperationException(
                    $"Failed to set boolean property '{name}' to '{value}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to set a boolean property for this property group.
    /// </summary>
    /// <param name="name">The name of the property to set.</param>
    /// <param name="value">The boolean value to set for the property.</param>
    /// <param name="error">Outputs the error message if setting the property fails.</param>
    /// <returns><see langword="true" /> if the property was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetProperty(string name, bool value, out string? error)
    {
        try
        {
            SetProperty(name, value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Checks if this property group has a property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property to check.</param>
    /// <returns><see langword="true" /> if the property exists; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe bool HasProperty(string name)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.HasProperty(ID, namePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets the type of the property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <returns>The type of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe PropertyType GetPropertyType(string name)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.GetPropertyType(ID, namePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets a pointer property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The default value to return if the property is not set.</param>
    /// <returns>The pointer value of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe nint GetPointerProperty(string name, nint defaultValue = 0)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return (nint)Sdl.GetPointerProperty(ID, namePtr, (void*)defaultValue);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets a string property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The default value to return if the property is not set.</param>
    /// <returns>The string value of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe string? GetStringProperty(string name, string? defaultValue = null)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        var defaultValuePtr = defaultValue is null
            ? null
            : (byte*)Marshal.StringToCoTaskMemUTF8(defaultValue);
        try
        {
            return Marshal.PtrToStringUTF8(
                (nint)Sdl.GetStringProperty(ID, namePtr, defaultValuePtr)
            );
        }
        finally
        {
            if (defaultValuePtr is not null)
            {
                Marshal.FreeCoTaskMem((nint)defaultValuePtr);
            }

            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets a numeric property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The default value to return if the property is not set.</param>
    /// <returns>The numeric value of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe long GetNumberProperty(string name, long defaultValue = 0)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.GetNumberProperty(ID, namePtr, defaultValue);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets a float property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The default value to return if the property is not set.</param>
    /// <returns>The float value of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe float GetFloatProperty(string name, float defaultValue = 0)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.GetFloatProperty(ID, namePtr, defaultValue);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Gets a boolean property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The default value to return if the property is not set.</param>
    /// <returns>The boolean value of the property.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public unsafe bool GetBooleanProperty(string name, bool defaultValue = false)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            return Sdl.GetBooleanProperty(ID, namePtr, defaultValue);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Clears the property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the property could not be cleared.</exception>
    public unsafe void ClearProperty(string name)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var namePtr = (byte*)Marshal.StringToCoTaskMemUTF8(name);
        try
        {
            if (!Sdl.ClearProperty(ID, namePtr))
            {
                throw new InvalidOperationException(
                    $"Failed to clear property '{name}': {Sdl.GetError()}."
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)namePtr);
        }
    }

    /// <summary>
    /// Tries to clear the property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="error">The error message if the property could not be cleared.</param>
    /// <returns><see langword="true" /> if the property was cleared successfully; otherwise, <see langword="false" />.</returns>
    public bool TryClearProperty(string name, out string? error)
    {
        try
        {
            ClearProperty(name);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Enumerates all properties in the property group.
    /// </summary>
    /// <param name="callback">The callback to invoke for each property.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the properties could not be enumerated.</exception>
    public unsafe void EnumerateProperties(EnumeratePropertiesCallback callback)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(callback);
        if (
            !Sdl.EnumerateProperties(
                ID,
                &EnumeratePropertiesHandler,
                (void*)GCHandle.ToIntPtr(_callbacksHandle)
            )
        )
        {
            throw new InvalidOperationException(
                $"Failed to enumerate properties: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Tries to enumerate all properties in the property group.
    /// </summary>
    /// <param name="callback">The callback to invoke for each property.</param>
    /// <param name="error">The error message if the properties could not be enumerated.</param>
    /// <returns><see langword="true" /> if the properties were enumerated successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TryEnumerateProperties(EnumeratePropertiesCallback callback, out string? error)
    {
        try
        {
            EnumerateProperties(callback);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets the name of the property group.
    /// </summary>
    /// <param name="value">The name to set.</param>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the name could not be set.</exception>
    public void SetName(string? value)
    {
        ThrowIfDisposed();
        SetProperty(Encoding.UTF8.GetString(Sdl.PropNameString), value);
    }

    /// <summary>
    /// Tries to set the name of the property group.
    /// </summary>
    /// <param name="value">The name to set.</param>
    /// <param name="error">The error message if the name could not be set.</param>
    /// <returns><see langword="true" /> if the name was set successfully; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ObjectDisposedException">Thrown if this property group has been disposed.</exception>
    public bool TrySetName(string? value, out string? error)
    {
        try
        {
            SetName(value);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Sets a property with the specified name, value, and optional cleanup callback.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The value of the property.</param>
    /// <param name="cleanup">The optional cleanup callback for the property.</param>
    internal void SetProperty(
        ReadOnlySpan<byte> name,
        nint value,
        PointerCleanupCallback? cleanup
    ) => SetProperty(Encoding.UTF8.GetString(name), value, cleanup);

    /// <summary>
    /// Sets a property with the specified name and value.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The value of the property.</param>
    internal void SetProperty(ReadOnlySpan<byte> name, nint value) =>
        SetProperty(Encoding.UTF8.GetString(name), value);

    /// <summary>
    /// Sets a property with the specified name and string value.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The string value of the property.</param>
    internal void SetProperty(ReadOnlySpan<byte> name, string? value) =>
        SetProperty(Encoding.UTF8.GetString(name), value);

    /// <summary>
    /// Sets a property with the specified name and numeric value.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The numeric value of the property.</param>
    internal void SetProperty(ReadOnlySpan<byte> name, long value) =>
        SetProperty(Encoding.UTF8.GetString(name), value);

    /// <summary>
    /// Sets a property with the specified name and floating-point value.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The floating-point value of the property.</param>
    internal void SetProperty(ReadOnlySpan<byte> name, float value) =>
        SetProperty(Encoding.UTF8.GetString(name), value);

    /// <summary>
    /// Sets a property with the specified name and boolean value.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="value">The boolean value of the property.</param>
    internal void SetProperty(ReadOnlySpan<byte> name, bool value) =>
        SetProperty(Encoding.UTF8.GetString(name), value);

    /// <summary>
    /// Gets a pointer property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="defaultValue">The default value to return if the property is not found.</param>
    internal nint GetPointerProperty(ReadOnlySpan<byte> name, nint defaultValue = 0) =>
        GetPointerProperty(Encoding.UTF8.GetString(name), defaultValue);

    /// <summary>
    /// Gets a string property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="defaultValue">The default value to return if the property is not found.</param>
    internal string? GetStringProperty(ReadOnlySpan<byte> name, string? defaultValue = null) =>
        GetStringProperty(Encoding.UTF8.GetString(name), defaultValue);

    /// <summary>
    /// Gets a numeric property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="defaultValue">The default value to return if the property is not found.</param>
    internal long GetNumberProperty(ReadOnlySpan<byte> name, long defaultValue = 0) =>
        GetNumberProperty(Encoding.UTF8.GetString(name), defaultValue);

    /// <summary>
    /// Gets a floating-point property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="defaultValue">The default value to return if the property is not found.</param>
    internal float GetFloatProperty(ReadOnlySpan<byte> name, float defaultValue = 0) =>
        GetFloatProperty(Encoding.UTF8.GetString(name), defaultValue);

    /// <summary>
    /// Gets a boolean property with the specified name.
    /// </summary>
    /// <param name="name">The name of the property, as a UTF-8 encoded byte span.</param>
    /// <param name="defaultValue">The default value to return if the property is not found.</param>
    internal bool GetBooleanProperty(ReadOnlySpan<byte> name, bool defaultValue = false) =>
        GetBooleanProperty(Encoding.UTF8.GetString(name), defaultValue);

    private static void AllocateCallbacks() =>
        _callbacksHandle = GCHandle.Alloc(CallbacksInstances);

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void PropertyPointerCleanupHandler(void* userdata, void* value)
    {
        if (userdata is null)
        {
            return;
        }

        try
        {
            var handle = GCHandle.FromIntPtr((nint)userdata);
            if (handle.Target is not Callbacks callbacks)
            {
                return;
            }

            callbacks.PointerCleanup?.Invoke((nint)value);
        }
        catch
        {
            // Ignore exceptions during unmanaged calls
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void EnumeratePropertiesHandler(
        void* userdata,
        Sdl.PropertiesID props,
        byte* name
    )
    {
        if (userdata is null)
        {
            return;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not Callbacks callbacks)
        {
            return;
        }

        callbacks.EnumerateProperties?.Invoke(Marshal.PtrToStringUTF8((nint)name) ?? string.Empty);
    }

    private sealed class Callbacks
    {
        public PointerCleanupCallback? PointerCleanup { get; set; }
        public EnumeratePropertiesCallback? EnumerateProperties { get; set; }
    }
}
