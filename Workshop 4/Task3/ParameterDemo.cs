using System;
using System.Collections.Generic;
using System.Text;

namespace Task3
{
    internal class ParameterDemo
    {
        // ref parameter
        public void Increase(ref int number)
        {
            number += 10;
        }

        // out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Niya Rai";
        }

        // params parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
