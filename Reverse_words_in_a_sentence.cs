using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Reverse_words_in_a_sentence
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            string reversed = string.Join(" ", sentence.Split(' ').Reverse());

            Console.WriteLine("Reversed words: " + reversed);
        }
    }
}
