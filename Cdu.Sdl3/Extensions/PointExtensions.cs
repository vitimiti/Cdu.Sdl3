using System.Drawing;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="Point"/> struct.
/// </summary>
public static class PointExtensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="Point"/> struct.
    /// </summary>
    /// <param name="p">The point for which to add the extensions.</param>
    extension(Point p)
    {
        /// <summary>
        /// Gets the display that contains the specified point.
        /// </summary>
        /// <returns>The display that contains the specified point.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the display for the point could not be determined.</exception>
        public Display GetDisplay()
        {
            var id = Sdl.GetDisplayForPoint(new Sdl.Point { X = p.X, Y = p.Y });
            return id == 0
                ? throw new InvalidOperationException(
                    $"Failed to get display for point: {Sdl.GetError()}."
                )
                : new Display(id);
        }

        /// <summary>
        /// Tries to get the display that contains the specified point.
        /// </summary>
        /// <param name="display">The display that contains the specified point if successful; otherwise, <see langword="null"/>.</param>
        /// <param name="error">The error message if the operation failed; otherwise, <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if the display was successfully determined; otherwise, <see langword="false"/>.</returns>
        public bool TryGetDisplay(out Display? display, out string? error)
        {
            try
            {
                display = p.GetDisplay();
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                display = null;
                error = ex.Message;
                return false;
            }
        }
    }
}
