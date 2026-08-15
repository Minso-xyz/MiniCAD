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

        public bool Contains_UsingArea(Point point, double tolerance)
        {
            Triangle PAB = new Triangle(A, B, point);
            Triangle PBC = new Triangle(point, B, C);
            Triangle PCA = new Triangle(point, C, A);
            double sumArea = PAB.Area() + PBC.Area() + PCA.Area();

            //return Area() == PAB.Area() + PBC.Area() + PCA.Area();  // if the total area is equal to the sum of 3 triangles, true
            return Math.Abs(Area() - sumArea) <= tolerance;
        }

        public bool Contains(Point point, double tolerance)
        {
            // Vectors of the triangle
            Vector AB = A.VectorTo(B);
            Vector AP = A.VectorTo(point);
            Vector AC = A.VectorTo(C);
            Vector BC = B.VectorTo(C);
            Vector BP = B.VectorTo(point);
            Vector BA = B.VectorTo(A);
            Vector CA = C.VectorTo(A);
            Vector CP = C.VectorTo(point);
            Vector CB = C.VectorTo(B);

            // Calculate the cross products
            double cp_AB_AP = AB.Cross(AP);
            double cp_AB_AC = AB.Cross(AC);
            double cp_BC_BP = BC.Cross(BP);
            double cp_BC_BA = BC.Cross(BA);
            double cp_CA_CP = CA.Cross(CP);
            double cp_CA_CB = CA.Cross(CB);

            // Check if Point is in the same direction to each case
            bool sameSide_P_C_AB = false;
            bool sameSide_P_A_BC = false;
            bool sameSide_P_B_CA = false;

            // return 'True' only if all the 3 cases are true
            if ((cp_AB_AP <= 0 && cp_AB_AC <= 0) || (cp_AB_AP > 0 && cp_AB_AC > 0)) sameSide_P_C_AB = true;
            if ((cp_BC_BP <= 0 && cp_BC_BA <= 0) || (cp_BC_BP > 0 && cp_BC_BA > 0)) sameSide_P_A_BC = true;
            if ((cp_CA_CP <= 0 && cp_CA_CB <= 0) || (cp_CA_CP > 0 && cp_CA_CB > 0)) sameSide_P_B_CA = true;

            return sameSide_P_C_AB && sameSide_P_A_BC && sameSide_P_B_CA;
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
