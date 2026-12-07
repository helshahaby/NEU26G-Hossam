using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine() ?? "";

        // Find all valid numeric substrings.
        List<(int Start, int Length, long Value)> matches = FindValidNumbers(input);

        Console.WriteLine();
        Console.WriteLine("Valid substrings:");
        Console.WriteLine();

        // Print the complete input once for every valid substring.
        foreach (var match in matches)
        {
            PrintHighlightedString(input, match.Start, match.Length);
        }

        // Calculate the total value of all valid numbers.
        long total = CalculateTotal(matches);

        Console.WriteLine();
        Console.WriteLine($"Total = {total}");
    }

    static List<(int Start, int Length, long Value)> FindValidNumbers(string text)
    {
        var matches = new List<(int Start, int Length, long Value)>();

        // Try every character as a possible starting position.
        for (int start = 0; start < text.Length; start++)
        {
            // A valid substring must start with a digit.
            if (!char.IsDigit(text[start]))
                continue;

            char firstDigit = text[start];

            // Search forward from the starting digit.
            for (int end = start + 1; end < text.Length; end++)
            {
                // The substring may contain digits only.
                if (!char.IsDigit(text[end]))
                    break;

                // We have found the next occurrence of the starting digit.
                if (text[end] == firstDigit)
                {
                    string numberText = text.Substring(start, end - start + 1);

                    // TryParse avoids crashing if a very large number is found.
                    if (long.TryParse(numberText, out long value))
                    {
                        matches.Add((start, end - start + 1, value));
                    }

                    // The starting digit is not allowed to appear between
                    // the first and last positions, so we stop here.
                    break;
                }
            }
        }

        return matches;
    }

    static void PrintHighlightedString(string text, int start, int length)
    {
        // Print the part before the matching substring.
        Console.Write(text.Substring(0, start));

        // Change the color for the matching substring.
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(text.Substring(start, length));

        // Restore the original console color.
        Console.ResetColor();

        // Print the rest of the original string.
        Console.WriteLine(text.Substring(start + length));
    }

    static long CalculateTotal(List<(int Start, int Length, long Value)> matches)
    {
        long total = 0;

        // Add the value of every valid substring.
        foreach (var match in matches)
        {
            total += match.Value;
        }

        return total;
    }
}