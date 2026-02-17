using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Count_occurrences_using_GroupBy
    {
        static void Main(string[] args)
        {
            List<string> fruits = new List<string> { "apple", "banana", "apple", "cherry", "banana", "apple", "cherry", "cherry", "cherry" };

            var occurrences = fruits.GroupBy(f => f)
                .Select(g => new { Fruit = g.Key, Count = g.Count() });

            Console.WriteLine("Fruits: " + string.Join(", ", fruits));
            Console.WriteLine("\nOccurrences:");
            foreach (var item in occurrences)
            {
                Console.WriteLine(item.Fruit + ": " + item.Count);
            }
        }
    }
}
