using System.Linq;

namespace WorkshopTasks;

public class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

public class Student
{
    public string Name { get; set; }
}

public static class LinqBasics
{
    public static void Run()
    {
        var list = new List<int> { 1, 2, 3, 4, 5 };
        var squared = list.Select(x => x * x);
        Console.WriteLine("Squared: " + string.Join(", ", squared));

        var books = new List<Book>
        {
            new Book{Title = "A", Price = 500},
            new Book{Title = "B", Price = 1500},
            new Book{Title = "C", Price = 2000}
        };

        var premium = books.Where(b => b.Price > 1000);
        Console.WriteLine("Premium books:");
        foreach (var b in premium) Console.WriteLine(b.Title);

        var students = new List<Student>
        {
            new Student{Name="John"},
            new Student{Name="Aman"},
            new Student{Name="Chris"}
        };

        var sorted = students.OrderBy(s => s.Name);
        Console.WriteLine("Sorted names:");
        foreach (var s in sorted) Console.WriteLine(s.Name);
    }
}

