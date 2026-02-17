using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Filter_null_or_empty_values
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string> { "Alice", null, "Bob", "", "Charlie", "  ", null, "David", "" };

            var filtered = names.Where(n => !string.IsNullOrWhiteSpace(n));

            Console.WriteLine("Original list: " + string.Join(", ", names.Select(n => n == null ? "null" : "\"" + n + "\"")));
            Console.WriteLine("After filtering: " + string.Join(", ", filtered));
        }
    }
}
