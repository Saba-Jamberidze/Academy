namespace Academy.Models;

/// <summary>Teacher. Courses are linked to the teacher through <c>Course.TeacherId</c>.</summary>
internal class Teacher : User
{
    /// <summary>The user's role.</summary>
    public override string Role => "teacher";

    /// <summary>Specialization (e.g. "C#", "Web", "Python").</summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>Creates a teacher with the given data.</summary>
    public Teacher(string name,
                   string lastName,
                   DateOnly birthDate,
                   string username,
                   string passwordHash,
                   string email)
        : base(name, lastName, birthDate, username, passwordHash, email)
    {
    }

    /// <summary>Short description of the teacher (polymorphism).</summary>
    public override string GetInfo() =>
        $"{Name} {LastName}, ლექტორი ({Specialization})";
}