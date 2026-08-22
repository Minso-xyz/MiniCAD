using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class Line : Curve
    {
        public Point Start { get; }
        public Point End { get; } 

        //public double Length { get; } 

        public Line(Point start, Point end)
        {
            Start = start;
            End = end;
        }

        public Boolean IsPointOnInfiniteLine(Point point, double tolerance)
        {
            Boolean result = false;

            Vector StartToEnd = Start.VectorTo(End);
            Vector StartToPoint = Start.VectorTo(point);
            if (Math.Abs(StartToEnd.Cross(StartToPoint)) <= tolerance) result = true;

            //double a = (End.Y - Start.Y) / (End.X - Start.X);
            //double b = Start.Y - ((End.Y - Start.Y) / (End.X - Start.X)) * Start.X;
            //if (tolerance >= Math.Abs(a * point.X + b - point.Y))
            //    result = true;

            return result;
        }

        public Boolean IsPointInsideBoundBox(Point point)
        {
            Boolean result = false;

            double minX = Math.Min(Start.X, End.X);
            double maxX = Math.Max(Start.X, End.X);
            double minY = Math.Min(Start.Y, End.Y);
            double maxY = Math.Max(Start.Y, End.Y);

            if ((maxX >= point.X) && (minX <= point.X) && (maxY >= point.Y) && (minY <= point.Y))
                return true;

            return result;
        }

        public Boolean Contains(Point point, double tolerance)
        {
            bool result = false;
            bool isPointOnInfiniteLine = IsPointOnInfiniteLine(point, tolerance);
            bool isPointInsideBoundBox = IsPointInsideBoundBox(point);

            if (isPointOnInfiniteLine && isPointInsideBoundBox)
                result = true;
            return result;
        }

        public Line Reverse() => new Line(End, Start);

        public double LengthOld(Line line1, Line line2)
        {
            double dx = line2.Start.X - line1.Start.X;
            double dy = line2.End.Y - line1.End.Y;
            double length = Math.Sqrt((dx * dx) + (dy * dy));
            return length;
        }

        public double Length => Start.DistanceTo(End);

        public Point MidPoint => new Point((End.X + Start.X)/2, (End.Y + Start.Y)/2);



        public override string ToString()
        {
            return $"Line : Start=({Start.X}, {Start.Y}) -> End=({End.X}, {End.Y}) \nLength : {Math.Round(Length,3).ToString()}\n";
        }

        public Line TranslateOld(double dx, double dy)
        {
            Line lineTranslated;
            double startX, startY, endX, endY;   // Translated points
            Point startTranslated, endTranslated;

            startX = Start.X + dx;
            startY = Start.Y + dy;
            endX = End.X + dx;
            endY = End.Y + dy;

            startTranslated = new Point(startX, startY);
            endTranslated = new Point(endX, endY);

            lineTranslated = new Line(startTranslated, endTranslated);
            return lineTranslated;
        }

        public Line Translate(double dx, double dy)
        {
            Point newStart = Start.Translate(dx, dy);
            Point newEnd = End.Translate(dx, dy);

            return new Line(newStart, newEnd);
        }

        //public Vector Direction() => Start.VectorTo(End);

        public Vector Direction() => End - Start;

        //public Line Rotate(double angleDegree)   // TO BE REFACTORED - USE "Point.RotateAroundOrigin"
        //{
        //    double angleRadian = angleDegree * Math.PI / 180;
        //    double cos = Math.Cos(angleRadian);
        //    double sin = Math.Sin(angleRadian);

        //    double startX = Start.X * cos - Start.Y * sin;
        //    double startY = Start.X * sin + Start.Y * cos;
        //    double EndX = End.X * cos - End.Y * sin;
        //    double EndY = End.X * sin + End.Y * cos;

        //    Point StartNew = new Point(startX, startY);
        //    Point EndNew = new Point(EndX, EndY);

        //    return new Line(StartNew, EndNew);
        //}

        public Line Rotate(double angleDegree)
        {
            return new Line(
                Start.RotateAroundOrigin(angleDegree),
                End.RotateAroundOrigin(angleDegree));
        }

        public BoundingBox GetBoundingBox()
        {
            double minX = Math.Min(Start.X, End.X);
            double minY = Math.Min(Start.Y, End.Y);
            double maxX = Math.Max(Start.X, End.X);
            double maxY = Math.Max(Start.Y, End.Y);

            Point PtMin = new Point(minX, minY);
            Point PtMax = new Point(maxX, maxY);

            return new BoundingBox(PtMin, PtMax);
        }

    }
}
