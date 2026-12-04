using Academy.Contracts;

namespace Academy.Models;

/// <summary>Base user (data shared by students, teachers and the admin).</summary>
internal class User : IEntity
{
    /// <summary>Unique identifier of the user.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>The user's role (overridden by derived classes).</summary>
    public virtual string Role => "user";
    /// <summary>First name (cannot be empty).</summary>
    public string Name
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }
            field = value.Trim();
        }
    }
    /// <summary>Last name (cannot be empty).</summary>
    public string LastName
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("LastName cannot be null or empty.");
            }
            field = value.Trim();
        }
    }

    /// <summary>Date of birth (cannot be in the future).</summary>
    public DateOnly BirthDate
    {
        get;
        set
        {
            if (value > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("BirthDate cannot be in the future.");
            }
            field = value;
        }
    }
    /// <summary>Age in full years (calculated from the date of birth).</summary>
    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            int age = today.Year - BirthDate.Year;
            if (BirthDate > today.AddYears(-age))
            {
                age--; // The birthday has not happened yet this year
            }
            return age;
        }
    }

    /// <summary>Login name (cannot be empty).</summary>
    public string Username
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Username cannot be null or empty.");
            }
            field = value.Trim();
        }
    }
    /// <summary>SHA256 hash of the password (the password itself is never stored).</summary>
    public string PasswordHash { get; set; }
    /// <summary>Email address (must contain "@").</summary>
    public string Email
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            {
                throw new ArgumentException("Email cannot be null, empty, or invalid.");
            }
            field = value.Trim();
        }
    }

    /// <summary>Creates a user. Invalid values make the property setters throw <see cref="ArgumentException"/>.</summary>
    public User(
                string name,
                string lastName,
                DateOnly birthDate,
                string username,
                string passwordHash,
                string email)
    {
        Name = name;
        LastName = lastName;
        BirthDate = birthDate;
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
    }

    /// <summary>Short description of the user (overridden by derived classes).</summary>
    public virtual string GetInfo() => $"{Name} {LastName} ({Role})";
}
