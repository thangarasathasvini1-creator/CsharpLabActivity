using System.Security.Cryptography;

namespace Day2_Activity_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            

            Console.Write("Enter your age: ");


            int age = Convert.ToInt32(Console.ReadLine());


            if (age >= 18)
            {
                Console.WriteLine("You are eligible to vote.");
            }
            else
            {
                Console.WriteLine("You are not eligible to vote.");
            }

        }
    }
}
