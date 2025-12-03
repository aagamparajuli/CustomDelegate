// Task - 1

// ﻿using System;

// // Part 1: Calculate delegate
// public delegate int Calculate(int a, int b);

// // Part 2: DiscountStrategy delegate
// public delegate double DiscountStrategy(double price);

// // Discount-related methods in a separate class
// public class DiscountManager
// {
//     public static double FestivalDiscount(double price) => price * 0.80; // 20% off
//     public static double SeasonalDiscount(double price) => price * 0.90; // 10% off
//     public static double NoDiscount(double price) => price;              // no discount

//     // 2.1: CalculateFinalPrice method
//     public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
//     {
//         return strategy(originalPrice);
//     }
// }

// class Program
// {
//     // Part 1 methods
//     public static int Add(int x, int y) => x + y;
//     public static int Subtract(int x, int y) => x - y;

//     static void Main()
//     {
//         // Using Calculate delegate
//         Calculate cal = Add;
//         Console.WriteLine("Add Result: " + cal(10, 5));

//         cal = Subtract;
//         Console.WriteLine("Subtract Result: " + cal(10, 5));

//         double price = 1000;

//         // Calling CalculateFinalPrice from DiscountManager
//         Console.WriteLine("Festival Discount Price: " +
//             DiscountManager.CalculateFinalPrice(price, DiscountManager.FestivalDiscount));

//         Console.WriteLine("Seasonal Discount Price: " +
//             DiscountManager.CalculateFinalPrice(price, DiscountManager.SeasonalDiscount));

//         Console.WriteLine("No Discount Price: " +
//             DiscountManager.CalculateFinalPrice(price, DiscountManager.NoDiscount));

//         // Using lambda expression for 30% discount
//         double lambdaDiscountPrice = DiscountManager.CalculateFinalPrice(price, p => p * 0.70);
//         Console.WriteLine("Lambda 30% Discount Price: " + lambdaDiscountPrice);
//     }
// }








// Task - 2
// ﻿using System;

// public class Rectangle
// {
//     // Private fields
//     private double length;
//     private double breadth;

//     // Expression-bodied properties
//     public double Length
//     {
//         get => length;
//         set => length = value;
//     }

//     public double Breadth
//     {
//         get => breadth;
//         set => breadth = value;
//     }

//     // Expression-bodied methods

//     // Area
//     public double GetArea() => length * breadth;

//     // Perimeter (Added)
//     public double GetPerimeter() => 2 * (length + breadth);

//     // Display details
//     public string ShowDetails()
//         => $"Length: {length}, Breadth: {breadth}";
// }

// class ExpressionBodies
// {
//     static void Main()
//     {
//         Rectangle r = new Rectangle();

//         r.Length = 10;
//         r.Breadth = 5;

//         Console.WriteLine(r.ShowDetails());
//         Console.WriteLine($"Area: {r.GetArea()}");
//         Console.WriteLine($"Perimeter: {r.GetPerimeter()}");
//     }
// }









// Task - 3
// ﻿using System;

// class Program
// {
//     // Method that processes numbers based on a condition
//     public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
//     {
//         foreach (var num in numbers)
//         {
//             if (condition(num))
//             {
//                 Console.Write(num + " ");
//             }
//         }
//         Console.WriteLine();
//     }

//     static void Main()
//     {
//         int[] numbers = { 2, 15, 8, 22, 11, 30, 7 };


//         // Printing only even numbers
//         Console.Write("Even numbers: ");
//         ProcessNumbers(numbers, n => n % 2 == 0); // Lambda expression for even numbers

//         // Print only numbers greater than 10
//         Console.Write("Numbers greater than 10: ");
//         ProcessNumbers(numbers, n => n > 10); // Lambda expression for numbers > 10
//     }
// }






// Task - 4
// ﻿using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     // Book class for filtering example
//     public class Book
//     {
//         public string Title { get; set; }
//         public double Price { get; set; }
//     }

//     // Student class for sorting example
//     public class Student
//     {
//         public string Name { get; set; }
//         public double GPA { get; set; } // optional
//     }

//     static void Main()
//     {
//         // 1. Selecting / Projection: Square numbers
//         List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
//         var squaredNumbers = numbers.Select(n => n * n).ToList();

//         Console.WriteLine("Squared numbers:");
//         foreach (var sq in squaredNumbers)
//         {
//             Console.Write(sq + " ");
//         }
//         Console.WriteLine("\n");

//         // 2. Filtering (Where): Premium books priced above 1000
//         List<Book> books = new List<Book>
//         {
//             new Book { Title = "Introduction to Java", Price = 1300 },
//             new Book { Title = "Python for Beginners", Price = 900 },
//             new Book { Title = "Advanced C#", Price = 1600 },
//             new Book { Title = "Web Development Basics", Price = 750 }
//         };

//         var premiumBooks = books.Where(b => b.Price > 1000).ToList();

//         Console.WriteLine("Premium Books (Price > Rs.1000):");
//         foreach (var book in premiumBooks)
//         {
//             Console.WriteLine(book.Title + " - Rs." + book.Price);
//         }
//         Console.WriteLine();

//         // 3. Sorting (OrderBy): Students alphabetically
//         List<Student> students = new List<Student>
//         {
//             new Student { Name = "Aashish" },
//             new Student { Name = "Bhavya" },
//             new Student { Name = "Hari" },
//             new Student { Name = "Divya" },
//             new Student { Name = "Esha" },
//             new Student { Name = "Farhan" },
//             new Student { Name = "Gauri" },
//             new Student { Name = "Harsh" },
//             new Student { Name = "Isha" },
//             new Student { Name = "Jatin" }
//         };

