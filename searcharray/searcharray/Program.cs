using System;

namespace SearchArr
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter element " + (i + 1) + ": ");
                data[i] = int.Parse(Console.ReadLine());
            }
            Console.Write("What to search: ");
            int find = int.Parse(Console.ReadLine());
            bool isThere = false;
            for (int i = 0; i < 10; i++)
            {
                if (data[i] == find)
                {
                    isThere = true;
                    Console.WriteLine("Found at position " + i);
                    break;
                }
            }
            if (!isThere)
                Console.WriteLine("Not found");
            Console.ReadKey();
        }
    }
}