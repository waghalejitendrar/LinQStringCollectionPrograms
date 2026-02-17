using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Convert_string_to_title_case
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            string titleCase = string.Join(" ", input.Split(' ')
                .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));

            Console.WriteLine("Title Case: " + titleCase);
        }
    }
}
