using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Find_longest_word_in_a_sentence
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            string longestWord = sentence.Split(' ').OrderByDescending(w => w.Length).First();

            Console.WriteLine("Longest word: " + longestWord);
        }
    }
}
