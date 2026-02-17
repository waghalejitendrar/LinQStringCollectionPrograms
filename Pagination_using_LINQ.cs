using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Pagination_using_LINQ
    {
        static void Main(string[] args)
        {
            List<string> items = Enumerable.Range(1, 20).Select(i => "Item " + i).ToList();

            int pageSize = 5;
            int totalPages = (int)Math.Ceiling(items.Count / (double)pageSize);

            Console.WriteLine("Total items: " + items.Count);
            Console.WriteLine("Page size: " + pageSize);
            Console.WriteLine("Total pages: " + totalPages);
            Console.WriteLine();

            for (int page = 1; page <= totalPages; page++)
            {
                var pageItems = items.Skip((page - 1) * pageSize).Take(pageSize);
                Console.WriteLine("Page " + page + ": " + string.Join(", ", pageItems));
            }
        }
    }
}
