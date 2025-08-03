using System;

// Abstract base class
abstract class Shape
{
    // Abstract method (no implementation in base class)
    public abstract double GetArea();
}

// Derived class for Circle
class Circle : Shape
{
    private double radius;

    // Constructor
    public Circle(double radius)
    {
        this.radius = radius;
    }

    // Implement GetArea for Circle
    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

// Derived class for Rectangle
class Rectangle : Shape
{
    private double width;
    private double height;

    // Constructor
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    // Implement GetArea for Rectangle
    public override double GetArea()
    {
        return width * height;
    }
}

class Program
{
    static void Main()
    {
        // Create a circle with radius 5
        Shape circle = new Circle(5);
        Console.WriteLine($"Area of Circle: {circle.GetArea():F2}");

        // Create a rectangle with width 4 and height 6
        Shape rectangle = new Rectangle(4, 6);
        Console.WriteLine($"Area of Rectangle: {rectangle.GetArea():F2}");
    }
}
