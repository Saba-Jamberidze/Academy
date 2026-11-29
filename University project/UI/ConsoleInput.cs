using University_project.Models;

namespace University_project.UI;

/// <summary>გამონაკლისი, რომელიც ნიშნავს "მომხმარებელმა Enter დააჭირა, ვბრუნდებით უკან".</summary>
internal class BackException : Exception
{
}

/// <summary>კონსოლიდან უსაფრთხო შეყვანის დამხმარე მეთოდები. ცარიელი შეყვანა (Enter) ყველგან ნიშნავს "უკან".</summary>
internal static class ConsoleInput
{
    /// <summary>კითხულობს ხაზს; ცარიელზე აგდებს BackException-ს.</summary>
    private static string ReadLineOrBack()
    {
        string? input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            throw new BackException();
        }
        return input;
    }

    /// <summary>ელოდება Enter-ს, რომ მომხმარებელმა წაიკითხოს შედეგი.</summary>
    public static void Pause()
    {
        Console.WriteLine("\nEnter - გასაგრძელებლად...");
        Console.ReadLine();
    }

    /// <summary>კითხულობს ტექსტს (Enter = უკან).</summary>
    public static string ReadText(string prompt)
    {
        Console.Write($"{prompt} (Enter - უკან): ");
        return ReadLineOrBack();
    }

    /// <summary>კითხულობს არასავალდებულო ტექსტს (Enter = გამოტოვება, აბრუნებს null-ს).</summary>
    public static string? ReadOptional(string prompt)
    {
        Console.Write($"{prompt} (Enter - გამოტოვება): ");
        string? input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) ? null : input;
    }

    /// <summary>კითხულობს მთელ რიცხვს დიაპაზონში (Enter = უკან).</summary>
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
            Console.WriteLine("არასწორი რიცხვია, სცადე თავიდან.");
        }
    }

    /// <summary>კითხულობს თარიღს ფორმატით წწწწ-თთ-დდ (Enter = უკან).</summary>
    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (წწწწ-თთ-დდ, Enter - უკან): ");
            if (DateOnly.TryParseExact(ReadLineOrBack(), "yyyy-MM-dd", out DateOnly date))
            {
                return date;
            }
            Console.WriteLine("არასწორი თარიღია.");
        }
    }

    /// <summary>კითხულობს დროს ფორმატით სს:წწ (Enter = უკან).</summary>
    public static TimeOnly ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (სს:წწ, Enter - უკან): ");
            if (TimeOnly.TryParseExact(ReadLineOrBack(), "HH:mm", out TimeOnly time))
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

    /// <summary>კითხულობს ასო-შეფასებას (A+, B, F...) სკალის მიხედვით (Enter = უკან).</summary>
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
            Console.WriteLine("არასწორი შეფასებაა.");
        }
    }

    /// <summary>
    /// კითხულობს მნიშვნელობას და მაშინვე ამოწმებს მოდელის წესებით.
    /// არასწორზე აჩვენებს მიზეზს და იმავე ველს ისევ კითხულობს (წინა ველები არ იკარგება).
    /// </summary>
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
                Console.WriteLine($"არასწორია: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// ასუფთავებს ეკრანს, აჩვენებს დანომრილ მენიუს და აბრუნებს არჩევანს.
    /// Enter ან 0 = გამოსვლა/უკან.
    /// </summary>
    public static int ShowMenu(string title, string[] options, string exitLabel = "გამოსვლა")
    {
        Console.Clear();
        Console.WriteLine($"--- {title} ---");
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }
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
            Console.WriteLine("არასწორი არჩევანია.");
        }
    }

    /// <summary>
    /// აჩვენებს დანომრილ სიას და აბრუნებს არჩეულ ინდექსს.
    /// ცარიელ სიაზე ან Enter-ზე აგდებს BackException-ს (უკან დაბრუნება).
    /// </summary>
    public static int ChooseIndex<T>(string title, IReadOnlyList<T> items, Func<T, string> label)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("სია ცარიელია.");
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
    /// ასრულებს მოქმედებას. შემდეგ ელოდება Enter-ს, რომ შედეგი არ გაქრეს.
    /// Enter-ით "უკან" გასვლისას პაუზა არ არის.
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
            Console.WriteLine($"არასწორი მონაცემი: {ex.Message}");
        }

        Pause();
    }
}