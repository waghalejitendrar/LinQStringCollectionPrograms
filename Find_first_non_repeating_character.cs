using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Find_first_non_repeating_character
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            var result = input.GroupBy(c => c)
                .Where(g => g.Count() == 1)
                .Select(g => g.Key)
                .FirstOrDefault();

            if (result != '\0')
                Console.WriteLine("First non-repeating character: " + result);
            else
                Console.WriteLine("No non-repeating character found.");
        }
    }
}
