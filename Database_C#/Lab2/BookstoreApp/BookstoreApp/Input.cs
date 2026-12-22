using System.Globalization;

namespace BookstoreApp;

// All prompts in one place. An empty line keeps the current value when editing.
public static class Input
{
    public static string Text(string label, int max, string? current = null)
    {
        while (true)
        {
            Console.Write(current is null ? $"{label}: " : $"{label} [{current}]: ");
            var s = Console.ReadLine()?.Trim() ?? "";
            if (s == "" && current is not null) return current;
            if (s != "" && s.Length <= max) return s;
            Console.WriteLine($"Enter 1-{max} characters.");
        }
    }

    public static int Number(string label, int min, int max, int? current = null)
    {
        while (true)
        {
            if (int.TryParse(Text(label, 10, current?.ToString()), out var n) && n >= min && n <= max) return n;
            Console.WriteLine($"Enter a whole number from {min} to {max}.");
        }
    }

    public static decimal Price(decimal? current = null)
    {
        while (true)
        {
            var s = Text("Price (SEK)", 10, current?.ToString("0.00", CultureInfo.InvariantCulture)).Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var p)
                && p > 0 && p < 1_000_000) return p;
            Console.WriteLine("Enter a price above 0, for example 199.50.");
        }
    }

    public static DateOnly Date(string label, DateOnly? current = null)
    {
        while (true)
        {
            var s = Text($"{label} (yyyy-MM-dd)", 10, current?.ToString("yyyy-MM-dd"));
            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", out var d)) return d;
            Console.WriteLine("Use the format yyyy-MM-dd.");
        }
    }

    // Numbered list; returns null when the user picks 0 (back).
    public static T? Pick<T>(string title, IReadOnlyList<T> items) where T : class
    {
        Console.WriteLine($"\n{title}");
        for (var i = 0; i < items.Count; i++) Console.WriteLine($" {i + 1}. {items[i]}");
        Console.WriteLine(" 0. Back");
        var n = Number("Choose", 0, items.Count);
        return n == 0 ? null : items[n - 1];
    }
}
