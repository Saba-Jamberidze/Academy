namespace University_project.Models;

/// <summary>ქულის ტიპი: გაკვეთილზე დაწერილი თუ დავალებაზე.</summary>
internal enum ScoreType
{
    Lesson,
    Assignment
}

/// <summary>ერთი ქულა მოსწავლისთვის კონკრეტულ კურსზე (0-დან 12-მდე, იხ. GradeScale).</summary>
internal class ScoreEntry
{
    public Guid CourseId { get; set; }
    public ScoreType Type { get; set; }
    public string Title { get; set; }
    public int Points { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public ScoreEntry(Guid courseId, ScoreType type, string title, int points)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be null or empty.");
        }
        if (points < 0 || points > GradeScale.MaxPoints)
        {
            throw new ArgumentException($"Points must be between 0 and {GradeScale.MaxPoints}.");
        }

        CourseId = courseId;
        Type = type;
        Title = title.Trim();
        Points = points;
    }
}