namespace Arbeidskrav1_Sem2.Helpers;

public static class InputHelpers
{
    /// <summary>
    /// Reads and TryParses positive
    /// int inputs.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();

            if (int.TryParse(s, out var value) && value >= 0)
                return value;

            Console.WriteLine("Invalid input.");
        }
    }

    /// <summary>
    /// Reads and TryParses positive
    /// double inputs.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();

            // Normalized decimal separator
            s = s?.Trim().Replace('.', ',');

            if (double.TryParse(s, out var value) && value >= 0)
                return value;

            Console.WriteLine("Invalid input. Please enter a number (e.g., 2.5, 0, 3,14).");
        }
    }

    /// <summary>
    /// Reads and validates string
    /// input - error message if null or whitespace.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Required field - Cannot be empty.");
        }
    }

    /// <summary>
    /// Reads and validates an
    /// email address input.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static string ReadEmailAddress(string prompt)
    {
        while (true)
        {
            string emailInput = ReadRequiredString(prompt);

            if (emailInput.Contains('@'))
                return emailInput;

            Console.WriteLine("Invalid email address. Must contain '@'.");
        }
    }

    /// <summary>
    /// Reads and validates user input
    /// in menus.
    /// </summary>
    /// <param name="prompt"></param>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <returns></returns>
    public static int ReadMenuChoice(string prompt, int min, int max)
    {
        while (true)
        {
            int value = ReadInt(prompt);

            if (value >= min && value <= max)
                return value;

            Console.WriteLine($"Invalid choice. Enter a number between {min} and {max}.");
        }

    }

    /// <summary>
    /// Reads and validates an int
    /// input for month, 1 - 12.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int ReadMonth(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            
            if (value >= 1 && value <= 12)
                return value;

            Console.WriteLine("Invalid month. Choose between 1 and 12.");
        }
    }
}
