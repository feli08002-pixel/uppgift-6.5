using System;

namespace Uppgift6_5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine(Längst("Hej", "Världen"));  
            Console.WriteLine(Längst(5, 10));             
        }

        static string Längst(string a, string b)
        {
            return a.Length >= b.Length ? a : b;
        }

        static int Längst(int a, int b)
        {
            return a >= b ? a : b;
        }
    }
}
