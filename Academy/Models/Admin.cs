namespace Academy.Models;

/// <summary>Administrator: manages courses, teachers and enrollments.</summary>
internal class Admin : User
{
    /// <summary>The user's role.</summary>
    public override string Role => "admin";

    /// <summary>Creates an admin with the given data.</summary>
    public Admin(string name,
                 string lastName,
                 DateOnly birthDate,
                 string username,
                 string passwordHash,
                 string email)
        : base(name, lastName, birthDate, username, passwordHash, email)
    {
    }
}