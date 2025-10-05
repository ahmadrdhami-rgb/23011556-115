using System;

namespace MultiTable
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number for table: ");
            int x = int.Parse(Console.ReadLine());
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine(x + " * " + j + " = " + (x * j));
            }
            Console.ReadKey();
        }
    }
}