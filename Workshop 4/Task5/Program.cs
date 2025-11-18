namespace Task5
{
    // DayType enum
    public enum DayType
    {
        Weekday,
        Weekend
    }

    // Book record
    public record Book(string Title, string Author, double Price);
    internal class Program
    {
        static void Main()
        {
            // Enum part
            Console.Write("Enter a day (e.g., Sunday): ");
            string dayInput = Console.ReadLine();

            DayType dayType;
            if (dayInput.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                dayInput.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
                Console.WriteLine("It is: Weekend");
            }
            else
            {
                dayType = DayType.Weekday;
                Console.WriteLine("It is: Weekday");
            }

            // Record part
            // Create first book object
            Book book1 = new Book("C# Programming", "Niya Rai", 29.99);

            // Create second object using with expression
            Book book2 = book1 with { Title = "Advanced C#", Price = 39.99 };

            // Print first object
            Console.WriteLine($"\nFirst Book: {book1}");

            // Deconstruct second object
            var (title, author, price) = book2;
            Console.WriteLine($"Deconstructed Second Book - Title: {title}, Author: {author}, Price: {price}");
        }
    }
}
