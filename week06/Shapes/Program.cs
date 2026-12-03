using System;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello World! This is the Shapes Project.");

        // Create a Square instance, call the GetColor() and GetArea() methods 
        // and make sure they return the values you expect.
        List<Shape> shapes = new List<Shape>();

        Square square = new Square("Blue", 2);
        shapes.Add(square);

        Rectangle rectangle = new Rectangle("Red", 2, 4);
        shapes.Add(rectangle);

        Circle circle = new Circle("Green", 5);
        shapes.Add(circle);

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"Color: {color}, Area: {area}");
        }
    }
}