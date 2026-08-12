using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MiniCAD.Geometry.Tests
{
    public class LineTests
    {
        [Theory]
        [InlineData(0,0,3,4,5)]
        [InlineData(0, 0, 1, 1, 1.414)]
        [InlineData(0, 0, 0, 0, 0)]
        [InlineData(0, 0, -3, -4, 5)]
        public void Length(double x1, double y1, double x2, double y2, double expected)
        {
            Point p1 = new Point(x1, y1);
            Point p2 = new Point(x2, y2);
            Line line = new Line(p1, p2);
            double actual = line.Length;

            Assert.Equal(expected, actual, 0.001);
        }

        [Theory]
        [InlineData(0,0,1,1,0.5,0.5)]
        public void MidPoint(double x1, double y1, double x2, double y2, double expected_x, double expected_y)
        {
            Point p1 = new Point(x1, y1);
            Point p2 = new Point(x2, y2);
            Line line = new Line(p1, p2);
            Point actual = line.MidPoint;

            Assert.Equal(expected_x, actual.X, 0.001);
            Assert.Equal(expected_y, actual.Y, 0.001);
        }

        [Theory]
        [InlineData(0,0,2,2,1,3,1,3,3,5)]
        public void Translate(double x1, double y1, double x2, double y2, double dx, double dy, double expected_start_x, double expected_start_y, double expected_end_x, double expected_end_y)
        {
            Point p1 = new Point(x1, y1);
            Point p2 = new Point(x2, y2);
            Line line = new Line(p1, p2);
            Line actual = line.Translate(dx, dy);

            Assert.Equal(expected_start_x, actual.Start.X);
            Assert.Equal(expected_start_y, actual.Start.Y);
            Assert.Equal(expected_end_x, actual.End.X);
            Assert.Equal(expected_end_y, actual.End.Y);
        }


    }
}
