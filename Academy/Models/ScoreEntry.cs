namespace Academy.Models;

/// <summary>Score type: given for a lesson or for an assignment.</summary>
internal enum ScoreType
{
    /// <summary>Score given for a lesson.</summary>
    Lesson,
    /// <summary>Score given for an assignment.</summary>
    Assignment
}

/// <summary>One score of a student in a specific course (0 to 12, see <see cref="GradeScale"/>).</summary>
internal class ScoreEntry
{
    /// <summary>Id of the course the score belongs to.</summary>
    public Guid CourseId { get; set; }
    /// <summary>Whether the score is for a lesson or an assignment.</summary>
    public ScoreType Type { get; set; }
    /// <summary>
    /// Id of the assignment this score was given for (null for lesson scores and for old data).
    /// Used to match a score with its assignment even if two assignments have the same title.
    /// </summary>
    public Guid? AssignmentId { get; set; }

    /// <summary>Title of the lesson or assignment.</summary>
    public string Title { get; set; }
    /// <summary>Numeric value of the score (0-12).</summary>
    public int Points { get; set; }
    /// <summary>Date when the score was given.</summary>
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    /// <summary>Creates a score. Throws <see cref="ArgumentException"/> for an empty title or out-of-range points.</summary>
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