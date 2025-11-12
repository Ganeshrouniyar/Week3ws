using System;

namespace Week3ws
{
    public class Calculator
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"[Ganesh] {a} + {b} = {a + b}");
        }

        public void Sub(int a, int b)
        {
            Console.WriteLine($"[Ganesh] {a} - {b} = {a - b}");
        }

        public void Multiply(int a, int b)
        {
            Console.WriteLine($"[Ganesh] {a} * {b} = {a * b}");
        }

        public void Divide(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("⚠ Cannot divide by zero!");
                return;
            }
            Console.WriteLine($"[Ganesh] {a} / {b} = {(double)a / b}");
        }

        public void OddEvenCheck(int num)
        {
            string msg = (num % 2 == 0) ? "Even" : "Odd";
            string div3 = (num % 3 == 0) ? "Yes" : "No";
            Console.WriteLine($"[Ganesh] {num} is {msg}. Divisible by 3? {div3}");
        }
    }
}
