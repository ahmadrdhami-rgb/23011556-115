/using System;

namespace SumLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter n: ");
            int n = int.Parse(Console.ReadLine());
            int total = 0;
            for (int i = 1; i <= n; i++)
            {
                total = total + i;
            }
            Console.WriteLine("Sum is " + total);
            Console.ReadKey();
        }
    }
}