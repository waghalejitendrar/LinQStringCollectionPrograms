using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Remove_extra_spaces_from_string
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            string result = string.Join(" ", input.Split(' ').Where(w => w != ""));

            Console.WriteLine("After removing extra spaces: " + result);
        }
    }
}
