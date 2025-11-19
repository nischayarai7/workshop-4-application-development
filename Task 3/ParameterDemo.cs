using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    internal class ParameterDemo
    {
        //method Increase(ref int number) that increases the number by 10.

        public void Increase(ref int number)
        {
            number += 7;
        }
        public void GetFullName(out String fullname)
        {
            fullname = "Pushpa Raj Kafle";
        }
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
