
using System;
using System.Linq;
using System.Collections.Generic;

namespace Workshop6
{
    public class Program
    {
        public delegate int Calculate(int num1, int num2);

        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;


        public delegate double DiscountStrategy(double price);

        public static double NoDiscount(double price) => price;
        public static double SeasonalDiscount(double price) => (double)(price * 0.9);
        public static double FestivalDiscount(double price) => (double)(price * 0.8);

        public static double CalculateFinalPrice(double price, DiscountStrategy strategy)
        {
            return strategy(price);
        }
        public static double TenPercentDiscount(double price) => price * 0.9;
        public static double TwentyPercentDiscount(double price) => price * 0.8;

        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }
        public class CashierSales
        {
            public string CashierName { get; set; }
            public double SalesAmount { get; set; }
        }


        public class Book
        {
            public string Title { get; set; }
            public double Price { get; set; }
        }
        public class Student
        {
            public string Name { get; set; }
        }
        public class Applicant
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        public class Song
        {
            public string Title { get; set; }
            public int DurationInSeconds { get; set; }
        }


        static void Main(string[] args)
        {
            Rectangle rectangle = new Rectangle();
            rectangle.Length = 10;
            rectangle.Breadth = 5;

            Console.WriteLine($"Area of Rectangle: {rectangle.GetArea()}");
            Console.WriteLine($"Perimeter of Rectangle: {rectangle.GetPerimeter()}");

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            Console.WriteLine($"Without Deligate");
            Console.WriteLine($"ADD : {Add(5, 10)}");
            Console.WriteLine($"SUBTRACT : {Subtract(10, 5)}");
            Calculate cal;
            cal = Add;
            Console.WriteLine($"With Deligate");
            Console.WriteLine($"ADD : {cal(5, 10)}");
            cal = Subtract;
            Console.WriteLine($"SUBTRACT : {cal(10, 5)}");

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            const double price = 1000;
            DiscountStrategy discountStrategy;
            discountStrategy = NoDiscount;
            Console.WriteLine($"Price after No Discount: {discountStrategy(price)}");
            discountStrategy = SeasonalDiscount;
            Console.WriteLine($"Price after Seasonal Discount: {discountStrategy(price)}");
            discountStrategy = FestivalDiscount;
            Console.WriteLine($"Price after Festival Discount: {discountStrategy(price)}");

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            Console.WriteLine("No Discount: " + CalculateFinalPrice(price, NoDiscount));
            Console.WriteLine("10% Discount: " + CalculateFinalPrice(price, TenPercentDiscount));
            Console.WriteLine("20% Discount: " + CalculateFinalPrice(price, TwentyPercentDiscount));

            // Using lambda expression for 30% discount
            Console.WriteLine("30% Discount (Lambda): " + CalculateFinalPrice(price, price => price * 0.7));

            Console.WriteLine("------------------------------------------------------------------------------------------------------");


            int[] numbers = { 5, 8, 12, 3, 18, 7, 10 };

            Console.WriteLine("Even Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(numbers, n => n > 10);


            Console.WriteLine("------------------------------------------------------------------------------------------------------");


            var Numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squaredNumbers = Numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }

            var books = new List<Book>
        {
            new Book { Title = "C# Basics", Price = 750 },
            new Book { Title = "Advanced LINQ", Price = 1200 },
            new Book { Title = "Design Patterns", Price = 1500 },
            new Book { Title = "Intro to AI", Price = 950 }
        };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Premium Books:");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            var students = new List<Student>
        {
            new Student { Name = "Prashant" },
            new Student { Name = "Aarav" },
            new Student { Name = "Sneha" },
            new Student { Name = "Bikash" },
            new Student { Name = "Riya" },
            new Student { Name = "Kiran" },
            new Student { Name = "Manish" },
            new Student { Name = "Anjali" },
            new Student { Name = "Suman" },
            new Student { Name = "Dipesh" }
        };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Sorted Student Names:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }

