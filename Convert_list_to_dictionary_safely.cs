using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Convert_list_to_dictionary_safely
    {
        static void Main(string[] args)
        {
            var products = new[]
            {
                new { Id = 1, Name = "Laptop", Price = 999 },
                new { Id = 2, Name = "Phone", Price = 699 },
                new { Id = 3, Name = "Tablet", Price = 499 },
                new { Id = 2, Name = "Phone Case", Price = 29 }
            };

            // Safe conversion: GroupBy first to handle duplicate keys, then take the first entry
            var dictionary = products.GroupBy(p => p.Id)
                .ToDictionary(g => g.Key, g => g.First().Name);

            Console.WriteLine("List to Dictionary (safe - no duplicate key error):");
            foreach (var item in dictionary)
            {
                Console.WriteLine("Key: " + item.Key + ", Value: " + item.Value);
            }
        }
    }
}
