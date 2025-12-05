namespace WorkshopTasks;

public delegate int Calculate(int a, int b);

public static class Delegates
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;

    public static void Run()
    {
        Calculate calc = Add;
        Console.WriteLine($"Add: {calc(10, 5)}");

        calc = Subtract;
        Console.WriteLine($"Subtract: {calc(10, 5)}");
    }
}
