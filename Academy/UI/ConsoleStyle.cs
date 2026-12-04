namespace Academy.UI;

/// <summary>Shared console styling: colors, centered headers and separator lines (no external packages).</summary>
internal static class ConsoleStyle
{
    // The line width is kept in one place so that all separators and centered texts have the same width.
    private const int Width = 60;

    /// <summary>Prints a centered title between two lines.</summary>
    /// <param name="title">The title to print.</param>
    public static void Header(string title)
    {
        Console.WriteLine(new string('=', Width));
        Line(Center(title), ConsoleColor.Cyan);
        Console.WriteLine(new string('=', Width));
    }

    /// <summary>Prints a thin separator line.</summary>
    public static void Separator() => Console.WriteLine(new string('-', Width));

    /// <summary>Prints a centered success message in green.</summary>
    public static void Success(string message) => Line(Center(message), ConsoleColor.Green);

    /// <summary>Prints a centered error message in red.</summary>
    public static void Error(string message) => Line(Center(message), ConsoleColor.Red);

    /// <summary>Prints a centered informational message in yellow.</summary>
    public static void Info(string message) => Line(Center(message), ConsoleColor.Yellow);

    /// <summary>Prints the success message in green if the operation succeeded; otherwise prints the error message in red.</summary>
    /// <param name="success">The result of the operation.</param>
    /// <param name="successMessage">Message shown on success.</param>
    /// <param name="errorMessage">Message shown on failure.</param>
    public static void Result(bool success, string successMessage, string errorMessage)
    {
        if (success)
        {
            Success(successMessage);
        }
        else
        {
            Error(errorMessage);
        }
    }

    /// <summary>Centers the text inside the line width; text that is longer than the width stays unchanged.</summary>
    public static string Center(string text)
    {
        // A multi-line text (e.g. "\ntext") is centered line by line.
        return string.Join('\n', text.Split('\n').Select(CenterLine));
    }

    /// <summary>Adds spaces in front of one line so that it appears in the middle.</summary>
    private static string CenterLine(string line)
    {
        int padding = (Width - line.Length) / 2;
        return line.Length == 0 || padding <= 0 ? line : new string(' ', padding) + line;
    }

    /// <summary>Prints a line in the given color and restores the default color afterwards.</summary>
    /// <param name="text">The text to print.</param>
    /// <param name="color">The color of the text.</param>
    public static void Line(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
