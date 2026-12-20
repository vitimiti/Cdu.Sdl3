using System.Drawing;
using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="RectangleF"/> structure.
/// </summary>
public static class RectangleFExtensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="RectangleF"/> structure.
    /// </summary>
    /// <param name="r">The rectangle to extend.</param>
    extension(RectangleF r)
    {
        /// <summary>
        /// Tries to enclose the specified points within a rectangle.
        /// </summary>
        /// <param name="points">The points to enclose.</param>
        /// <param name="result">The resulting rectangle that encloses the points.</param>
        /// <returns><see langword="true"/> if the points were successfully enclosed; otherwise, <see langword="false"/>.</returns>
        public static unsafe bool TryEnclosePoints(
            ReadOnlySpan<PointF> points,
            out RectangleF result
        )
        {
            fixed (PointF* pointsPtr = points)
            {
                if (
                    !Sdl.GetRectEnclosingPointsFloat(
                        (Sdl.FPoint*)pointsPtr,
                        points.Length,
                        null,
                        out var res
                    )
                )
                {
                    result = default;
                    return false;
                }

                result = new RectangleF(res.X, res.Y, res.W, res.H);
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
            ReadOnlySpan<PointF> points,
            RectangleF clip,
            out RectangleF result
        )
        {
            var sdlClip = new Sdl.FRect
            {
                X = clip.X,
                Y = clip.Y,
                W = clip.Width,
                H = clip.Height,
            };

            fixed (PointF* pointsPtr = points)
            {
                if (
                    !Sdl.GetRectEnclosingPointsFloat(
                        (Sdl.FPoint*)pointsPtr,
                        points.Length,
                        &sdlClip,
                        out var res
                    )
                )
                {
                    result = default;
                    return false;
                }

                result = new RectangleF(res.X, res.Y, res.W, res.H);
                return true;
            }
        }

        /// <summary>
        /// Converts the rectangle to a <see cref="RectangleF"/>.
        /// </summary>
        /// <returns>A <see cref="RectangleF"/> representation of the rectangle.</returns>
        public RectangleF ToRectangleFF() =>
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
            (PointF P1, PointF P2) line,
            out (PointF P1, PointF P2) intersection
        )
        {
            var x1 = line.P1.X;
            var y1 = line.P1.Y;
            var x2 = line.P2.X;
            var y2 = line.P2.Y;

            var sdlR = new Sdl.FRect
            {
                X = r.X,
                Y = r.Y,
                W = r.Width,
                H = r.Height,
            };

            if (!Sdl.GetRectAndLineIntersectionFloat(in sdlR, ref x1, ref y1, ref x2, ref y2))
            {
                intersection = default;
                return false;
            }

            intersection = (new PointF(x1, y1), new PointF(x2, y2));
            return true;
        }
    }
}