//         var sortedStudents = students.OrderBy(s => s.Name).ToList();

//         Console.WriteLine("Students sorted alphabetically:");
//         foreach (var student in sortedStudents)
//         {
//             Console.WriteLine(student.Name);
//         }
//     }
// }





// Task - 5
// ﻿using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     // Cashier sales for Aggregation example
//     public class CashierSales
//     {
//         public string Name { get; set; }
//         public double Sales { get; set; }
//     }

//     // Applicant for Quantifier example
//     public class Applicant
//     {
//         public string Name { get; set; }
//         public int Age { get; set; }
//     }

//     // Music for Element example
//     public class Music
//     {
//         public string Title { get; set; }
//         public int DurationSeconds { get; set; } // Duration in seconds
//     }

//     static void Main()
//     {
//         // 1. Aggregation Operators
//         List<CashierSales> salesList = new List<CashierSales>
//         {
//             new CashierSales { Name = "Rohan", Sales = 5200 },
//             new CashierSales { Name = "Priya", Sales = 6100 },
//             new CashierSales { Name = "Sanjay", Sales = 4800 },
//             new CashierSales { Name = "Meera", Sales = 7300 }
//         };

//         int totalCashiers = salesList.Count();
//         double totalSales = salesList.Sum(s => s.Sales);
//         double maxSales = salesList.Max(s => s.Sales);
//         double minSales = salesList.Min(s => s.Sales);
//         double avgSales = salesList.Average(s => s.Sales);

//         Console.WriteLine("Aggregation Operators:");
//         Console.WriteLine($"Total Cashiers: {totalCashiers}, Total Sales: {totalSales}");
//         Console.WriteLine($"Highest Sales: {maxSales}, Lowest Sales: {minSales}, Average Sales: {avgSales}\n");

//         // 2. Quantifier Operators (Any / All)
//         List<Applicant> applicants = new List<Applicant>
//         {
//             new Applicant { Name = "Anita", Age = 17 },
//             new Applicant { Name = "Kiran", Age = 18 },
//             new Applicant { Name = "Deepak", Age = 16 },
//             new Applicant { Name = "Neha", Age = 20 }
//         };

//         bool anyUnder18 = applicants.Any(a => a.Age < 18);
//         bool allAbove16 = applicants.All(a => a.Age > 16);

//         Console.WriteLine("Quantifier Operators:");
//         Console.WriteLine($"Any applicant under 18? {anyUnder18}");
//         Console.WriteLine($"All applicants above 16? {allAbove16}\n");

//         // 3. Element Operators (First, Last, FirstOrDefault)
//         List<Music> songs = new List<Music>
//         {
//             new Music { Title = "Melody Sky", DurationSeconds = 200 },   // 3 min 20 sec
//             new Music { Title = "Ocean Waves", DurationSeconds = 260 },  // 4 min 20 sec
//             new Music { Title = "Sunset Dreams", DurationSeconds = 310 },// 5 min 10 sec
//             new Music { Title = "Midnight Stars", DurationSeconds = 620 } // 10 min 20 sec
//         };

//         var firstSong = songs.First();
//         var lastSong = songs.Last();
//         var firstAbove4Min = songs.First(s => s.DurationSeconds > 240);
//         var firstAbove10Min = songs.FirstOrDefault(s => s.DurationSeconds > 600);

//         Console.WriteLine("Element Operators:");
//         Console.WriteLine($"First song: {firstSong.Title}");
//         Console.WriteLine($"Last song: {lastSong.Title}");
//         Console.WriteLine($"First song above 4 min: {firstAbove4Min.Title}");
//         Console.WriteLine($"First song above 10 min: {(firstAbove10Min != null ? firstAbove10Min.Title : "None")}");
//     }
// }




// Task - 6
﻿using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // TourBooking class for the travel company
    public class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsInternational { get; set; }
    }

    // Projected class for report
    public class TourSummary
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public string Category { get; set; } // "Domestic" or "International"
        public double Price { get; set; }   // Include price for sorting
    }

    static void Main()
    {
        // Sample list of tour bookings with new names and destinations
        List<TourBooking> bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Anita", Destination = "Sydney", Price = 28000, DurationInDays = 7, IsInternational = true },
            new TourBooking { CustomerName = "Kiran", Destination = "Lalitpur", Price = 9000, DurationInDays = 3, IsInternational = false },
            new TourBooking { CustomerName = "Deepak", Destination = "Darjeeling", Price = 13000, DurationInDays = 5, IsInternational = false },
            new TourBooking { CustomerName = "Neha", Destination = "New York", Price = 32000, DurationInDays = 6, IsInternational = true },
            new TourBooking { CustomerName = "Ramesh", Destination = "Chitwan", Price = 14000, DurationInDays = 5, IsInternational = false },
            new TourBooking { CustomerName = "Priya", Destination = "London", Price = 25000, DurationInDays = 8, IsInternational = true }
        };

        // LINQ query: filter, project, and sort
        var report = bookings
            .Where(b => b.Price > 10000 && b.DurationInDays > 4) // Filter
            .Select(b => new TourSummary
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            })
            .OrderBy(r => r.Category)   // Domestic first
            .ThenBy(r => r.Price)       // Then by price
            .ToList();

        // Display the report
        Console.WriteLine("Tour Summary Report:\n");
        foreach (var tour in report)
        {
            Console.WriteLine($"Customer: {tour.CustomerName}");
            Console.WriteLine($"Destination: {tour.Destination}");
            Console.WriteLine($"Category: {tour.Category}");
            Console.WriteLine($"Price: Rs.{tour.Price}");
            Console.WriteLine(new string('-', 30));
        }
    }
}

