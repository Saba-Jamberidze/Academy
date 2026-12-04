using Academy.Models;

namespace Academy.UI;

/// <summary>Helper methods that turn objects into display text.</summary>
internal static class Display
{
    // Index = (int)DayOfWeek (Sunday = 0)
    private static readonly string[] DayNames =
        { "კვირა", "ორშაბათი", "სამშაბათი", "ოთხშაბათი", "ხუთშაბათი", "პარასკევი", "შაბათი" };

    /// <summary>Returns the Georgian name of the weekday.</summary>
    public static string DayName(DayOfWeek day) => DayNames[(int)day];

    /// <summary>Returns a lesson slot as text (e.g. "ორშაბათი 18:00-20:00").</summary>
    public static string SlotLabel(LessonSlot slot) =>
        $"{DayName(slot.Day)} {slot.Start.ToString("HH\\:mm")}-{slot.End.ToString("HH\\:mm")}";

    /// <summary>Returns a course as text with its dates; an inactive course is marked.</summary>
    public static string CourseLabel(Course course) =>
        $"{course.Name} ({course.StartDate:yyyy-MM-dd} - {course.EndDate:yyyy-MM-dd})" +
        (course.IsActive ? string.Empty : " [არააქტიური]");
}
