using System.Runtime.InteropServices;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Provides utility methods for interacting with the primary selection (clipboard).
/// </summary>
public static unsafe class PrimarySelection
{
    /// <summary>
    /// Gets a value indicating whether the primary selection currently has text.
    /// </summary>
    public static bool HasText => Sdl.HasPrimarySelectionText();

    /// <summary>
    /// Sets the text of the primary selection.
    /// </summary>
    /// <param name="text">The text to set in the primary selection.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the primary selection text could not be set.</exception>
    public static void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var textPtr = (byte*)Marshal.StringToCoTaskMemUTF8(text);
        try
        {
            if (!Sdl.SetPrimarySelectionText(textPtr))
            {
                throw new InvalidOperationException(
                    $"Unable to set the primary selection text to '{text}': {Sdl.GetError()}"
                );
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)textPtr);
        }
    }

    /// <summary>
    /// Gets the text of the primary selection.
    /// </summary>
    /// <returns>The text of the primary selection.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the primary selection text could not be retrieved.</exception>
    public static string GetText()
    {
        var textPtr = Sdl.GetPrimarySelectionText();
        if (textPtr is null)
        {
            throw new InvalidOperationException(
                $"Unable to get the primary selection text: {Sdl.GetError()}"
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
}
