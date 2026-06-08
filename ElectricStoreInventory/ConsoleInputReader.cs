using System;

namespace ElectricStoreInventory
{
    public static class ConsoleInputReader
    {
        // Reusable text validator (ensures non-empty input)
        public static string ReadRequiredString(string prompt, string errorMessage)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        throw new ArgumentException(errorMessage);
                    }
                    return input; // Success, return the text
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        // Reusable Integer validator
        public static int ReadInt(string prompt, string errorMessage)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    return int.Parse(Console.ReadLine() ?? "0"); // Success, return the number
                }
                catch (Exception)
                {
                    Console.WriteLine($"Error: {errorMessage}");
                }
            }
        }

        // Reusable Double validator
        public static double ReadDouble(string prompt, string errorMessage)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    return double.Parse(Console.ReadLine() ?? "0.0"); // Success, return the decimal
                }
                catch (Exception)
                {
                    Console.WriteLine($"Error: {errorMessage}");
                }
            }
        }
    }
}