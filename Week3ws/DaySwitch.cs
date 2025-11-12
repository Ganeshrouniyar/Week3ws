using System;

namespace Week3WS
{
    public class DaySwitch
    {
        public void ShowDay()
        {
            Console.Write("Enter number (1-7): ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int day))
            {
                Console.WriteLine("Invalid input! Defaulting to Monday.");
                day = 1;
            }

            string dayName = day switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid!"
            };

            Console.WriteLine($"Day = {dayName}");
        }
    }
}
