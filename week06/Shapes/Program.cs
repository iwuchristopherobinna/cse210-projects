using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Square testSquare = new Square("Red", 4);
        Console.WriteLine($"Square - Color: {testSquare.GetColor()}, Area: {testSquare.GetArea():F2}");

        Rectangle testRectangle = new Rectangle("Blue", 5, 3);
        Console.WriteLine($"Rectangle - Color: {testRectangle.GetColor()}, Area: {testRectangle.GetArea():F2}");

        Circle testCircle = new Circle("Green", 2.5);
        Console.WriteLine($"Circle - Color: {testCircle.GetColor()}, Area: {testCircle.GetArea():F2}");

        Console.WriteLine();
        Console.WriteLine("Shapes in List:");

        List<Shape> shapes = new List<Shape>
        {
            new Square("Yellow", 6),
            new Rectangle("Purple", 4, 7),
            new Circle("Orange", 3)
        };

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"Color: {color} | Area: {area:F2}");
        }
    }
}