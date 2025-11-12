using System;
using Week3ws;

namespace Week3WS
{
    class Program
    {
        static void Main(string[] args)
        {
            var calc = new Calculator();
            var nullOps = new NullOperators();
            var ifElse = new IfElse();
            var day = new DaySwitch();
            var loops = new Loops();
            var tryCatch = new TryCatch();

            while (true)
            {
                Console.WriteLine("\n===== Week 3 Workshop (Ganesh Version) =====");
                Console.WriteLine("1. Calculator Operations");
                Console.WriteLine("2. Null Operator Demo");
                Console.WriteLine("3. Age Category (If/Else)");
                Console.WriteLine("4. Day Switch");
                Console.WriteLine("5. Loops Demo");
                Console.WriteLine("6. Try-Catch Demo");
                Console.WriteLine("7. Exit");
                Console.Write("Choose option: ");

                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int opt))
                {
                    Console.WriteLine("Invalid choice!");
                    continue;
                }

                switch (opt)
                {
                    case 1:
                        calc.Add(8, 4);
                        calc.Sub(20, 7);
                        calc.Multiply(6, 6);
                        calc.Divide(15, 3);
                        calc.OddEvenCheck(11);
                        break;
                    case 2:
                        nullOps.PerformNullChecks();
                        break;
                    case 3:
                        ifElse.AgeCategory();
                        break;
                    case 4:
                        day.ShowDay();
                        break;
                    case 5:
                        loops.RunLoops();
                        break;
                    case 6:
                        tryCatch.NumberInput();
                        tryCatch.PasswordCheck();
                        break;
                    case 7:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
