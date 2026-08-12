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

        private Camera _camera = new Camera();
        List<Line> _lines = new List<Line>();
        List<Circle> _circles = new List<Circle>();

        int num_Line = 0;
        int num_Circle = 0;

        public void LoadDxf(string dxfFilePath)
        {
            // Read Lines and Circles
            DxfReader dxfReader = new DxfReader();
            string[] lines = dxfReader.ReadFile(dxfFilePath);
            _lines = dxfReader.ReadLines(lines);
            _circles = dxfReader.ReadCircles(lines);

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
            Graphics g = e.Graphics;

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
            viewerPanel.Invalidate();
        }

        private void button_ZoomOut_Click(object sender, EventArgs e)
        {
            double reducedValue = Math.Round(Convert.ToDouble(textBox_Zoom.Text) - 0.1, 2);
            textBox_Zoom.Text = (reducedValue).ToString();
            _camera.FitAll(Convert.ToDouble(textBox_Zoom.Text), Convert.ToDouble(textBox_OffsetX.Text), Convert.ToDouble(textBox_OffsetY.Text));
            viewerPanel.Invalidate();
        }
    }
}
