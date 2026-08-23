using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCAD.Geometry
{
    public class Polygon
    {
        public IReadOnlyList<Point> Vertices { get; }

        public Polygon(IEnumerable<Point> vertices)
        {
            Vertices = vertices.ToList();
        }

        public double Perimeter()
        {
            double perimeter = 0;

            for (int i = 0; i < Vertices.Count; i++)
            {
                Point current = Vertices[i];
                Point next = Vertices[(i+1)% Vertices.Count];
                double distance = current.DistanceTo(next);
                perimeter += distance;
            }
            return perimeter;
        }

        public double Area()
        {
            double area = 0;
            for (int i =0; i < Vertices.Count; i++)
            {
                area += 0.5 * Math.Abs((Vertices[i].X * Vertices[(i + 1) % Vertices.Count].Y) - (Vertices[(i + 1) % Vertices.Count].X * Vertices[i].Y));
            }
            return area;
        }

        public Boolean ContainsOld(Point point)
        {
            Boolean result = false;
            double count = 0;
            double y;   // y coordinate; the infinite line where the point is
            Line lineY;

            double Xmin;
            double Xmax;

            for (int i =0; i < Vertices.Count; i++)
            {
                if (Vertices[i].X <= Vertices[(i + 1)%Vertices.Count].X)
                {
                    Xmin = Vertices[i].X;
                    Xmax = Vertices[(i + 1) % Vertices.Count].X;
                }
            }
            return result;
        }

        public List<Point> GetVertices()
        {
            return Vertices.ToList();
        }

        public int Count()
        {
            return Vertices.Count();
        }

    }
}
