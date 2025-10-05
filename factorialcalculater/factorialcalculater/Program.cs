using System;

namespace FactWhile
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number: ");
            int k = int.Parse(Console.ReadLine());
            long f = 1;
            int m = 1;
            while (m <= k)
            {
                f = f * m;
                m++;
            }
            Console.WriteLine("Factorial is " + f);
            Console.ReadKey();
        }
    }
}