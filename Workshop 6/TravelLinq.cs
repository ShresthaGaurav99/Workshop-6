using System.Linq;

namespace WorkshopTasks;

public class Tour
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

public static class TravelLinq
{
    public static void Run()
    {
        var tours = new List<Tour>
        {
            new Tour{CustomerName="Ram", Destination="Japan", Price=20000, DurationInDay=7, IsInternational=true},
            new Tour{CustomerName="Hari", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false},
            new Tour{CustomerName="Sita", Destination="Malaysia", Price=15000, DurationInDay=5, IsInternational=true}
        };

        var filtered = tours
            .Where(t => t.Price > 10000 && t.DurationInDay > 4)
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            })
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Price);

        foreach (var t in filtered)
        {
            Console.WriteLine($"{t.CustomerName} → {t.Destination} | {t.Category} | Rs. {t.Price}");
        }
    }
}
