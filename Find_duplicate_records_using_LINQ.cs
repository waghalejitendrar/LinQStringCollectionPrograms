using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Find_duplicate_records_using_LINQ
    {
        static void Main(string[] args)
        {
            var employees = new[]
            {
                new { Name = "Alice", Department = "IT" },
                new { Name = "Bob", Department = "HR" },
                new { Name = "Alice", Department = "IT" },
                new { Name = "Charlie", Department = "Finance" },
                new { Name = "Bob", Department = "HR" },
                new { Name = "David", Department = "IT" }
            };

            var duplicates = employees.GroupBy(e => new { e.Name, e.Department })
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            Console.WriteLine("All Records:");
            foreach (var emp in employees)
                Console.WriteLine(emp.Name + " - " + emp.Department);

            Console.WriteLine("\nDuplicate Records:");
            foreach (var dup in duplicates)
                Console.WriteLine(dup.Name + " - " + dup.Department);
        }
    }
}
