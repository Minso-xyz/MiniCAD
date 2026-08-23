using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public static class ConvexHull
    {
        public static Polygon Compute(List<Point> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (points.Count < 3)
            {
                throw new ArgumentException("Convex Hull requires at least 3 points.");
            }

            var sorted = points.OrderBy(p => p.X)
                                .ThenBy(p => p.Y)
                                .ToList();

            // Lower convex hull
            List<Point> lower = new List<Point>();
            for (int i = 0; i < sorted.Count; i++)
            {
                Point p = sorted[i];

                while (
                    lower.Count >= 2 &&
                    Cross(
                        lower[lower.Count - 2],
                        lower[lower.Count - 1],
                        p) <= 0)
                {
                    lower.RemoveAt(lower.Count - 1);
                }
                lower.Add(p);
            }

            // Upper convex hull
            List<Point> upper = new List<Point>();
            for (int i = sorted.Count - 1; i >= 0; i--)
            {
                Point p = sorted[i];

                while (
                upper.Count >= 2 &&
                Cross(
                upper[upper.Count - 2],
                upper[upper.Count - 1],
                p) <= 0)
                {
                    upper.RemoveAt(upper.Count - 1);
                }
                upper.Add(p);
            }

            // Remove the duplicated coordinates
            lower.RemoveAt(lower.Count - 1);
            upper.RemoveAt(upper.Count - 1);

            List<Point> result = new List<Point>();
            result.AddRange(lower);
            result.AddRange(upper);

            return new Polygon(result);
        }

        public static double Cross(Point O, Point A, Point B)
        {
            Vector OA = O.VectorTo(A);
            Vector OB = O.VectorTo(B);

            return OA.Cross(OB);
        }
    }
}
