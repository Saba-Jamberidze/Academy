using Academy.Models;

namespace Academy.UI;

/// <summary>Exception that means "the user pressed Enter, so we go back".</summary>
internal class BackException : Exception
{
}

/// <summary>Helper methods for safe console input. Empty input (Enter) means "back" everywhere.</summary>
internal static class ConsoleInput
{
    /// <summary>Reads a line; throws <see cref="BackException"/> on empty input.</summary>
    private static string ReadLineOrBack()
    {
        string? input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            throw new BackException();
        }
        return input;
    }

    /// <summary>Waits for Enter so that the user can read the result.</summary>
    public static void Pause()
    {
        Console.WriteLine("\nEnter - გასაგრძელებლად...");
        Console.ReadLine();
    }

    /// <summary>Reads text (Enter = back).</summary>
    public static string ReadText(string prompt)
    {
        Console.Write($"{prompt} (Enter - უკან): ");
        return ReadLineOrBack();
    }

    /// <summary>Reads optional text (Enter = skip, returns null).</summary>
    public static string? ReadOptional(string prompt)
    {
        Console.Write($"{prompt} (Enter - გამოტოვება): ");
        string? input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) ? null : input;
    }

    /// <summary>Reads an integer within a range (Enter = back).</summary>
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ({min}-{max}, Enter - უკან): ");
            string input = ReadLineOrBack();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }
            ConsoleStyle.Error("არასწორი რიცხვია, სცადე თავიდან.");
        }
    }

    /// <summary>Reads a date in the format yyyy-MM-dd (Enter = back).</summary>
    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (წწწწ-თთ-დდ, Enter - უკან): ");
            if (DateOnly.TryParseExact(ReadLineOrBack(), "yyyy-MM-dd", out DateOnly date))
            {
                return date;
            }
            ConsoleStyle.Error("არასწორი თარიღია.");
        }
    }

    /// <summary>Reads a time in the format HH:mm (Enter = back).</summary>
    public static TimeOnly ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (სს:წწ, Enter - უკან): ");
            if (TimeOnly.TryParseExact(ReadLineOrBack(), "HH:mm", out TimeOnly time))
            {
                return time;
            }
            ConsoleStyle.Error("არასწორი დროა.");
        }
    }

    /// <summary>Lets the user choose a weekday (1 = Monday ... 7 = Sunday).</summary>
    public static DayOfWeek ReadDay()
    {
        for (int i = 1; i <= 7; i++)
        {
            Console.WriteLine($"  {i}. {Display.DayName((DayOfWeek)(i % 7))}");
        }

        int choice = ReadInt("კვირის დღე", 1, 7);
        return (DayOfWeek)(choice % 7);
    }

    /// <summary>Reads a letter grade (A+, B, F...) according to the grade scale (Enter = back).</summary>
    public static string ReadLetterGrade(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (F, D-, D, D+, C-, C, C+, B-, B, B+, A-, A, A+; Enter - უკან): ");
            string input = ReadLineOrBack();
            if (GradeScale.TryParse(input, out _))
            {
                return input;
            }
            ConsoleStyle.Error("არასწორი შეფასებაა.");
        }
    }

    /// <summary>
    /// Reads a value and immediately validates it with the model's rules.
    /// On invalid input it shows the reason and asks for the same field again (earlier fields are kept).
    /// </summary>
    /// <param name="read">Reads the raw value.</param>
    /// <param name="validate">Validates the value; throws <see cref="ArgumentException"/> if it is invalid.</param>
    public static T ReadValid<T>(Func<T> read, Action<T> validate)
    {
        while (true)
        {
            T value = read();
            try
            {
                validate(value);
                return value;
            }
            catch (ArgumentException ex)
            {
                ConsoleStyle.Error($"არასწორია: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Clears the screen, shows a numbered menu and returns the choice.
    /// Enter or 0 = exit/back.
    /// </summary>
    public static int ShowMenu(string title, string[] options, string exitLabel = "გამოსვლა")
    {
        Console.Clear();
        ConsoleStyle.Header(title);

        // The menu items are printed from the array in a loop.
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }

        ConsoleStyle.Separator();
        Console.WriteLine($"0. {exitLabel} (ან Enter)");

        while (true)
        {
            Console.Write("არჩევანი: ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }
            if (int.TryParse(input, out int value) && value >= 0 && value <= options.Length)
            {
                return value;
            }
            ConsoleStyle.Error("არასწორი არჩევანია.");
        }
    }

    /// <summary>
    /// Shows a numbered list and returns the chosen index.
    /// Throws <see cref="BackException"/> on an empty list or on Enter (go back).
    /// </summary>
    public static int ChooseIndex<T>(string title, IReadOnlyList<T> items, Func<T, string> label)
    {
        if (items.Count == 0)
        {
            ConsoleStyle.Info("სია ცარიელია.");
            Pause();
            throw new BackException();
        }

        Console.WriteLine($"\n{title}");
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {label(items[i])}");
        }

        return ReadInt("არჩევანი", 1, items.Count) - 1;
    }

    /// <summary>
    /// Runs a synchronous action, then waits for Enter so that the result does not disappear.
    /// There is no pause when the user leaves with Enter ("back").
    /// </summary>
    public static void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (BackException)
        {
            return;
        }
        catch (ArgumentException ex)
        {
            ConsoleStyle.Error($"არასწორი მონაცემი: {ex.Message}");
        }

        Pause();
    }

    /// <summary>
    /// Awaits an asynchronous action, then waits for Enter so that the result does not disappear.
    /// There is no pause when the user leaves with Enter ("back").
    /// </summary>
    public static async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (BackException)
        {
            return;
        }
        catch (ArgumentException ex)
        {
            ConsoleStyle.Error($"არასწორი მონაცემი: {ex.Message}");
        }

        Pause();
    }
}
