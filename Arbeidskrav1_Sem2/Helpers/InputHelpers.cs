namespace Arbeidskrav1_Sem2.Helpers;

public class InputHelpers
{
    /// <summary>
    /// Reads and TryParses int inputs
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out var value))
                return value;

            Console.WriteLine("Invalid input. Please enter a whole number (e.g., -12, 0, 42).");
        }
    }
    
    /// <summary>
    /// Reads and TryParses double inputs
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
            
            if (double.TryParse(s, out var value))
                return value;

            Console.WriteLine("Invalid input. Please enter a number (e.g., -2.5, 0, 3,14).");
        }
    }
}