using MiniCAD.Geometry;
using MiniCAD.dxf;

//Point p1 = new Point(30, 40);
//Point p2 = new Point(0, 0);
//Point p3 = new Point(0, 0);

//double distance = p1.DistanceTo(p2);
//Point midPoint = p1.MidPointWith(p2);
//Point PtTranslated = p1.Translate(5, -3);

//Console.WriteLine(distance);
//Console.WriteLine(midPoint);
//Console.WriteLine(PtTranslated);

//Point pointBeforeRotate = new Point(10, 0);
//Point pointAfterRotate = pointBeforeRotate.RotateAroundOrigin(90);
//Console.WriteLine(pointAfterRotate);


//Line line = new Line(p1, p2);
//Line translatedLine = line.Translate(10,0);
//Console.WriteLine(translatedLine.ToString());

//bool IsContained = line.Contains(new Point(10, 0), 0.1);
//Console.WriteLine(IsContained);

//Console.WriteLine(line.Direction);

//Vector vector = new Vector(10, 20);

//Circle circle;
//circle = new Circle(p2, 3);
//Console.WriteLine(circle.Circumference + " [mm]");

//var identity = Matrix2D.Identity;
//Console.WriteLine(identity);

//// Matrix2D Transform
//Point p = new Point(10, 0);
//Matrix2D rotation = Matrix2D.CreateRotation(90);
//Matrix2D move = Matrix2D.CreateTranslation(100, 0);
//Matrix2D transform =move * rotation;
//Point result =transform.Transform(p);
//Console.WriteLine(result);

//Polygon square = new Polygon(
//new[]
//{
//new Point(0,0),
//new Point(10,0),
//new Point(10,10),
//new Point(0,10)
//});

//Console.WriteLine(square.Perimeter());
//Console.WriteLine(square.Area());


DxfReader reader = new DxfReader();
//String[] lines = reader.ReadFile("C:\\Users\\Minsuh Yuko Kim\\Documents\\Personal Projects\\MiniCAD\\MiniCAD\\MiniCAD.dxf\\Samples\\Line.dxf");
//List<DxfPair> pairlist = reader.ParsePairs(lines);

//foreach(DxfPair pair in pairlist)
//{
//    Console.WriteLine(pair.ToString());
//}


//List<Line> lineEntities = reader.ReadLines("C:\\Users\\Minsuh Yuko Kim\\Documents\\Personal Projects\\MiniCAD\\MiniCAD\\MiniCAD.dxf\\Samples\\Line-Circle-Line.dxf");
////Console.WriteLine(lineEntities);

//foreach (Line lineEntity in lineEntities)
//{
//    Console.WriteLine(lineEntity.ToString());
//}

//Circle circle = reader.ReadCircle("C:\\Users\\Minsuh Yuko Kim\\Documents\\Personal Projects\\MiniCAD\\MiniCAD\\MiniCAD.dxf\\Samples\\Circle.dxf");
//Console.WriteLine(circle);

string[] lines = reader.ReadFile("C:\\Users\\Minsuh Yuko Kim\\Documents\\Personal Projects\\MiniCAD\\MiniCAD\\MiniCAD.dxf\\Samples\\Line-Circle-Line.dxf");
List<Circle> circleEntities = reader.ReadCircles(lines);
foreach(Circle circleEntity in circleEntities)
{
    Console.WriteLine(circleEntity.ToString());
}


