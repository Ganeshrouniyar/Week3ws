using System;

namespace Week3WS
{
    public class IfElse
    {
        public void AgeCategory()
        {
            Console.Write("Enter your age: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Invalid age input!");
                return;
            }

            if (age < 0)
                Console.WriteLine("Age cannot be negative!");
            else if (age <= 12)
                Console.WriteLine("You are a Child 😊");
            else if (age <= 19)
                Console.WriteLine("Teenager phase! Enjoy 😎");
            else if (age <= 64)
                Console.WriteLine("Adult life... Work and Responsibilities 😅");
            else
                Console.WriteLine("Senior Citizen 🧓");
        }
    }
}