            Console.WriteLine("------------------------------------------------------------------------------------------------------");


            var sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "Aarav", SalesAmount = 1500 },
            new CashierSales { CashierName = "Sneha", SalesAmount = 2300 },
            new CashierSales { CashierName = "Ravi", SalesAmount = 1800 },
            new CashierSales { CashierName = "Kiran", SalesAmount = 1200 }
        };

            Console.WriteLine("Total Cashiers: " + sales.Count);
            Console.WriteLine("Total Sales: Rs. " + sales.Sum(s => s.SalesAmount));
            Console.WriteLine("Highest Sale: Rs. " + sales.Max(s => s.SalesAmount));
            Console.WriteLine("Lowest Sale: Rs. " + sales.Min(s => s.SalesAmount));
            Console.WriteLine("Average Sale: Rs. " + sales.Average(s => s.SalesAmount));

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            var applicants = new List<Applicant>
        {
            new Applicant { Name = "Ramesh", Age = 17 },
            new Applicant { Name = "Sita", Age = 19 },
            new Applicant { Name = "Hari", Age = 16 },
            new Applicant { Name = "Gita", Age = 20 }
        };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("Any applicant under 18: " + anyUnder18);
            Console.WriteLine("All applicants above 16: " + allAbove16);

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            var songs = new List<Song>
        {
            new Song { Title = "Intro", DurationInSeconds = 120 },
            new Song { Title = "Melody", DurationInSeconds = 240 },
            new Song { Title = "Epic", DurationInSeconds = 300 },
            new Song { Title = "Finale", DurationInSeconds = 180 }
        };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstAbove4Min = songs.FirstOrDefault(s => s.DurationInSeconds > 240);
            var safeLongSong = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

            Console.WriteLine("First Song: " + firstSong.Title);
            Console.WriteLine("Last Song: " + lastSong.Title);
            Console.WriteLine("First Song > 4 min: " + (firstAbove4Min != null ? firstAbove4Min.Title : "None"));
            Console.WriteLine("First Song > 10 min: " + (safeLongSong != null ? safeLongSong.Title : "None"));

            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            var bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Aarav", Destination = "Kathmandu", Price = 8000, DurationInDay = 3, IsInternational = false },
            new TourBooking { CustomerName = "Sneha", Destination = "Dubai", Price = 15000, DurationInDay = 5, IsInternational = true },
            new TourBooking { CustomerName = "Ravi", Destination = "Pokhara", Price = 12000, DurationInDay = 2, IsInternational = false },
            new TourBooking { CustomerName = "Gita", Destination = "Thailand", Price = 18000, DurationInDay = 6, IsInternational = true }
        };

            var expensiveTours = bookings.Where(b => b.Price > 10000);
            var longTours = bookings.Where(b => b.DurationInDay > 4);

            Console.WriteLine("Tours above Rs. 10,000:");
            foreach (var tour in expensiveTours)
            {
                Console.WriteLine($"{tour.CustomerName} - {tour.Destination} - Rs. {tour.Price}");
            }

            Console.WriteLine("\nTours longer than 4 days:");
            foreach (var tour in longTours)
            {
                Console.WriteLine($"{tour.CustomerName} - {tour.Destination} - {tour.DurationInDay} days");
            }

            // Transform into new list with Category
            var projectedList = bookings.Select(b => new ProjectedTour
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            });

            // Sort: Domestic first, then International; then by Price
            var sortedList = projectedList
                .OrderBy(p => p.Category) // "Domestic" comes before "International"
                .ThenBy(p => p.Price);

            // Display in clean format
            Console.WriteLine("Sorted Tour Summary:");
            foreach (var tour in sortedList)
            {
                Console.WriteLine($"Customer: {tour.CustomerName}, Destination: {tour.Destination}, Category: {tour.Category}, Price: Rs. {tour.Price}");
            }


        }
    }
}
