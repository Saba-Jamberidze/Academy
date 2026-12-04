namespace Academy.Models;

/// <summary>Student. Enrollments and scores are stored inside the student (students.json).</summary>
internal class Student : User
{
    /// <summary>The user's role.</summary>
    public override string Role => "student";

    /// <summary>Status of the student (e.g. "Active").</summary>
    public string Status { get; set; } = "Active";

    /// <summary>Ids of the courses the student is enrolled in.</summary>
    public List<Guid> CourseIds { get; set; } = new();

    /// <summary>All scores of the student (for lessons and assignments).</summary>
    public List<ScoreEntry> Scores { get; set; } = new();

    /// <summary>Creates a student with the given data.</summary>
    public Student(string name,
                   string lastName,
                   DateOnly birthDate,
                   string username,
                   string passwordHash,
                   string email)
        : base(name, lastName, birthDate, username, passwordHash, email)
    {
    }

    /// <summary>Scores in a specific course, ordered by date.</summary>
    public IEnumerable<ScoreEntry> GetScores(Guid courseId) =>
        Scores.Where(s => s.CourseId == courseId).OrderBy(s => s.Date);

    /// <summary>Final grade in a course (e.g. "A-"), or null if there are no scores yet.</summary>
    public string? GetFinalLetter(Guid courseId) => GradeScale.FinalLetter(GetScores(courseId));

    /// <summary>Short description of the student (polymorphism).</summary>
    public override string GetInfo() => $"{Name} {LastName} ({Username})";
}