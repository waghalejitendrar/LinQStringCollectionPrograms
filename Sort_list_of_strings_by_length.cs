using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Sort_list_of_strings_by_length
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { "apple", "hi", "banana", "cat", "elephant", "go" };

            Console.WriteLine("Original list: " + string.Join(", ", words));

            var sorted = words.OrderBy(w => w.Length);

            Console.WriteLine("Sorted by length: " + string.Join(", ", sorted));
        }
    }
}
