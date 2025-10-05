using System;

namespace MaxMinArr
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            int maxVal = numbers[0];
            int minVal = numbers[0];
            for (int i = 1; i < 10; i++)
            {
                if (numbers[i] > maxVal)
                    maxVal = numbers[i];
                if (numbers[i] < minVal)
                    minVal = numbers[i];
            }
            Console.WriteLine("Max is " + maxVal);
            Console.WriteLine("Min is " + minVal);
            Console.ReadKey();
        }
    }
}
