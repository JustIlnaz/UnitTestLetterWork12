using System;
using System.Linq;

namespace LetterWork
{
    public class Letter
    {
        public char Symbol { get; set; }

        public Letter(char symbol)
        {
            Symbol = symbol;
        }

        public char ToUpper()
        {
            Symbol = char.ToUpper(Symbol);
            return Symbol;
        }

        public char ToLower()
        {
            Symbol = char.ToLower(Symbol);
            return Symbol;
        }

        public bool IsVowel()
        {
            char c = char.ToLower(Symbol);
            return "aeiouyаеёиоуыэюя".Contains(c);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Letter letter = new Letter('a');

            Console.WriteLine(letter.ToUpper()); // A
            Console.WriteLine(letter.ToLower()); // a
            Console.WriteLine(letter.IsVowel()); // true
        }
    }
}