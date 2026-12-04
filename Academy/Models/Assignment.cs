namespace Academy.Models;

/// <summary>An assignment that the teacher gives to the students of a course. Contains the submitted answers.</summary>
internal class Assignment
{
    /// <summary>Unique identifier of the assignment.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>Title of the assignment (cannot be empty).</summary>
    public string Title
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Title cannot be null or empty.");
            }
            field = value.Trim();
        }
    }
    /// <summary>Description of the assignment.</summary>
    public string Description { get; set; }
    /// <summary>The last day on which an answer can be submitted.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Answers submitted by the students.</summary>
    public List<Submission> Submissions { get; set; } = new();

    /// <summary>Creates an assignment.</summary>
    public Assignment(string title, string description, DateOnly dueDate)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
    }
}