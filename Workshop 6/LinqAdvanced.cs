using System.Linq;

namespace WorkshopTasks;

public class CashierSales
{
    public string Name { get; set; }
    public double Sales { get; set; }
}

public class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

public class Music
{
    public string Title { get; set; }
    public int DurationSec { get; set; }
}

public static class LinqAdvanced
{
    public static void Run()
    {
        var sales = new List<CashierSales>
        {
            new CashierSales{Name="A", Sales=2000},
            new CashierSales{Name="B", Sales=3500},
            new CashierSales{Name="C", Sales=1500}
        };

        Console.WriteLine($"Total Cashiers: {sales.Count}");
        Console.WriteLine($"Total Sales: {sales.Sum(x => x.Sales)}");
        Console.WriteLine($"Highest: {sales.Max(x => x.Sales)}");
        Console.WriteLine($"Lowest: {sales.Min(x => x.Sales)}");
        Console.WriteLine($"Average: {sales.Average(x => x.Sales)}");

        var applicants = new List<Applicant>
        {
            new Applicant{Name="Ram", Age=19},
            new Applicant{Name="Sita", Age=16},
            new Applicant{Name="Hari", Age=22}
        };

        Console.WriteLine("Any under 18: " + applicants.Any(a => a.Age < 18));
        Console.WriteLine("All above 16: " + applicants.All(a => a.Age > 16));

        var songs = new List<Music>
        {
            new Music{Title="Song1", DurationSec=120},
            new Music{Title="Song2", DurationSec=300},
            new Music{Title="Song3", DurationSec=500}
        };

        Console.WriteLine("First: " + songs.First().Title);
        Console.WriteLine("Last: " + songs.Last().Title);

        Console.WriteLine("First > 4 min: " +
            songs.First(x => x.DurationSec > 240).Title);

        var safe = songs.FirstOrDefault(x => x.DurationSec > 600);
        Console.WriteLine("Safe > 10 min: " + (safe?.Title ?? "None"));
    }
}
