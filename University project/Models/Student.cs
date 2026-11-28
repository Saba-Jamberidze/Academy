namespace University_project.Models;

/// <summary>მოსწავლე. ჩარიცხვები და ქულები მასშივე ინახება (students.json).</summary>
internal class Student : User
{
    /// <summary>მომხმარებლის როლი.</summary>
    public override string Role => "student";

    public string Status { get; set; } = "Active";

    /// <summary>იმ კურსების Id-ები, რომლებზეც მოსწავლე ჩარიცხულია.</summary>
    public List<Guid> CourseIds { get; set; } = new();

    /// <summary>მოსწავლის ყველა ქულა (გაკვეთილებისა და დავალებების).</summary>
    public List<ScoreEntry> Scores { get; set; } = new();

    public Student(string name,
                   string lastName,
                   DateOnly birthDate,
                   string username,
                   string passwordHash,
                   string email)
        : base(name, lastName, birthDate, username, passwordHash, email)
    {
    }

    /// <summary>ქულები კონკრეტულ კურსზე, თარიღით დალაგებული.</summary>
    public IEnumerable<ScoreEntry> GetScores(Guid courseId) =>
        Scores.Where(s => s.CourseId == courseId).OrderBy(s => s.Date);

    /// <summary>ჯამური შეფასება კურსზე (მაგ. "A-") ან null, თუ ქულები ჯერ არ არის.</summary>
    public string? GetFinalLetter(Guid courseId) => GradeScale.FinalLetter(GetScores(courseId));

    /// <summary>მოსწავლის მოკლე აღწერა (პოლიმორფიზმი).</summary>
    public override string GetInfo() => $"{Name} {LastName} ({Username})";
}