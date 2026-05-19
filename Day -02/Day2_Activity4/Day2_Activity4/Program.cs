using System;

namespace Day2_Activity4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            double basePrice = 12.50;
            double finalPrice =  basePrice;

            Console.Write("enter your age");
            int age = Convert .ToInt32(Console.ReadLine());

            Console.Write("Are you a student? (yes/no): ");
            string student = Console.ReadLine().ToLower();

            if (age <= 12 || age >= 65)

            {
                finalPrice = basePrice * 0.50;
            }
            else if (student == "yes")
            {
                finalPrice = basePrice * 0.75;
            }

            Console.WriteLine("Final Ticket Price: $" + finalPrice);

            Console.ReadLine();





        }
    }
}
