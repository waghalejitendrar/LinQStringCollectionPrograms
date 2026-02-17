using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Find_duplicate_words_in_sentence
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            var duplicates = sentence.Split(' ')
                .GroupBy(w => w, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            if (duplicates.Any())
                Console.WriteLine("Duplicate words: " + string.Join(", ", duplicates));
            else
                Console.WriteLine("No duplicate words found.");
        }
    }
}
