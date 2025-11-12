using System;

namespace Week3WS
{
    public class TryCatch
    {
        public void NumberInput()
        {
            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();
            try
            {
                int num = int.Parse(input ?? "0");
                Console.WriteLine($"You entered => {num}");
            }
            catch (FormatException)
            {
                Console.WriteLine("⚠ Not a valid number!");
            }
            finally
            {
                Console.WriteLine("Number input completed.");
            }
        }

        public void PasswordCheck()
        {
            Console.Write("Enter password: ");
            string pwd = Console.ReadLine() ?? "";

            try
            {
                if (pwd.Length < 6)
                    throw new Exception("Password must be ≥ 6 characters!");

                Console.WriteLine("Strong enough password ✅");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
