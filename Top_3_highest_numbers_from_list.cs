using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Top_3_highest_numbers_from_list
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 45, 12, 78, 34, 99, 23, 67, 88, 56, 10 };

            var top3 = numbers.OrderByDescending(n => n).Take(3);

            Console.WriteLine("Numbers: " + string.Join(", ", numbers));
            Console.WriteLine("Top 3 highest: " + string.Join(", ", top3));
        }
    }
}
