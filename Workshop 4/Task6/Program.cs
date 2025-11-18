using System;

class Program
{
    static void Main()
    {
        int marks = 0, total = 0;

        // Using TryParse for input validation
        Console.Write("Enter marks: ");
        while (!int.TryParse(Console.ReadLine(), out marks))
        {
            Console.Write("Invalid input. Please enter a valid integer for marks: ");
        }

        Console.Write("Enter total: ");
        while (!int.TryParse(Console.ReadLine(), out total) || total == 0)
        {
            Console.Write("Invalid input. Please enter a valid non-zero integer for total: ");
        }

        // Breakpoint 1: Before calculation
        double percentage = (double)marks / total * 100; // Fixed: Added cast to double

        // Breakpoint 2: After calculation
        Console.WriteLine($"Percentage: {percentage:F2}%");
    }
}