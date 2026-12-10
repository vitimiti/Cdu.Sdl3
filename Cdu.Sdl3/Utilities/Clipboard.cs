using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Provides utility methods for interacting with the system clipboard.
/// </summary>
public static unsafe class Clipboard
{
    private static readonly UTF8Encoding StrictUtf8 = new(
        encoderShouldEmitUTF8Identifier: false,
        throwOnInvalidBytes: true
    );

    /// <summary>
    /// Gets a value indicating whether the clipboard currently has text.
    /// </summary>
    public static bool HasText => Sdl.HasClipboardText();

    /// <summary>
    /// Sets the text of the clipboard.
    /// </summary>
    /// <param name="text">The text to set in the clipboard.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the clipboard text could not be set.</exception>
    public static void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var textPtr = (byte*)Marshal.StringToCoTaskMemUTF8(text);
        try
        {
            if (!Sdl.SetClipboardText(textPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to set the clipboard text to '{text}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)textPtr);
        }
    }

    /// <summary>
    /// Gets the text of the clipboard.
    /// </summary>
    /// <returns>The text of the clipboard.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the clipboard text could not be retrieved.</exception>
    public static string GetText()
    {
        var textPtr = Sdl.GetClipboardText();
        if (textPtr is null)
        {
            throw new InvalidOperationException(
                $"Unable to get the clipboard text: {Sdl.GetError()}"
            );
        }

        try
        {
            return Marshal.PtrToStringUTF8((nint)textPtr) ?? string.Empty;
        }
        finally
        {
            Sdl.Free(textPtr);
        }
    }

    /// <summary>
    /// Sets the clipboard data with the specified MIME types and corresponding byte arrays.
    /// </summary>
    /// <param name="data">A dictionary containing MIME types and their corresponding byte arrays.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="data"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the SDL video subsystem is not initialized or if the clipboard data could not be set.</exception>
    /// <exception cref="ArgumentException">Thrown if no MIME types or invalid MIME types are provided in <paramref name="data"/>.</exception>
    public static void SetData(IReadOnlyDictionary<string, byte[]> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (Sdl.WasInit(Sdl.InitFlags.Video) == 0)
        {
            throw new InvalidOperationException(
                "The SDL video subsystem must be initialised first."
            );
        }

        var offer = new ClipboardOffer();
        try
        {
            foreach (var (mimeType, bytes) in data)
            {
                ValidateMimeType(mimeType);
                ArgumentNullException.ThrowIfNull(bytes);
                offer.Add(mimeType, bytes);
            }

            if (offer.Count == 0)
            {
                throw new ArgumentException("At least one MIME type is required.", nameof(data));
            }

            var mimeTypes = offer.GetMimeTypes();
            offer.Root();
            var success = false;
            try
            {
                fixed (nint* mimeTypesPtr = mimeTypes)
                {
                    success = Sdl.SetClipboardData(
                        &ClipboardDataHandler,
                        &CleanupHandler,
                        offer.UserData,
                        (byte**)mimeTypesPtr,
                        (nuint)mimeTypes.Length
                    );
                }
            }
            catch
            {
                offer.Release();
                throw;
            }

            if (success)
            {
                return;
            }

            var error = Sdl.GetError();
            if (Sdl.ClearClipboardData())
            {
                offer.Release();
                throw new InvalidOperationException($"Unable to set clipboard data: {error}.");
            }

            var clearError = Sdl.GetError();
            if (Sdl.WasInit(Sdl.InitFlags.Video) == 0)
            {
                offer.Release();
            }

            throw new InvalidOperationException(
                $"Unable to set the clipboard data: {error}. Unable to clear clipboard data: {clearError}."
            );
        }
        catch
        {
            if (!offer.IsRooted)
            {
                offer.Release();
            }

            throw;
        }
    }

    /// <summary>
    /// Clears the clipboard data.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the clipboard data could not be cleared.</exception>
    public static void ClearData()
    {
        if (!Sdl.ClearClipboardData())
        {
            throw new InvalidOperationException(
                $"Unable to clear clipboard data: {Sdl.GetError()}."
            );
        }
    }

    /// <summary>
    /// Checks if the clipboard has data for the specified MIME type.
    /// </summary>
    /// <param name="mimeType">The MIME type to check for.</param>
    /// <returns><see langword="true"/> if the clipboard has data for the specified MIME type; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="mimeType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="mimeType"/> is invalid.</exception>
    public static bool HasData(string mimeType)
    {
        ValidateMimeType(mimeType);
        var mimeTypePtr = (byte*)Marshal.StringToCoTaskMemUTF8(mimeType);
        try
        {
            return Sdl.HasClipboardData(mimeTypePtr);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)mimeTypePtr);
        }
    }

    /// <summary>
    /// Gets the clipboard data for the specified MIME type.
    /// </summary>
    /// <param name="mimeType">The MIME type to retrieve data for.</param>
    /// <returns>A byte array containing the clipboard data for the specified MIME type.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="mimeType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="mimeType"/> is invalid.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the clipboard data could not be retrieved.</exception>
    public static byte[] GetData(string mimeType)
    {
        ValidateMimeType(mimeType);
        var mimeTypePtr = (byte*)Marshal.StringToCoTaskMemUTF8(mimeType);
        try
        {
            var dataPtr = Sdl.GetClipboardData(mimeTypePtr, out var size);
            if (dataPtr is null)
            {
                throw new InvalidOperationException(
                    $"Unable to get clipboard data for MIME type '{mimeType}': {Sdl.GetError()}."
                );
            }

            try
            {
                var result = new byte[size];
                Marshal.Copy((nint)dataPtr, result, 0, result.Length);
                return result;
            }
            finally
            {
                Sdl.Free(dataPtr);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)mimeTypePtr);
        }
    }

    /// <summary>
    /// Gets the list of MIME types currently available in the clipboard.
    /// </summary>
    /// <returns>An array of MIME types available in the clipboard.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the clipboard MIME types could not be retrieved.</exception>
    public static string[] GetMimeTypes()
    {
        var mimeTypesPtr = Sdl.GetClipboardMimeTypes(out var count);
        if (mimeTypesPtr is null)
        {
            throw new InvalidOperationException(
                $"Unable to get clipboard MIME types: {Sdl.GetError()}."
            );
        }

        try
        {
            var result = new string[count];
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = Marshal.PtrToStringUTF8((nint)mimeTypesPtr[i]) ?? string.Empty;
            }

            return result;
        }
        finally
        {
            Sdl.Free(mimeTypesPtr);
        }
    }

    private static void ValidateMimeType(string mimeType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
        if (mimeType.Contains('\0'))
        {
            throw new ArgumentException(
                $"The MIME type '{mimeType}' contains a null character, which is not permitted.",
                nameof(mimeType)
            );
        }

        _ = StrictUtf8.GetBytes(mimeType);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void* ClipboardDataHandler(void* userdata, byte* mimeType, nuint* size)
    {
        *size = 0;
        if (mimeType is null)
        {
            return null;
        }

        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is not ClipboardOffer offer)
        {
            return null;
        }

        for (var i = 0; i < offer.Count; i++)
        {
            var entry = offer.Entries[i];
            var supplied = (byte*)entry.Data;
            var requested = mimeType;
            while (*supplied != 0 && *supplied == *requested)
            {
                supplied++;
                requested++;
            }

            if (*supplied == *requested)
            {
                *size = (nuint)entry.Size;
                return (void*)entry.Data;
            }
        }

        return null;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void CleanupHandler(void* userdata)
    {
        var handle = GCHandle.FromIntPtr((nint)userdata);
        if (handle.Target is ClipboardOffer offer)
        {
            offer.Release();
        }
    }

    private sealed class ClipboardOffer
    {
        private GCHandle _handle;
        private bool _released;

        public List<Entry> Entries { get; } = [];
        public int Count => Entries.Count;
        public bool IsRooted => _handle.IsAllocated;
        public void* UserData => (void*)GCHandle.ToIntPtr(_handle);

        public void Add(string mimeType, ReadOnlySpan<byte> data)
        {
            var mimeTypePtr = Marshal.StringToCoTaskMemUTF8(mimeType);
            nint dataPtr = 0;
            try
            {
                dataPtr = Marshal.AllocHGlobal(int.Max(data.Length, 1));
                Marshal.Copy(data.ToArray(), 0, dataPtr, data.Length);
                Entries.Add(new Entry(mimeTypePtr, dataPtr, data.Length));
            }
            catch
            {
                Marshal.FreeCoTaskMem(mimeTypePtr);
                Marshal.FreeHGlobal(dataPtr);
                throw;
            }
        }

        public nint[] GetMimeTypes() => [.. Entries.Select(entry => entry.MimeType)];

        public void Root() => _handle = GCHandle.Alloc(this);

        public void Release()
        {
            if (_released)
            {
                return;
            }

            _released = true;
            foreach (var entry in Entries)
            {
                Marshal.FreeCoTaskMem(entry.MimeType);
                Marshal.FreeHGlobal(entry.Data);
            }

            if (_handle.IsAllocated)
            {
                _handle.Free();
            }
        }

        internal readonly record struct Entry(nint MimeType, nint Data, int Size);
    }
}
