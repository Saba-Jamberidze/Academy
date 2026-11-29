using University_project.Models;

namespace University_project.UI;

/// <summary>კონსოლიდან უსაფრთხო შეყვანის დამხმარე მეთოდები (ვალიდაციით).</summary>
internal static class ConsoleInput
{
    /// <summary>კითხულობს არაცარიელ ტექსტს.</summary>
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                return input;
            }
            Console.WriteLine("ველი ცარიელი ვერ იქნება.");
        }
    }

    /// <summary>კითხულობს მთელ რიცხვს მითითებულ დიაპაზონში.</summary>
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ({min}-{max}): ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine("არასწორი რიცხვია, სცადე თავიდან.");
        }
    }

    /// <summary>კითხულობს თარიღს ფორმატით წწწწ-თთ-დდ.</summary>
    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (წწწწ-თთ-დდ, მაგ. 2026-12-01): ");
            if (DateOnly.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd", out DateOnly date))
            {
                return date;
            }
            Console.WriteLine("არასწორი თარიღია.");
        }
    }

    /// <summary>კითხულობს დროს ფორმატით სს:წწ.</summary>
    public static TimeOnly ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (სს:წწ, მაგ. 18:30): ");
            if (TimeOnly.TryParseExact(Console.ReadLine()?.Trim(), "HH:mm", out TimeOnly time))
            {
                return time;
            }
            Console.WriteLine("არასწორი დროა.");
        }
    }

    /// <summary>ათხოვებს კვირის დღის არჩევას (1 = ორშაბათი ... 7 = კვირა).</summary>
    public static DayOfWeek ReadDay()
    {
        for (int i = 1; i <= 7; i++)
        {
            Console.WriteLine($"  {i}. {Display.DayName((DayOfWeek)(i % 7))}");
        }

        int choice = ReadInt("კვირის დღე", 1, 7);
        return (DayOfWeek)(choice % 7);
    }

    /// <summary>კითხულობს ასო-შეფასებას (A+, B, F...) და ამოწმებს სკალის მიხედვით.</summary>
    public static string ReadLetterGrade(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (F, D-, D, D+, C-, C, C+, B-, B, B+, A-, A, A+): ");
            string? input = Console.ReadLine();
            if (GradeScale.TryParse(input, out _))
            {
                return input!.Trim();
            }
            Console.WriteLine("არასწორი შეფასებაა.");
        }
    }

    /// <summary>აჩვენებს დანომრილ მენიუს და აბრუნებს არჩევანს (0 = გამოსვლა).</summary>
    public static int ShowMenu(string title, string[] options, string exitLabel = "გამოსვლა")
    {
        Console.WriteLine($"\n--- {title} ---");
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }
        Console.WriteLine($"0. {exitLabel}");

        return ReadInt("არჩევანი", 0, options.Length);
    }

    /// <summary>
    /// აჩვენებს დანომრილ სიას და აბრუნებს არჩეული ელემენტის ინდექსს.
    /// -1 ნიშნავს, რომ სია ცარიელია ან მომხმარებელმა აირჩია "უკან".
    /// </summary>
    public static int ChooseIndex<T>(string title, IReadOnlyList<T> items, Func<T, string> label)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("სია ცარიელია.");
            return -1;
        }

        Console.WriteLine($"\n{title}");
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {label(items[i])}");
        }
        Console.WriteLine("  0. უკან");

        return ReadInt("არჩევანი", 0, items.Count) - 1;
    }

    /// <summary>ასრულებს მოქმედებას და არასწორი მონაცემების გამონაკლისს ტექსტად აჩვენებს.</summary>
    public static void Try(Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"არასწორი მონაცემი: {ex.Message}");
        }
    }
}