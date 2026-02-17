using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Group_strings_by_length
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { "hi", "apple", "go", "banana", "cat", "dog", "elephant", "fig" };

            Console.WriteLine("Original list: " + string.Join(", ", words));

            var groups = words.GroupBy(w => w.Length);

            Console.WriteLine("\nGrouped by length:");
            foreach (var group in groups)
            {
                Console.WriteLine("Length " + group.Key + ": " + string.Join(", ", group));
            }
        }
    }
}
