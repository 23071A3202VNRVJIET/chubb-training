using System;

namespace Adv_Csharp
{
    public static class StringExtensions
    {
        public static int WordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return 0;
            return str.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string ReverseText(this string str)
        {
            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public static bool IsPalindrome(this string str)
        {
            string cleaned = str.RemoveSpaces().ToLower();
            return cleaned == cleaned.ReverseText();
        }

        public static string RemoveSpaces(this string str)
        {
            return str.Replace(" ", "");
        }
    }

    public class ExtensionMethodsDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 5: Extension Methods ===");

            string text = "Welcome to C Sharp";
            string word = "madam";

            Console.WriteLine($"Text: \"{text}\"");
            Console.WriteLine($"  WordCount: {text.WordCount()}");
            Console.WriteLine($"  ReverseText: {text.ReverseText()}");
            Console.WriteLine($"  RemoveSpaces: {text.RemoveSpaces()}");
            Console.WriteLine($"  IsPalindrome: {text.IsPalindrome()}");

            Console.WriteLine($"\nWord: \"{word}\"");
            Console.WriteLine($"  WordCount: {word.WordCount()}");
            Console.WriteLine($"  ReverseText: {word.ReverseText()}");
            Console.WriteLine($"  RemoveSpaces: {word.RemoveSpaces()}");
            Console.WriteLine($"  IsPalindrome: {word.IsPalindrome()}");

            Console.WriteLine();
        }
    }
}