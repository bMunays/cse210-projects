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

        string color = square.GetColor();
        double area = square.GetArea();

        Console.WriteLine($"Color: {color}, Area: {area}");
    }
}