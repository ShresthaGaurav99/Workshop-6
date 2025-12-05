namespace WorkshopTasks;

public static class BuiltInDelegate
{
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var n in numbers)
            if (condition(n)) Console.WriteLine(n);
    }

    public static void Run()
    {
        int[] nums = { 5, 12, 8, 21, 2, 11 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("Greater than 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}
