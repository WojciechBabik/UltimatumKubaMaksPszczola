using System;

namespace BeeHiveSimulator.Utils
{
    public static class ConsoleHelper
    {
        public static void PrintHeader(string text)
        {
            Console.WriteLine("====================================");
            Console.WriteLine(text);
            Console.WriteLine("====================================");
        }

        public static void WaitForNextDay()
        {
            Console.WriteLine("Naciśnij Enter, aby przejść do następnego dnia...");
            Console.ReadLine();
        }
    }
}
