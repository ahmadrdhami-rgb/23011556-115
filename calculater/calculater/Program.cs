using System;

namespace BasicCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("First number: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Second number: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Operation (+ - * /): ");
            string choice = Console.ReadLine();
            double result = 0;
            switch (choice)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                    result = a * b;
                    break;
                case "/":
                    if (b != 0)
                        result = a / b;
                    else
                    {
                        Console.WriteLine("Cant divide by zero");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Wrong choice");
                    return;
            }
            Console.WriteLine("Answer: " + result);
            Console.ReadKey();
        }
    }
}