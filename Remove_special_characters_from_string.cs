using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Remove_special_characters_from_string
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            string result = new string(input.Where(c => char.IsLetterOrDigit(c) || c == ' ').ToArray());

            Console.WriteLine("After removing special characters: " + result);
        }
    }
}
