using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Count_vowels_and_consonants
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            int vowels = input.Count(c => "aeiouAEIOU".Contains(c));
            int consonants = input.Count(c => char.IsLetter(c) && !"aeiouAEIOU".Contains(c));

            Console.WriteLine("Vowels: " + vowels);
            Console.WriteLine("Consonants: " + consonants);
        }
    }
}
