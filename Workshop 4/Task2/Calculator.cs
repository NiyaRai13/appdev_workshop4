using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal class Calculator
    {
        // Void method
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method with return type
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method with optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
