namespace Academy.Models;

/// <summary>One weekly lesson slot (e.g. Monday 18:00-20:00).</summary>
internal class LessonSlot
{
    /// <summary>Day of the week of the lesson.</summary>
    public DayOfWeek Day { get; }
    /// <summary>Start time of the lesson.</summary>
    public TimeOnly Start { get; }
    /// <summary>End time of the lesson.</summary>
    public TimeOnly End { get; }

    /// <summary>Creates a lesson slot. Throws <see cref="ArgumentException"/> if the end is not later than the start.</summary>
    public LessonSlot(DayOfWeek day, TimeOnly start, TimeOnly end)
    {
        if (end <= start)
        {
            throw new ArgumentException("End time must be later than start time.");
        }

        Day = day;
        Start = start;
        End = end;
    }
}