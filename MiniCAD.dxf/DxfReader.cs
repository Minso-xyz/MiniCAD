using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniCAD.Geometry;
using Point = MiniCAD.Geometry.Point;

namespace MiniCAD.dxf
{
    public class DxfReader
    {
        public List<DxfPair> ParsePairs(string[] lines)
        {
            List<DxfPair> pairList = new List<DxfPair>();

            for(int i =0; i < lines.Length-1; i+=2)
            {
                int code = Int32.Parse(lines[i].Trim());
                string value = lines[i+1].Trim();

                pairList.Add(new DxfPair(code, value));
            }
            return pairList;
        }

        public void Read(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }

        public string[] ReadFile(string filePath)
        {
            return File.ReadAllLines(filePath);
        }



        public List<Line> ReadLines(string[] lines)
        { 
            List<Line> lineEntities = new List<Line>();

            double x1 = 0;
            double y1 = 0;
            double x2 = 0;
            double y2 = 0;
            bool insideLine = false;

            for (int i =0; i < lines.Length -1; i+=2)
            {
                string code = lines[i].Trim();
                string value = lines[i + 1].Trim();

                if (code == "0" && value == "LINE")
                {
                    Console.WriteLine("LINE found!");
                    x1 = y1 = x2 = y2 = 0;   // Reset the values
                    insideLine = true;
                }
                    
                if (insideLine)
                {
                    switch (code)
                    {
                        case "10":
                            x1 = double.Parse(value);
                            break;
                        case "20":
                            y1 = double.Parse(value);
                            break;
                        case "11":
                            x2 = double.Parse(value);
                            break;
                        case "21":
                            y2 = double.Parse(value);

                            Point start = new Point(x1, y1);
                            Point end = new Point(x2, y2);

                            lineEntities.Add(new Line(start, end));
                            insideLine = false;
                            break;
                    }
                }
            }
            return lineEntities;
        }

        public List<Circle> ReadCircles(string[] lines)
        {
            List<Circle> circleEntities = new List<Circle>();

            double x = 0;
            double y = 0;
            double radius = 0;
            bool insideCircle = false;

            for (int i=0; i<lines.Length -1; i+=2)
            {
                string code = lines[i].Trim();
                string value = lines[i + 1].Trim();


                if (code == "0" && value == "CIRCLE")
                {
                    Console.WriteLine("CIRCLE found!");
                    x = y = radius = 0;
                    insideCircle = true;
                }

                if (insideCircle)
                {
                    switch (code)
                    {
                        case "10":
                            x = double.Parse(value);
                            break;
                        case "20":
                            y = double.Parse(value);
                            break;
                        case "40":
                            radius = double.Parse(value);

                            Point center = new Point(x, y);
                            circleEntities.Add(new Circle(center, radius));
                            insideCircle = false;
                            break;
                    }
                }
            }
            return circleEntities;
        }

        

        public BoundingBox GetEntireBoundingBox(List<Line> lines, List<Circle> circles)
        {
            List<BoundingBox> boxes = new List<BoundingBox>();  

            foreach (Line line in lines)
            {
                boxes.Add(line.GetBoundingBox());
            }

            foreach (Circle circle in circles)
            {
                boxes.Add(circle.GetBoundingBox());
            }

            if (boxes.Count == 0)
            {
                throw new InvalidOperationException("No geometry found.");
            }
            else
            {
                BoundingBox BoxCombined = boxes[0];

                for (int i = 1; i < boxes.Count; i++)
                {
                    BoxCombined = BoxCombined.UniteTwoBoundingBox(boxes[i]);
                }
                return BoxCombined;
            }
        }
    }
}