using MiniCAD.Geometry;
using MiniCAD.dxf;

namespace MiniCAD.Viewer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
        }

        // Line and Circle
        private Line _line = new Line(
            new Geometry.Point(100, 100),
            new Geometry.Point(200, 300));

        private Circle _circle = new Circle(new Geometry.Point(50, 30), 250);

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Rendering commands
            // Lines
            g.DrawLine(
                Pens.Black, 
                100, 
                100, 
                500, 
                300);

            g.DrawLine(
                Pens.HotPink,
                (float)_line.Start.X,
                (float)_line.Start.Y,
                (float)_line.End.X,
                (float)_line.End.Y);

            g.DrawEllipse(
                Pens.Blue,
                (float)_circle.Center.X,
                (float)_circle.Center.Y,
                (float)_circle.Radius * 2,
                (float)_circle.Radius * 2);

            // Read Lines and Circles
            DxfReader dxfReader = new DxfReader();
            string filePath = "C:\\Users\\Minsuh Yuko Kim\\Documents\\Personal Projects\\MiniCAD\\MiniCAD\\MiniCAD.dxf\\Samples\\Line-Circle-Line.dxf";
            string[] lines = dxfReader.ReadFile(filePath);
            List<Line> _lines = dxfReader.ReadLines(lines);
            List<Circle> _circles = dxfReader.ReadCircles(lines);                                  

            // Lines
            foreach(Line _line in _lines)
            {
                g.DrawLine(
                    Pens.Red,
                    (float)_line.Start.X,
                    (float)_line.Start.Y,
                    (float)_line.End.X,
                    (float)_line.End.Y);
            }

            // Circles
            foreach(Circle _circle in _circles)
            {
                g.DrawEllipse(
                    Pens.Green,
                    (float)_circle.Center.X,
                    (float)_circle.Center.Y,
                    (float)_circle.Radius * 2,
                    (float)_circle.Radius * 2
                    );
            }
        }
    }
}
