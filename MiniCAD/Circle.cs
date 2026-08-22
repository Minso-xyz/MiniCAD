using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class Circle : Curve
    {
        public Point Center { get; }
        public double Radius { get; }

        public Circle(Point center, double radius)
        {
            Center = center;
            Radius = radius;
        }
        public double Area => Math.PI * Radius * Radius;

        public double Circumference => 2 * Math.PI * Radius;

        public Boolean Contains(Point point, double tolerance)
        {
            Boolean result = false;
            double distanceToCenter = point.DistanceTo(Center);
            if (distanceToCenter <= Radius + tolerance)
                result = true;
            
            return result;
        }

        public Boolean Intersect(Line line)
        {
            Boolean result = false;
            Vector startToEnd = line.Start.VectorTo(line.End);  // AB
            Vector startToCenter = line.Start.VectorTo(Center);   // AC
            //double t = startToCenter.Dot(startToEnd) / startToCenter.Dot(startToCenter);
            double t = startToCenter.Dot(startToEnd) / startToEnd.Dot(startToEnd);  // projection parameter
            Point P = line.Start.Move(startToEnd.Scale(t));
            Vector CenterToP = Center.VectorTo(P);

            if (CenterToP.LengthSquared <= Radius * Radius)
                result = true;
            
            return result;
        }

        public Circle Translate(double dx, double dy) => new Circle(new Point(Center.X + dx, Center.Y + dy), Radius);

        public Circle Rotate(double angleDegree) => new Circle(Center.RotateAroundOrigin(angleDegree), Radius);

        public override string ToString()
        {
            return $"Circle : Center=({Center.X}, {Center.Y}), Radius={Radius}\nArea : {Math.Round(Area,3).ToString()}\n";
        }

        public BoundingBox GetBoundingBox()
        {
            double Xmin = Center.X - Radius;
            double Ymin = Center.Y - Radius;
            double Xmax = Center.X + Radius;
            double Ymax = Center.Y + Radius;

            Point PtMin = new Point(Xmin, Ymin);
            Point PtMax = new Point(Xmax, Ymax);

            return new BoundingBox(PtMin, PtMax);
        }
    }
}
