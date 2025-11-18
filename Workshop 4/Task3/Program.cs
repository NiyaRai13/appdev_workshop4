using System;
using Task3;

class Program
{
    static void Main()
    {
        ParameterDemo demo = new ParameterDemo();

        // ref parameter example
        int number = 5;
        Console.WriteLine($"Before Increase: {number}");
        demo.Increase(ref number);
        Console.WriteLine($"After Increase: {number}");

        // out parameter example
        demo.GetFullName(out string fullName);
        Console.WriteLine($"Full Name: {fullName}");

        // params parameter example
        int sum1 = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine($"Sum of 1,2,3,4,5: {sum1}");

        int sum2 = demo.SumAll(10, 20, 30);
        Console.WriteLine($"Sum of 10,20,30: {sum2}");
    }
}