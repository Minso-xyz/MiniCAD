using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD.Geometry;

namespace MiniCAD.Viewer
{
    public class Camera
    {
        public double Zoom { get; set; }
        public double OffsetX { get; set; }
        public double OffsetY { get; set; }

        public Camera()
        {
            Zoom = 1.0;
            OffsetX = 0;
            OffsetY = 0;
        }

        public Geometry.Point WorldToScreen(Geometry.Point world)
        {
            double screenX = world.X * Zoom + OffsetX;
            double screenY = world.Y * Zoom + OffsetY;

            return new Geometry.Point(screenX, screenY);
        }


    }
}
