using System;

namespace RevNum
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number: ");
            int original = int.Parse(Console.ReadLine());
            int rev = 0;
            int temp = original;
            while (temp > 0)
            {
                int last = temp % 10;
                rev = rev * 10 + last;
                temp = temp / 10;
            }
            Console.WriteLine("Reversed: " + rev);
            Console.ReadKey();
        }
    }
}