using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry;
public record Point(double X, double Y)
{
    public double DistanceTo(Point other)
    {
        double dx = X - other.X;
        double dy = Y - other.Y;

        return Math.Sqrt(dx * dx + dy * dy);
    }

    public Point MidPointWith(Point other)
    {
        double midX = (X + other.X) * 0.5;
        double midY = (Y + other.Y) * 0.5;

        Point midPoint = new Point (midX, midY);

        return midPoint;
    }

    public Point Translate(double dx, double dy)
    {
        Point ptTranslated = new Point(X + dx, Y + dy);
        return ptTranslated;
    }

    public Point RotateAroundOrigin(double angleDegree)
    {
        double angleRadian = angleDegree * Math.PI / 180;
        double cos = Math.Cos(angleRadian);
        double sin = Math.Sin(angleRadian);

        double newX = X * cos - Y * sin;
        double newY = X * sin + Y * cos;

        return new Point(newX, newY);
    }

    public Point MirrorX() => new Point(X, -Y);

    public Point MirrorY() => new Point(-X, Y);

    public override string ToString() => "{X=" + X + ", Y=" + Y + "}";

    public Boolean IsEqualTo(Point other, double tolerance)
    {
        Boolean isEqualX = false;
        Boolean isEqualY = false;
        if (Math.Abs((X-other.X))<=tolerance) isEqualX = true;
        if (Math.Abs((Y-other.Y))<=tolerance) isEqualY = true;

        return isEqualX && isEqualY;
    }

    public double DistanceSquared(Point other)
    {
        double distanceX = X - other.X;
        double distanceY = Y - other.Y;
        double distanceToBeSquared = (distanceX * distanceX) + (distanceY * distanceY);


        double distance = Math.Sqrt((distanceX * distanceX) + (distanceY * distanceY));
        return distance;
    }

    public Vector VectorTo(Point other) => new Vector(other.X - X, other.Y - Y);

    public Point Move(Vector vector) => new Point(X + vector.X, Y + vector.Y);

    public static Point operator +(Point point, Vector vector)
    {
        return new Point(
            point.X + vector.X,
            point.Y + vector.Y);
    }

    public static Vector operator -(Point a, Point b)
    {
        return new Vector(
            a.X - b.X,
            a.Y - b.Y);
    }

    public static Point operator *(Point p, double factor)
    {
        return new Point(
            p.X * factor,
            p.Y * factor);
    }

    public static Point operator *(double factor, Point p)
    {
        return new Point(
            factor * p.X,
            factor * p.Y);
    }

    public static Point operator +(Point p1, Point p2)
    {
        return new Point(
            p1.X + p2.X,
            p1.Y + p2.Y);
    }
 

}

