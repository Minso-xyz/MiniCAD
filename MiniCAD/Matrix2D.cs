using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    // Stores how to make transformations
    // For example,
    // Matrix2D total = rotation * translation * scale;
    // Point result = total.Transform(point);

    public class Matrix2D
    {
        // HOMOGENOUS COORDINATES 2D
        // M31, M32, M33 are always remains as 0, 0, 1

        public double M11 { get; }
        public double M12 { get; }
        public double M13 { get; }
        public double M21 { get; }
        public double M22 { get; }
        public double M23 { get; }
        public double M31 { get; }
        public double M32 { get; }
        public double M33 { get; }

        public Matrix2D(
            double m11,
            double m12,
            double m13,
            double m21,
            double m22,
            double m23,
            double m31,
            double m32,
            double m33)
        {
            M11 = m11;
            M12 = m12;
            M13 = m13;
            M21 = m21;
            M22 = m22;
            M23 = m23;
            M31 = m31;
            M32 = m32;
            M33 = m33;
        }

        public static Matrix2D Identity => new Matrix2D(1, 0, 0, 0, 1, 0, 0, 0, 1);

        // Counter-clockwise rotation
        public static Matrix2D CreateRotation(double angleDegree)
        {
            double angleRadian = angleDegree * Math.PI / 180;
            double cos = Math.Cos(angleRadian);
            double sin = Math.Sin(angleRadian);

            return new Matrix2D(
                cos, -sin, 0,
                sin, cos, 0,
                0, 0, 1);
        }

        public Point Transform(Point point)
        {
            double x = M11 * point.X + M12 * point.Y + M13;
            double y = M21 * point.X + M22 * point.Y + M23;
            double w = M31 * point.X + M32 * point.Y + M33;
            return new Point(x / w, y / w);   // For now, w = 1
        }

        public static Matrix2D CreateScale(double scaleX, double scaleY)
        {
            return new Matrix2D(
                scaleX, 0, 0,
                0, scaleY, 0,
                0, 0, 1);
        }

        public static Matrix2D CreateScale(double factor)
        {
            return CreateScale(factor, factor);
        }

        public static Matrix2D CreateMirrorX()
        {
            return new Matrix2D(
                1, 0, 0,
                0, -1, 0,
                0, 0, 1);
        }

        public static Matrix2D CreateMirrorY()
        {
            return new Matrix2D(
                -1, 0, 0,
                0, 1, 0,
                0, 0, 1);
        }

        public static Matrix2D CreateTranslation(double dx, double dy)
        {
            return new Matrix2D(
                1, 0, dx,
                0, 1, dy,
                0, 0, 1
                );
        }

        public static Matrix2D operator * (Matrix2D a, Matrix2D b)
        {
            double m11 = a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31;
            double m12 = a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32;
            double m13 = a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33;
            double m21 = a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31;
            double m22 = a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32;
            double m23 = a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33;
            double m31 = a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31;
            double m32 = a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32;
            double m33 = a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33;

            return new Matrix2D (
                m11, m12, m13,
                m21, m22, m23,
                m31, m32, m33);
        }


}
}
