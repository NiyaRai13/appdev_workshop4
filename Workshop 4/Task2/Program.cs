using System;
using Task2;

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        // Call methods
        calc.PrintWelcome();

        int sum = calc.Add(5, 3);
        Console.WriteLine($"Addition: 5 + 3 = {sum}");

        int product1 = calc.Multiply(4, 5);
        Console.WriteLine($"Multiplication: 4 * 5 = {product1}");

        int product2 = calc.Multiply(7); // Using default parameter
        Console.WriteLine($"Multiplication: 7 * 1 = {product2}");
    }
}