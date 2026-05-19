namespace Day_3_Activity_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.Write("Enter a positive number (N): ");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            
            for (int i = 1; i <= n; i++)
            {
                sum = sum + i;
            }

           Console.WriteLine(sum);
            Console.WriteLine("Sum of numbers from 1 to " + n + " is: " + sum);

            Console.ReadKey();
        }
    }
}
