namespace WorkshopTasks;

public delegate double DiscountStrategy(double price);

public static class Discounts
{
    public static double FestivalDiscount(double price) => price * 0.8;
    public static double SeasonalDiscount(double price) => price * 0.9;
    public static double NoDiscount(double price) => price;

    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);

    public static void Run()
    {
        double price = 1000;

        Console.WriteLine("Festival: " + CalculateFinalPrice(price, FestivalDiscount));
        Console.WriteLine("Seasonal: " + CalculateFinalPrice(price, SeasonalDiscount));
        Console.WriteLine("No Discount: " + CalculateFinalPrice(price, NoDiscount));

        Console.WriteLine("Lambda 30%: " +
            CalculateFinalPrice(price, p => p * 0.7));
    }
}
