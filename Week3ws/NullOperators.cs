using System;

namespace Week3WS
{
    public class NullOperators
    {
        public void PerformNullChecks()
        {
            // Step 1: Declare username as null initially
            string? username = null;

            // Step 2: Ask user to enter username (can press Enter to leave blank)
            Console.Write("Enter your username (or leave blank): ");
            string? input = Console.ReadLine();

            // If user typed something, assign it to username
            if (!string.IsNullOrWhiteSpace(input))
            {
                username = input;
            }

            // Step 3: Use ternary operator ? :
            Console.WriteLine(username == null
                ? "Username is not available (Ternary Operator)"
                : $"Username entered: {username}");

            // Step 4: Use null-coalescing operator ??
            Console.WriteLine(username ?? "Username is not available (Null-Coalescing Operator)");

            // Step 5: Use null-coalescing assignment ??=
            username ??= "GuestUser";
            Console.WriteLine($"After ??= assignment, username = {username}");
        }
    }
}
