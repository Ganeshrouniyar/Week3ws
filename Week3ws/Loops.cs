using System;

namespace Week3WS
{
    public class Loops
    {
        public void RunLoops()
        {
            Console.Write("Enter N: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int N))
            {
                Console.WriteLine("Invalid input. Using N = 5.");
                N = 5;
            }

            int sum = 0;
            for (int i = 1; i <= N; i++) sum += i;
            Console.WriteLine($"Sum 1 to {N} = {sum}");

            Console.WriteLine("While Loop (skip multiples of 4, stop at 15):");
            int n = 1;
            while (n <= 20)
            {
                if (n == 15) break;
                if (n % 4 == 0)
                {
                    n++;
                    continue;
                }
                Console.Write(n + " ");
                n++;
            }
            Console.WriteLine();

            int[] nums = { 5, 8, 11, 20 };
            int s = 0;
            foreach (int x in nums) s += x;
            Console.WriteLine("Array sum = " + s);
        }
    }
}
