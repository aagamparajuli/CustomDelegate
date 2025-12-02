using System;

public class Rectangle
{
    // Private fields
    private double length;
    private double breadth;

    // Expression-bodied properties
    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    // Expression-bodied methods

    // Area
    public double GetArea() => length * breadth;

    // Perimeter (Added)
    public double GetPerimeter() => 2 * (length + breadth);

    // Display details
    public string ShowDetails()
        => $"Length: {length}, Breadth: {breadth}";
}

class ExpressionBodies
{
    static void Main()
    {
        Rectangle r = new Rectangle();

        r.Length = 20;
        r.Breadth = 10;

        Console.WriteLine(r.ShowDetails());
        Console.WriteLine($"Area: {r.GetArea()}");
        Console.WriteLine($"Perimeter: {r.GetPerimeter()}");
    }
}