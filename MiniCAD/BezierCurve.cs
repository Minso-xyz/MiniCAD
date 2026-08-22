using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class BezierCurve : Curve
    {
        public Point P0 { get; }
        public Point P1 { get; }
        public Point P2 { get; }
        public Point P3 { get; }
        public Point P4 { get; }


        // Linear Bezier - 1st degree
        public BezierCurve(
            Point p0,
            Point p1)
        {
            P0 = p0;
            P1 = p1;
        }

        // Quadratic Bezier - 2nd degree
        public BezierCurve(
            Point p0,
            Point p1,
            Point p2)
        {
            P0 = p0;
            P1 = p1;
            P2 = p2;
        }

        // Cubic Bezier - 3rd degree
        public BezierCurve(
            Point p0, 
            Point p1, 
            Point p2, 
            Point p3)
        {
            P0 = p0;
            P1 = p1;
            P2 = p2;
            P3 = p3;
        }

        // Quartic Bezier - 4th degree
        public BezierCurve(
            Point p0,
            Point p1,
            Point p2,
            Point p3,
            Point p4)
        {
            P0 = p0;
            P1 = p1;
            P2 = p2;
            P3 = p3;
            p4 = p4;
        }

        public Point Evaluate_LinearBezier(double t)
        {
            return
                P0 * (1 - t) +
                P1 * t;
        }

        public Point Evaluate_QuadraticBezier(double t)
        {
            double t1 = (1 - t);

            return
                P0 * (t1 * t1) +
                P1 * (2 * t1 * t) +
                P2 * (t * t);
        }

        public Point Evaluate_CubicBezier(double t)
        {
            double t1 = (1 - t);

            return
                P0 * (t1 * t1 * t1) +
                P1 * (3 * t1 * t1 * t) +
                P2 * (3 * t1 * t * t) +
                P3 * (t * t * t);
        }

        public Point Evaluate_QuarticBezier(double t)
        {
            double t1 = (1 - t);

            return
                P0 * (t1 * t1 * t1 * t1) +
                P1 * (4 * t1 * t1 * t1 * t) +
                P2 * (6 * t1 * t1 * t * t) +
                P3 * (4 * t1 * t * t * t) +
                P4 * (t * t * t * t);
        }

        public List<Point> Tessellate(int segmentCount)
        {
            List<Point> points = new List<Point>();

            for (int i = 0; i <= segmentCount; i++)
            {
                double t = (double)i / segmentCount;
                points.Add(Evaluate_CubicBezier(t));
            }
            return points;
        }
    }
}
