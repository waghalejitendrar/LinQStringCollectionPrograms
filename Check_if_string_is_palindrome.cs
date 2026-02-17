using System;
using System.Linq;

namespace LinQStringCollectionPrograms
{
    class Check_if_string_is_palindrome
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            bool isPalindrome = input.SequenceEqual(input.Reverse());

            Console.WriteLine(isPalindrome ? "The string is a palindrome." : "The string is not a palindrome.");
        }
    }
}
