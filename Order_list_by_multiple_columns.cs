using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Order_list_by_multiple_columns
    {
        static void Main(string[] args)
        {
            var students = new[]
            {
                new { Name = "Alice", Grade = "A", Age = 22 },
                new { Name = "Bob", Grade = "B", Age = 21 },
                new { Name = "Charlie", Grade = "A", Age = 20 },
                new { Name = "David", Grade = "B", Age = 23 },
                new { Name = "Eve", Grade = "A", Age = 21 }
            };

            var sorted = students.OrderBy(s => s.Grade).ThenBy(s => s.Age);

            Console.WriteLine("Sorted by Grade, then by Age:");
            foreach (var s in sorted)
            {
                Console.WriteLine(s.Name + " - Grade: " + s.Grade + ", Age: " + s.Age);
            }
        }
    }
}
