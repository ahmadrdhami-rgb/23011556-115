using System;

namespace EvenOddCount
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            int evens = 0;
            int odds = 0;
            for (int i = 0; i < 10; i++)
            {
                if (arr[i] % 2 == 0)
                    evens++;
                else
                    odds++;
            }
            Console.WriteLine("Even count: " + evens);
            Console.WriteLine("Odd count: " + odds);
            Console.ReadKey();
        }
    }
}