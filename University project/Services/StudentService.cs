using University_project.Models;

namespace University_project.Services;

/// <summary>
/// მოსწავლის სერვისი: საკუთარი კურსები, განრიგი, ქულები, ჯამური შეფასება
/// და დავალების გაგზავნა.
/// </summary>
internal class StudentService
{
    private readonly Student student;
    private readonly CourseService courseService;

    public StudentService(Student student, CourseService courseService)
    {
        this.student = student;
        this.courseService = courseService;
    }

    /// <summary>მოსწავლის ყველა კურსი.</summary>
    public IEnumerable<Course> GetMyCourses() => courseService.GetCoursesForStudent(student);

    /// <summary>მოსწავლის აქტიური კურსები.</summary>
    public IEnumerable<Course> GetMyActiveCourses() => GetMyCourses().Where(c => c.IsActive);

    /// <summary>მოსწავლის კვირეული განრიგი (აქტიური კურსების გაკვეთილები).</summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> GetMySchedule() =>
        courseService.BuildSchedule(GetMyCourses());

    /// <summary>ჩემი ქულები კურსზე (თარიღით დალაგებული).</summary>
    public IEnumerable<ScoreEntry> GetMyScores(Guid courseId) => student.GetScores(courseId);

    /// <summary>ჩემი ჯამური შეფასება კურსზე ასოთი (მაგ. "A-") ან null, თუ ქულები ჯერ არ არის.</summary>
    public string? GetFinalLetter(Guid courseId) => student.GetFinalLetter(courseId);

    /// <summary>ჩემი ჯამური საშუალო კურსზე რიცხვით (0-12) ან null.</summary>
    public double? GetFinalAverage(Guid courseId) => GradeScale.Average(student.GetScores(courseId));

    /// <summary>დავალებები კურსზე, რომელზეც ჩარიცხული ვარ (სხვა კურსზე ცარიელი სია).</summary>
    public IEnumerable<Assignment> GetAssignments(Guid courseId)
    {
        if (!student.CourseIds.Contains(courseId))
        {
            return Enumerable.Empty<Assignment>();
        }

        return courseService.GetById(courseId)?.Assignments ?? Enumerable.Empty<Assignment>();
    }

    /// <summary>
    /// აგზავნის პასუხს დავალებაზე. false, თუ კურსზე ჩარიცხული არ ვარ, დავალება არ არსებობს,
    /// ვადა გასულია ან უკვე გამიგზავნია. ცარიელი პასუხისას Submission ArgumentException-ს აგდებს.
    /// </summary>
    public bool SubmitAssignment(Guid courseId, Guid assignmentId, string answerText)
    {
        if (!student.CourseIds.Contains(courseId))
        {
            return false;
        }

        Assignment? assignment = courseService.GetById(courseId)?
            .Assignments.FirstOrDefault(a => a.Id == assignmentId);

        if (assignment is null ||
            DateOnly.FromDateTime(DateTime.Now) > assignment.DueDate ||
            assignment.Submissions.Any(s => s.StudentId == student.Id))
        {
            return false;
        }

        assignment.Submissions.Add(new Submission(student.Id, answerText));
        courseService.SaveChanges();
        return true;
    }

    /// <summary>ჩემი გაგზავნილი პასუხი დავალებაზე (null, თუ არ გამიგზავნია).</summary>
    public Submission? GetMySubmission(Assignment assignment) =>
        assignment.Submissions.FirstOrDefault(s => s.StudentId == student.Id);
}