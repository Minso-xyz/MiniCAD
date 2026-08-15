using MiniCAD.Geometry;
using MiniCAD.dxf;

namespace MiniCAD.Viewer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            viewerPanel.Paint += ViewerPanel_Paint;
        }

        Graphics g;
        DxfReader dxfReader;
        private Camera _camera = new Camera();
        private BoundingBox _box;
        List<Line> _lines = new List<Line>();
        List<Circle> _circles = new List<Circle>();

        public void LoadDxf(string dxfFilePath)
        {
            // Read Lines and Circles
            dxfReader = new DxfReader();
            string[] lines = dxfReader.ReadFile(dxfFilePath);
            _lines = dxfReader.ReadLines(lines);
            _circles = dxfReader.ReadCircles(lines);

            // Calculate the BoundingBox includes all the entities
            BoundingBox boxAll = dxfReader.GetEntireBoundingBox(_lines, _circles);
            _box = boxAll;

            // Update the number of entities
            Num_Line.Text = _lines.Count.ToString();
            Num_Circle.Text = _circles.Count.ToString();
        }

        // Line and Circle
        private Line _line = new Line(
            new Geometry.Point(100, 100),
            new Geometry.Point(200, 300));

        private Circle _circle = new Circle(new Geometry.Point(50, 30), 250);

        private void ViewerPanel_Paint(object? sender, PaintEventArgs e)
        {
            g = e.Graphics;

            //// Origin point
            //Geometry.Point origin = _camera.WorldToScreen(new Geometry.Point(0, 0));
            //g.FillEllipse(
            //    Brushes.Blue,
            //    (float)origin.X - 3,
            //    (float)origin.Y - 3,
            //    6,
            //    6);

            // Lines
            foreach (Line _line in _lines)
            {
                Geometry.Point screenStart = _camera.WorldToScreen(_line.Start);
                Geometry.Point screenEnd = _camera.WorldToScreen(_line.End);

                g.DrawLine(
                    Pens.Red,
                    (float)screenStart.X,
                    (float)screenStart.Y,
                    (float)screenEnd.X,
                    (float)screenEnd.Y);
            }

            // Circles
            foreach (Circle _circle in _circles)
            {
                Geometry.Point screenCenter = _camera.WorldToScreen(_circle.Center);
                double screenRadius = _camera.WorldToScreen(_circle.Radius);
                g.DrawEllipse(
                    Pens.Green,
                    (float)(screenCenter.X - screenRadius),
                    (float)(screenCenter.Y - screenRadius),
                    (float)screenRadius * 2,
                    (float)screenRadius * 2
                    );
            }
        }

        // Load .dxf using openFileDialog
        private void button_dxfBrower_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                textBox_dxfPath.Text = openFileDialog.FileName;
            }
        }

        private void button_OpenDxf_Click(object sender, EventArgs e)
        {
            string dxfFilePath = textBox_dxfPath.Text;
            LoadDxf(dxfFilePath);

            viewerPanel.Invalidate();
        }

        private void button_FitAll_Click(object sender, EventArgs e)
        {
            double zoom = _camera.FitAllZoom(800, 500, 1, _box);
            (double, double) offset = _camera.FitAllOffset(800, 500, zoom, _box);

            textBox_Zoom.Text = Math.Round(zoom, 2).ToString();
            textBox_OffsetX.Text = Math.Round(offset.Item1, 2).ToString();
            textBox_OffsetY.Text = Math.Round(offset.Item2, 2).ToString();

            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();   // Update the viewer
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();
        }

        private void button_ZoomIn_Click(object sender, EventArgs e)
        {
            double addedValue = Math.Round(Convert.ToDouble(textBox_Zoom.Text) + 0.1, 2);
            textBox_Zoom.Text = (addedValue).ToString();

            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();   // Update the viewer
        }

        private void button_ZoomOut_Click(object sender, EventArgs e)
        {
            double reducedValue = Math.Round(Convert.ToDouble(textBox_Zoom.Text) - 0.1, 2);
            textBox_Zoom.Text = (reducedValue).ToString();

            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();   // Update the viewer
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            textBox_Zoom.Text = "1.0";
            textBox_OffsetX.Text = "0";
            textBox_OffsetY.Text = "0";

            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();   // Update the viewer
        }

        public void DrawEntireBoundingBox(BoundingBox entireBoundingBox)
        {
            Geometry.Point min = _camera.WorldToScreen(entireBoundingBox.Min);
            Geometry.Point max = _camera.WorldToScreen(entireBoundingBox.Max);

            g.DrawRectangle(
                Pens.Magenta,
                (float)min.X,
                (float)max.Y,
                (float)(max.X - min.X),
                (float)(min.Y - max.Y));
        }
    }
}
