using System;
using System.Formats.Asn1;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        
        Square square1 = new Square("blue", 10);
        shapes.Add(square1);

        Rectangle rectangle1 = new Rectangle("yellow", 10, 20);
        shapes.Add(rectangle1);

        Circle circle1 = new Circle("red", 10);
        shapes.Add(circle1);

        for (int i = 0; i < shapes.Count(); i++)
        {
            Console.WriteLine($"This shape has an area of {shapes[i].GetArea()} and a color of {shapes[i].GetColor()}");

        }
    }
}