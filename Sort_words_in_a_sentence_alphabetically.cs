using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Sort_words_in_a_sentence_alphabetically
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            string sorted = string.Join(" ", sentence.Split(' ').OrderBy(w => w));

            Console.WriteLine("Sorted words: " + sorted);
        }
    }
}
