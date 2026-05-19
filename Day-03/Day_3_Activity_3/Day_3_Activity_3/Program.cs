namespace Day_3_Activity_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello, World!");



                string secretWord = "CSharp";


                string guess = "";


                while (guess != secretWord)
                {
                    Console.Write("Guess the secret word: ");
                    guess = Console.ReadLine() ?? "";

                    if (guess != secretWord)
                    {
                        Console.WriteLine("Wrong guess! Try again.");
                        Console.WriteLine();
                    }
                }

            }
        }
    }








