using University_project.Models;

namespace University_project.UI;

/// <summary>ობიექტების ტექსტური ჩვენების დამხმარე მეთოდები.</summary>
internal static class Display
{
    // ინდექსი = (int)DayOfWeek (კვირა = 0)
    private static readonly string[] DayNames =
        { "კვირა", "ორშაბათი", "სამშაბათი", "ოთხშაბათი", "ხუთშაბათი", "პარასკევი", "შაბათი" };

    /// <summary>კვირის დღის ქართული დასახელება.</summary>
    public static string DayName(DayOfWeek day) => DayNames[(int)day];

    /// <summary>გაკვეთილის სლოტი ტექსტად (მაგ. "ორშაბათი 18:00-20:00").</summary>
    public static string SlotLabel(LessonSlot slot) =>
        $"{DayName(slot.Day)} {slot.Start.ToString("HH\\:mm")}-{slot.End.ToString("HH\\:mm")}";

    /// <summary>კურსი ტექსტად თარიღებით; არააქტიური კურსი მონიშნულია.</summary>
    public static string CourseLabel(Course course) =>
        $"{course.Name} ({course.StartDate:yyyy-MM-dd} - {course.EndDate:yyyy-MM-dd})" +
        (course.IsActive ? string.Empty : " [არააქტიური]");
}