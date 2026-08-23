using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD;
using Xunit;

namespace MiniCAD.Geometry.Tests
{
    public class ConvexHullTests
    {
        [Fact]
        public void CrossTest()
        {
            Point O = new(0, 0);
            Point A = new(10, 0);
            Point B = new(10, 10);

            double cross =
            ConvexHull.Cross(O, A, B);

            Xunit.Assert.True(cross > 0);
        }

        [Fact]
        public void ConvexHullLowerTest()
        {
            Point p0 = new Point(0, 0);
            Point p1 = new Point(2, 3);
            Point p2 = new Point(4, 1);
            Point p3 = new Point(6, 4);
            Point p4 = new Point(8, 0);

            List<Point> points = new List<Point>();
            
            points.Add(p0);
            points.Add(p1);
            points.Add(p2);
            points.Add(p3);
            points.Add(p4);

            Polygon polygon = ConvexHull.Compute(points);
            Assert.Equal(2, polygon.Count());
        }
    }
}
