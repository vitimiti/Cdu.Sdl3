using System.Drawing;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Video;

namespace Cdu.Sdl3.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="Rectangle"/> struct.
/// </summary>
public static class RectangleExtensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="Rectangle"/> struct.
    /// </summary>
    /// <param name="r">The rectangle instance.</param>
    extension(Rectangle r)
    {
        /// <summary>
        /// Tries to enclose the specified points within a rectangle.
        /// </summary>
        /// <param name="points">The points to enclose.</param>
        /// <param name="result">The resulting rectangle that encloses the points.</param>
        /// <returns><see langword="true"/> if the points were successfully enclosed; otherwise, <see langword="false"/>.</returns>
        public static unsafe bool TryEnclosePoints(ReadOnlySpan<Point> points, out Rectangle result)
        {
            var sdlPoints = new Sdl.Point[points.Length];
            for (var i = 0; i < points.Length; i++)
            {
                sdlPoints[i].X = points[i].X;
                sdlPoints[i].Y = points[i].Y;
            }

            fixed (Sdl.Point* pointsPtr = sdlPoints)
            {
                if (!Sdl.GetRectEnclosingPoints(pointsPtr, points.Length, null, out var res))
                {
                    result = default;
                    return false;
                }

                result = FromRect(res);
                return true;
            }
        }

        /// <summary>
        /// Tries to enclose the specified points within a rectangle, considering a clipping rectangle.
        /// </summary>
        /// <param name="points">The points to enclose.</param>
        /// <param name="clip">The clipping rectangle.</param>
        /// <param name="result">The resulting rectangle that encloses the points within the clip.</param>
        /// <returns><see langword="true"/> if the points were successfully enclosed; otherwise, <see langword="false"/>.</returns>
        public static unsafe bool TryEnclosePoints(
            ReadOnlySpan<Point> points,
            Rectangle clip,
            out Rectangle result
        )
        {
            var sdlClip = new Sdl.Rect
            {
                X = clip.X,
                Y = clip.Y,
                W = clip.Width,
                H = clip.Height,
            };

            var sdlPoints = new Sdl.Point[points.Length];
            for (var i = 0; i < points.Length; i++)
            {
                sdlPoints[i].X = points[i].X;
                sdlPoints[i].Y = points[i].Y;
            }

            fixed (Sdl.Point* pointsPtr = sdlPoints)
            {
                if (!Sdl.GetRectEnclosingPoints(pointsPtr, points.Length, &sdlClip, out var res))
                {
                    result = default;
                    return false;
                }

                result = FromRect(res);
                return true;
            }
        }

        /// <summary>
        /// Converts the rectangle to a <see cref="RectangleF"/>.
        /// </summary>
        /// <returns>A <see cref="RectangleF"/> representation of the rectangle.</returns>
        public RectangleF ToRectangleF() =>
            new()
            {
                X = r.X,
                Y = r.Y,
                Width = r.Width,
                Height = r.Height,
            };

        /// <summary>
        /// Tries to find the intersection of the rectangle with a line segment.
        /// </summary>
        /// <param name="line">The line segment defined by two points.</param>
        /// <param name="intersection">The intersection points of the line with the rectangle.</param>
        /// <returns><see langword="true"/> if the line intersects the rectangle; otherwise, <see langword="false"/>.</returns>
        public bool TryIntersectLine(
            (Point P1, Point P2) line,
            out (Point P1, Point P2) intersection
        )
        {
            var x1 = line.P1.X;
            var y1 = line.P1.Y;
            var x2 = line.P2.X;
            var y2 = line.P2.Y;

            var sdlR = new Sdl.Rect
            {
                X = r.X,
                Y = r.Y,
                W = r.Width,
                H = r.Height,
            };

            if (!Sdl.GetRectAndLineIntersection(in sdlR, ref x1, ref y1, ref x2, ref y2))
            {
                intersection = default;
                return false;
            }

            intersection = (new Point(x1, y1), new Point(x2, y2));
            return true;
        }

        public Display GetDisplay()
        {
            var id = Sdl.GetDisplayForRect(r.ToRect());
            return id == 0
                ? throw new InvalidOperationException(
                    $"Failed to get display for rectangle: {Sdl.GetError()}."
                )
                : new Display(id);
        }

        public bool TryGetDisplay(out Display? display, out string? error)
        {
            try
            {
                display = r.GetDisplay();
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

        /// <summary>
        /// Converts the rectangle to an SDL rectangle.
        /// </summary>
        /// <returns>An <see cref="Sdl.Rect"/> representation of the rectangle.</returns>
        internal Sdl.Rect ToRect() =>
            new()
            {
                X = r.X,
                Y = r.Y,
                W = r.Width,
                H = r.Height,
            };

        /// <summary>
        /// Creates a <see cref="Rectangle"/> from an SDL rectangle.
        /// </summary>
        /// <param name="rect">The SDL rectangle to convert.</param>
        /// <returns>A <see cref="Rectangle"/> representation of the SDL rectangle.</returns>
        internal static Rectangle FromRect(Sdl.Rect rect) =>
            new()
            {
                X = rect.X,
                Y = rect.Y,
                Width = rect.W,
                Height = rect.H,
            };
    }
}
