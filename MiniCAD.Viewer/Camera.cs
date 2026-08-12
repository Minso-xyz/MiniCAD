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

        public double WorldToScreen(double length)
        {
            return length * Zoom;
        }

        public double FitAllZoom(double widthViewer, double heightViewer, double margin, BoundingBox boxAll)
        {
            // Calculate the rate to be zoomed
            double zoomX = Math.Abs(widthViewer * margin / (boxAll.Max.X - boxAll.Min.X));  // margin : 1 = 100%
            double zoomY = Math.Abs(heightViewer * margin / (boxAll.Max.Y - boxAll.Min.Y));

            // select the smaller one
            return Math.Min(zoomX, zoomY);
        }

        public (double, double) FitAllOffset(double widthViewer, double heightViewer, double zoom, BoundingBox boxAll)
        {
            // Calculate the center point of the viewer
            double viewerCenterX = widthViewer / 2;
            double viewerCenterY = heightViewer / 2;

            double offsetX = viewerCenterX - boxAll.Center.X * zoom;
            double offsetY = viewerCenterY - boxAll.Center.Y * zoom;

            return (offsetX, offsetY);
        }

        public void FitAll(double zoom, double offsetX, double offsetY)
        {
            Zoom = zoom;
            OffsetX = offsetX;
            OffsetY = offsetY;
        }


    }
}
