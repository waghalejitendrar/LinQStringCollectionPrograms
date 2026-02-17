using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Find_even_and_odd_numbers
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evenNumbers = numbers.Where(n => n % 2 == 0);
            var oddNumbers = numbers.Where(n => n % 2 != 0);

            Console.WriteLine("Numbers: " + string.Join(", ", numbers));
            Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
            Console.WriteLine("Odd numbers: " + string.Join(", ", oddNumbers));
        }
    }
}
