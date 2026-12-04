using Academy.Contracts;

namespace Academy.Models;

/// <summary>A course (group) with dates and a teacher. Contains lessons and assignments.</summary>
internal class Course : IEntity
{
    /// <summary>Unique identifier of the course.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();
    /// <summary>Name of the course.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Description of the course.</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>Duration of the course in months.</summary>
    public int DurationMonths { get; set; }
    /// <summary>Start date of the course.</summary>
    public DateOnly StartDate { get; set; }
    /// <summary>Id of the teacher who leads the course.</summary>
    public Guid TeacherId { get; set; }

    /// <summary>Weekly lesson schedule.</summary>
    public List<LessonSlot> Lessons { get; set; } = new();

    /// <summary>Assignments given by the teacher.</summary>
    public List<Assignment> Assignments { get; set; } = new();

    /// <summary>End date of the course (calculated from the start date and the duration).</summary>
    public DateOnly EndDate => StartDate.AddMonths(DurationMonths);

    /// <summary>The course is active if today is between its start and end dates.</summary>
    public bool IsActive
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return today >= StartDate && today <= EndDate;
        }
    }
}