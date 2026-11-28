using University_project.Contracts;

namespace University_project.Models;

/// <summary>კურსი (ჯგუფი) თარიღებითა და ლექტორით. შეიცავს გაკვეთილებსა და დავალებებს.</summary>
internal class Course : IEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public DateOnly StartDate { get; set; }
    public Guid TeacherId { get; set; }

    /// <summary>კვირეული გაკვეთილების განრიგი.</summary>
    public List<LessonSlot> Lessons { get; set; } = new();

    /// <summary>ლექტორის მიერ გაცემული დავალებები.</summary>
    public List<Assignment> Assignments { get; set; } = new();

    /// <summary>კურსის დასრულების თარიღი (დაითვლება დაწყებისა და ხანგრძლივობიდან).</summary>
    public DateOnly EndDate => StartDate.AddMonths(DurationMonths);

    /// <summary>კურსი აქტიურია, თუ დღეს მისი დაწყებისა და დასრულების თარიღებს შორისაა.</summary>
    public bool IsActive
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return today >= StartDate && today <= EndDate;
        }
    }
}