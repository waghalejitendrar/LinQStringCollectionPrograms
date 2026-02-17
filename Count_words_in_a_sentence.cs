using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Count_words_in_a_sentence
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            int wordCount = sentence.Split(' ').Where(w => w != "").Count();

            Console.WriteLine("Word count: " + wordCount);
        }
    }
}
