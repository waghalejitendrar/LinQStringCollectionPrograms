using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Find_most_frequent_character_in_string
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            var mostFrequent = input.GroupBy(c => c)
                .OrderByDescending(g => g.Count())
                .First();

            Console.WriteLine("Most frequent character: '" + mostFrequent.Key + "' (occurs " + mostFrequent.Count() + " times)");
        }
    }
}
