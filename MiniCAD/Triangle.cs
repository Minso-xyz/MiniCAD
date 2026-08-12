using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class Triangle
    {
        public Point A { get; }
        public Point B { get; }
        public Point C { get; }

        public Triangle(Point a, Point b, Point c)
        {
            A = a;
            B = b;
            C = c;
        }

        public double Area()
        {
            Vector ab = A.VectorTo(B);
            Vector ac = A.VectorTo(C);

            return Math.Abs(ab.Cross(ac)) / 2;

        }

        public double Perimeter()
        {
            Line ab = new Line(A, B);
            Line bc = new Line(B,C);
            Line ca = new Line(C,A);

            return ab.Length + bc.Length + ca.Length;
        }

        public Point Centroid() => new Point((A.X + B.X + C.X) / 3, (A.Y + B.Y + C.Y) / 3);

        public bool Contains(Point point)
        {
            Triangle PAB = new Triangle(A, B, point);
            Triangle PBC = new Triangle(point, B, C);
            Triangle PCA = new Triangle(point, C, A);

            return Area() == PAB.Area() + PBC.Area() + PCA.Area();  // if the total area is equal to the sum of 3 triangles, true
        }

        public BoundingBox BoundingBox()
        {
            double Xmin = Math.Min(Math.Min(A.X, B.X), C.X);
            double Xmax = Math.Max(Math.Max(A.X, B.X), C.X);
            double Ymin = Math.Min(Math.Min(A.Y, B.Y), C.Y);
            double Ymax = Math.Max(Math.Max(A.Y, B.Y), C.Y);

            Point min = new Point (Xmin, Ymin);
            Point max = new Point (Xmax, Ymax);

            return new BoundingBox(min, max);
        }
    }
}
