using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public record Vector(double X, double Y)
    {
        public double Length => Math.Sqrt(LengthSquared);

        public double LengthSquared => (X * X) + (Y * Y);

        public Vector SubtractFrom(Point other) => new Vector(other.X - X, other.Y - Y);

        public Vector Normalize()
        {
            double size = Length;

            if (size == 0)
                throw new InvalidOperationException("Cannot normalize a zero-length vector.");

            return new Vector(X / size, Y / size); ;
        }

        public Vector Scale(double factor) => new Vector(X * factor, Y * factor);
        
        // Dot/Scala product
        public double Dot(Vector other) => (X * other.X) + (Y * other.Y);  // SizeX * SizeY * Cos


        public double Cross(Vector other) => (X * other.Y) - (Y * other.X);

        public double AngleTo(Vector other)
        {
            double cos = Dot(other) / (Length * other.Length);
            cos = Math.Clamp(cos, -1, 1);
            return Math.Acos(cos);                                             
        }

        //public Vector Translate(double dx, double dy) => new Vector(X + dx, Y + dy);

        public static Vector operator +(Vector a, Vector b) 
        {
            return new Vector(
                a.X + b.X,
                a.Y + b.Y);
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(
                a.X-b.X,
                a.Y-b.Y);
        }

        public static Vector operator *(Vector v, double factor)
        {
            return new Vector(
                v.X * factor,
                v.Y * factor);
        }

        public static Vector operator /(Vector v, double factor)
        {
            return new Vector(
                v.X / factor,
                v.Y / factor);
        }
        
    }
}
