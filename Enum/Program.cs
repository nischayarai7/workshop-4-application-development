using Task_5;

namespace EnumExample // Changed from "Enum" to avoid naming conflict
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the day (e.g: Sunday): ");
            string day = Console.ReadLine().Trim();

            // Check if day is Friday or Saturday
            if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("It is Weekend, time to relax");
            }
            else
            {
                Console.WriteLine("It is Weekday, time to work");
            }

            Console.WriteLine(); // Blank line for separation
                                 // --- PART 2: Book Record ---
                                 // Create first book object
            Book book1 = new Book("The Dark", "J.R. Pandey", 200);
            Console.WriteLine("First Book:");
            Console.WriteLine(book1);

            // Create second book using 'with' expression to change title and price
            Book book2 = book1 with { Title = "Gurash ko Phool", Author = "Lali Parsad Gurash", Price = 250 };

            Console.WriteLine("\nSecond Book (modified with 'with'):");
            Console.WriteLine(book2);

            // Deconstruct second book into three variables
            var (title, author, price) = book2;
            Console.WriteLine("\nDeconstructed Second Book:");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: ${price:F2}");
        }
    }
}