using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD.Geometry;
using Xunit;

namespace MiniCAD.Geometry.Tests
{
    public class VectorTests
    {
        [Theory]
        [InlineData (3,4,5)]  // Passed
        public void Length(double x, double y, double expected)
        {
            Vector vector = new Vector(x, y);
            double actual = vector.Length;

            Assert.Equal(expected, actual, 0.1);
        }

        [Theory]
        [InlineData(10,0,1,0)]  // Passed
        [InlineData(3, 4, 0.6, 0.8)]  // Passed
        
        public void Normalize(double x, double y, double expected_x, double expected_y)
        {
            Vector vector = new Vector(x, y);
            Vector actual = vector.Normalize();

            Assert.Equal(expected_x, actual.X, 10);
            Assert.Equal(expected_y, actual.Y, 10);
        }

        // edge case test : Vector (0,0)
        [Fact]
        public void Normalize_ZeroVector_ShouldThrow()
        {
            Vector vector = new Vector(0, 0);
            Assert.Throws<InvalidOperationException>(()=>vector.Normalize());
        }

        [Theory]
        [InlineData (3,4,2,6,8)]  // Passed
        public void Scale(double x, double y, double scale, double expected_x, double expected_y)
        {
            Vector input = new Vector(x, y);
            Vector actual = input.Scale(scale);

            Assert.Equal(expected_x, actual.X, 0.1);
            Assert.Equal(expected_y, actual.Y, 0.1);
        }

        [Theory]
        [InlineData(3,4,25)]  // Passed
        [InlineData(0,0,0)]  // Passed
        [InlineData(5,0,25)]  // Passed
        public void LengthSquared(double x, double y, double expected)
        {
            Vector vector = new Vector(x, y);
            double actual = vector.LengthSquared;

            Assert.Equal(expected, actual, 0.001);
        }

        [Theory]
        [InlineData(1, 0, 1, 0, 1)]  // Passed  (Dot > 0 : the same direction)
        [InlineData(1, 0, 0, 1, 0)]  // Passed  (Dot = 0 : Perpendicular)
        [InlineData(1, 0, -1, 0, -1)]  // Passed  (Dot < 0 : the opposite direction)
        public void Dot(double x1, double y1, double x2, double y2, double expected)
        {
            Vector v1 = new Vector(x1, y1);
            Vector v2 = new Vector(x2, y2);
            double actual = v1.Dot(v2);

            Assert.Equal(expected, actual, 0.001);
        }

        [Theory]
        [InlineData(1, 0, 0, 1, 1)]  // Passed (Cross > 0 : Counter-clockwise)
        [InlineData(0, 1, 1, 0, -1)]  // Passed (Cross < 0 : Clockwise)
        [InlineData(1, 0, 1, 0, 0)]  // Passed (Cross = 0 : parallel / collinear direction)
        public void Cross(double x1, double y1, double x2, double y2, double expected)
        {
            Vector v1 = new Vector(x1, y1);
            Vector v2 = new Vector(x2, y2);
            double actual = v1.Cross(v2);

            Assert.Equal(expected, actual, 0.1);
        }

        [Theory]
        [InlineData(1, 0, 1, 0, 0)]
        [InlineData(1, 0, 0, 1, 90)]
        [InlineData(1, 0, -1, 0, 180)]
        [InlineData(0, 1, 1, 0, 0)]
        public void AngleTo(double x1, double y1, double x2, double y2, double expected)
        {
            Vector v1 = new Vector(x1, y1);
            Vector v2 = new Vector(x2, y2);
            double actualRadian = v1.AngleTo(v2);
            double actual = actualRadian * 180 / Math.PI;

            Assert.Equal(expected, actual, 0.001);
        }
    }
}
