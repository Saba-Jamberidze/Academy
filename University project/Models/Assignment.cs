namespace University_project.Models;

/// <summary>დავალება, რომელსაც ლექტორი აძლევს კურსის მოსწავლეებს. შეიცავს გაგზავნილ პასუხებს.</summary>
internal class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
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
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }

    /// <summary>მოსწავლეების გაგზავნილი პასუხები.</summary>
    public List<Submission> Submissions { get; set; } = new();

    public Assignment(string title, string description, DateOnly dueDate)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
    }
}