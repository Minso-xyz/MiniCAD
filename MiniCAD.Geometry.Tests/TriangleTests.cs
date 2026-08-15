using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD.Geometry;
using Xunit;

namespace MiniCAD.Geometry.Tests
{
    public class TriangleTests
    {
        

        [Theory]
        [InlineData(1, 1, true)]   // Inside
        [InlineData(20, 20, false)]  // Outside
        public void Contains(double x, double y, bool expected)
        {
            Triangle triangle = new Triangle(
                new Point(0, 0), 
                new Point(10, 0), 
                new Point(0, 10));

            Point pt = new Point(x, y);

            bool actual = triangle.Contains(pt, 0.000001);

            Assert.Equal(expected, actual);
        }
    }
}
