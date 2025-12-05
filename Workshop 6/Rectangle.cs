namespace WorkshopTasks;

public class RectangleEB
{
    public double Length { get; set; }
    public double Width { get; set; }

    public RectangleEB(double length, double width) =>
        (Length, Width) = (length, width);

    public double Area => Length * Width;

    public double Perimeter => 2 * (Length + Width);
}

public static class Rectangle
{
    public static void Run()
    {
        var rect = new RectangleEB(5, 3);
        Console.WriteLine($"Area: {rect.Area}");
        Console.WriteLine($"Perimeter: {rect.Perimeter}");
    }
}
