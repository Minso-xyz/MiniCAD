using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD.Geometry;
using Xunit;

namespace MiniCAD.Geometry.Tests
{
    public class PointTests
    {
        [Fact]
        public void DistanceTo_ShouldReturnFive()
        {
            Point p1 = new Point(0, 0);
            Point p2 = new Point(3, 4);

            double distance = p1.DistanceTo(p2);

            Assert.Equal(5, distance);
        }

        [Theory]
        [InlineData(0,0,3,4,5)]  // Passed
        [InlineData(0,0,0,0,0)]  // Failed
        [InlineData(0,0,1,1,1)]  // Passed
        public void DistanceTo_TheoryTest(double x1, double y1, double x2, double y2, double expected)
        {
            Point p1 = new Point(x1, y1);
            Point p2 = new Point(x2, y2);

            double actual = p1.DistanceTo(p2);

            Assert.Equal(expected, actual, 0.1);   // expected value, actual value, tolerance
        }

        [Theory]
        [InlineData(0,0,2,2,1,1)]  // Passed
        [InlineData(1,2,3,4,3,2)]  // Failed
        public void MidPointWith_TheoryTest(double x1, double y1, double x2, double y2, double expected_x, double expected_y)
        {
            Point p1 = new Point(x1, y1);
            Point p2 = new Point(x2, y2);

            Point actual = p1.MidPointWith(p2);

            Assert.Equal(new Point(expected_x, expected_y), actual);  // Point must be a "record"
        }

        [Theory]
        [InlineData(0,0,3,4,3,4)]  // Passed
        [InlineData(0, 0, 3, 4, 3, 5)]  // Failed
        public void Translate_TheoryTest(double x1, double y1, double dx, double dy, double expected_x, double expected_y)
        {
            Point p1 = new Point(x1, y1);

            Point actual = p1.Translate(dx, dy);

            Assert.Equal(new Point(expected_x, expected_y), actual);
        }
    }
}
