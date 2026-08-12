using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class BoundingBox
    {
        public Point Min { get; }
        public Point Max { get; }

        public BoundingBox(Point min, Point max)
        {
            Min = min;
            Max = max;
        }

        public Boolean Contains()
        {
            Boolean result = false;
            return result;
        }

        public double Width => Max.X - Min.X;
        public double Height => Max.Y - Min.Y;

        public Point Center => new Point((Min.X + Max.X) / 2, (Min.Y + Max.Y) / 2);

        public BoundingBox UniteTwoBoundingBox(BoundingBox other)
        {
            double Xmin = Math.Min(Min.X, other.Min.X);
            double Ymin = Math.Min(Min.Y, other.Min.Y);
            double Xmax = Math.Max(Max.X, other.Max.X);
            double Ymax = Math.Max(Max.Y, other.Max.Y);

            Point PtMin = new Point(Xmin, Ymin);
            Point PtMax = new Point(Xmax, Ymax);

            return new BoundingBox(PtMin, PtMax);
        }
    }
}


