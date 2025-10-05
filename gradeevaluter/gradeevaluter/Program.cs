using System;

namespace GradeCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your marks: ");
            int score = int.Parse(Console.ReadLine());
            string g = "";
            if (score >= 85)
                g = "A";
            else if (score >= 70)
                g = "B";
            else if (score >= 55)
                g = "C";
            else if (score >= 40)
                g = "D";
            else
                g = "F";
            Console.WriteLine("Your grade is " + g);
            Console.ReadKey();
        }
    }
}