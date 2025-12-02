using System;

// Part 1: Calculate delegate
public delegate int Calculate(int a, int b);

// Part 2: DiscountStrategy delegate
public delegate double DiscountStrategy(double price);

// Discount-related methods in a separate class
public class DiscountManager
{
    public static double FestivalDiscount(double price) => price * 0.80; // 20% off
    public static double SeasonalDiscount(double price) => price * 0.90; // 10% off
    public static double NoDiscount(double price) => price;              // no discount

    // 2.1: CalculateFinalPrice method
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }
}

class Program
{
    // Part 1 methods
    public static int Add(int x, int y) => x + y;
    public static int Subtract(int x, int y) => x - y;

    static void Main()
    {
        // Using Calculate delegate
        Calculate cal = Add;
        Console.WriteLine("Add Result: " + cal(10, 5));

        cal = Subtract;
        Console.WriteLine("Subtract Result: " + cal(10, 5));

        double price = 1000;

        // Calling CalculateFinalPrice from DiscountManager
        Console.WriteLine("Festival Discount Price: " +
            DiscountManager.CalculateFinalPrice(price, DiscountManager.FestivalDiscount));

        Console.WriteLine("Seasonal Discount Price: " +
            DiscountManager.CalculateFinalPrice(price, DiscountManager.SeasonalDiscount));

        Console.WriteLine("No Discount Price: " +
            DiscountManager.CalculateFinalPrice(price, DiscountManager.NoDiscount));

        // Using lambda expression for 30% discount
        double lambdaDiscountPrice = DiscountManager.CalculateFinalPrice(price, p => p * 0.70);
        Console.WriteLine("Lambda 30% Discount Price: " + lambdaDiscountPrice);
    }
}