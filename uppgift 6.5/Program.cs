using System;

namespace  uppgift_6_._5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine(BiljettPris(20));
        }

        static double BiljettPris(int ålder)
        {
            if (ålder >= 7 && ålder <= 15) return 19.5;
            if (ålder <= 64) return 32;
            return 24.5;
        }
    }
}
