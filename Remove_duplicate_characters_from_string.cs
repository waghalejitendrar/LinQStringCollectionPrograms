using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Remove_duplicate_characters_from_string
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            string result = new string(input.Distinct().ToArray());

            Console.WriteLine("After removing duplicates: " + result);
        }
    }
}
