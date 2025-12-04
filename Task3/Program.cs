namespace Task3
{
    internal class Program
    {
        //  TASK 3 METHOD
        // Method that accepts an array and a Functional delegate condition
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int n in numbers)
            {
                if (condition(n))
                {
                    Console.WriteLine(n);
                }
            }
        }

        static void Main(string[] args)
        {
            int[] numbers = { 1, 5, 9, 13, 18, 17, 25 };

            Console.WriteLine("Even Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);  // Even condition

            Console.WriteLine("\nNumbers greater than 10:");
            ProcessNumbers(numbers, n => n > 10);      // >10 condition
        }
    }
}
