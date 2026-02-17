using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Join_two_collections_inner_join
    {
        static void Main(string[] args)
        {
            var departments = new[]
            {
                new { Id = 1, Name = "IT" },
                new { Id = 2, Name = "HR" },
                new { Id = 3, Name = "Finance" }
            };

            var employees = new[]
            {
                new { Name = "Alice", DeptId = 1 },
                new { Name = "Bob", DeptId = 2 },
                new { Name = "Charlie", DeptId = 1 },
                new { Name = "David", DeptId = 3 },
                new { Name = "Eve", DeptId = 2 }
            };

            var result = employees.Join(departments,
                emp => emp.DeptId,
                dept => dept.Id,
                (emp, dept) => new { emp.Name, Department = dept.Name });

            Console.WriteLine("Employee - Department (Inner Join):");
            foreach (var item in result)
            {
                Console.WriteLine(item.Name + " - " + item.Department);
            }
        }
    }
}
