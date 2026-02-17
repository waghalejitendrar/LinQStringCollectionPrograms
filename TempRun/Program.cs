using System;
using System.Linq;
using System.Collections.Generic;

namespace LinQStringCollectionPrograms
{
    class Find_employees_with_max_salary
    {
        static void Main(string[] args)
        {
            var employees = new[]
            {
                new { Name = "Alice", Salary = 75000 },
                new { Name = "Bob", Salary = 90000 },
                new { Name = "Charlie", Salary = 60000 },
                new { Name = "David", Salary = 90000 },
                new { Name = "Eve", Salary = 85000 }
            };

            int maxSalary = employees.Max(e => e.Salary);
            var topEarners = employees.Where(e => e.Salary == maxSalary);

            Console.WriteLine("All Employees:");
            foreach (var emp in employees)
                Console.WriteLine(emp.Name + " - $" + emp.Salary);

            Console.WriteLine("\nMax Salary: $" + maxSalary);
            Console.WriteLine("Employees with max salary: " + string.Join(", ", topEarners.Select(e => e.Name)));
        }
    }
}
