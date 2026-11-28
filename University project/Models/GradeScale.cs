namespace University_project.Models;

/// <summary>ასო-შეფასებების სკალა (F=0 ... A+=12) და ქულების ჯამური შეფასების დათვლა.</summary>
internal static class GradeScale
{
    // ინდექსი = რიცხვითი მნიშვნელობა
    private static readonly string[] Scale =
        { "F", "D-", "D", "D+", "C-", "C", "C+", "B-", "B", "B+", "A-", "A", "A+" };

    /// <summary>მაქსიმალური რიცხვითი ქულა (A+).</summary>
    public static int MaxPoints => Scale.Length - 1;

    /// <summary>ასოს (მაგ. "a+") გადაჰყავს რიცხვად. false, თუ ასო არასწორია.</summary>
    public static bool TryParse(string? input, out int points)
    {
        points = -1;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        points = Array.IndexOf(Scale, input.Trim().ToUpperInvariant());
        return points >= 0;
    }

    /// <summary>რიცხვს გადაჰყავს ასოდ (საჩვენებლად).</summary>
    public static string ToLetter(int points) => Scale[Math.Clamp(points, 0, MaxPoints)];

    /// <summary>
    /// შეწონილი საშუალო: დავალების წონა 2, გაკვეთილის წონა 1.
    /// აბრუნებს null-ს, თუ ქულები საერთოდ არ არის.
    /// </summary>
    public static double? Average(IEnumerable<ScoreEntry> scores)
    {
        double total = 0;
        double weightSum = 0;

        foreach (ScoreEntry score in scores)
        {
            int weight = score.Type == ScoreType.Assignment ? 2 : 1;
            total += score.Points * weight;
            weightSum += weight;
        }

        return weightSum == 0 ? null : total / weightSum;
    }

    /// <summary>ჯამური შეფასება ასოთი (მაგ. "A-") ან null, თუ ქულები არ არის.</summary>
    public static string? FinalLetter(IEnumerable<ScoreEntry> scores)
    {
        double? average = Average(scores);
        return average is null
            ? null
            : ToLetter((int)Math.Round(average.Value, MidpointRounding.AwayFromZero));
    }
}