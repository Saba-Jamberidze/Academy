namespace Academy.Models;

/// <summary>Letter grade scale (F=0 ... A+=12) and calculation of the final grade from scores.</summary>
internal static class GradeScale
{
    // Index = numeric value
    private static readonly string[] Scale =
        { "F", "D-", "D", "D+", "C-", "C", "C+", "B-", "B", "B+", "A-", "A", "A+" };

    /// <summary>Maximum numeric score (A+).</summary>
    public static int MaxPoints => Scale.Length - 1;

    /// <summary>Converts a letter (e.g. "a+") to a number. Returns false if the letter is invalid.</summary>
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

    /// <summary>Converts a number to a letter (for display).</summary>
    public static string ToLetter(int points) => Scale[Math.Clamp(points, 0, MaxPoints)];

    /// <summary>
    /// Weighted average: an assignment has weight 2, a lesson has weight 1.
    /// Returns null if there are no scores at all.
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

    /// <summary>Final grade as a letter (e.g. "A-"), or null if there are no scores.</summary>
    public static string? FinalLetter(IEnumerable<ScoreEntry> scores)
    {
        double? average = Average(scores);
        return average is null
            ? null
            : ToLetter((int)Math.Round(average.Value, MidpointRounding.AwayFromZero));
    }
}