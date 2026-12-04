using Academy.Models;

namespace Academy.Services;

/// <summary>
/// Student service: own courses, schedule, scores, final grade
/// and submitting assignments.
/// </summary>
internal class StudentService
{
    private readonly Student student;
    private readonly CourseService courseService;

    /// <summary>Creates the service for one logged-in student.</summary>
    /// <param name="student">The student the service works for.</param>
    /// <param name="courseService">Shared course service.</param>
    public StudentService(Student student, CourseService courseService)
    {
        this.student = student;
        this.courseService = courseService;
    }

    /// <summary>Returns all courses of the student.</summary>
    public IEnumerable<Course> GetMyCourses() => courseService.GetCoursesForStudent(student);

    /// <summary>Returns the active courses of the student.</summary>
    public IEnumerable<Course> GetMyActiveCourses() => GetMyCourses().Where(c => c.IsActive);

    /// <summary>Returns the student's weekly schedule (lessons of active courses).</summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> GetMySchedule() =>
        courseService.BuildSchedule(GetMyCourses());

    /// <summary>Returns my scores in a course (ordered by date).</summary>
    public IEnumerable<ScoreEntry> GetMyScores(Guid courseId) => student.GetScores(courseId);

    /// <summary>Returns my final grade in a course as a letter (e.g. "A-"), or null if there are no scores yet.</summary>
    public string? GetFinalLetter(Guid courseId) => student.GetFinalLetter(courseId);

    /// <summary>Returns my final average in a course as a number (0-12), or null.</summary>
    public double? GetFinalAverage(Guid courseId) => GradeScale.Average(student.GetScores(courseId));

    /// <summary>Returns the assignments of a course I am enrolled in (an empty list for any other course).</summary>
    public IEnumerable<Assignment> GetAssignments(Guid courseId)
    {
        if (!student.CourseIds.Contains(courseId))
        {
            return Enumerable.Empty<Assignment>();
        }

        return courseService.GetById(courseId)?.Assignments ?? Enumerable.Empty<Assignment>();
    }

    /// <summary>
    /// Asynchronously submits an answer to an assignment. Returns false if I am not enrolled in the course,
    /// the assignment does not exist, the due date has passed or I have already submitted.
    /// <see cref="Submission"/> throws <see cref="ArgumentException"/> for an empty answer.
    /// </summary>
    public async Task<bool> SubmitAssignmentAsync(Guid courseId, Guid assignmentId, string answerText)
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
        await courseService.SaveChangesAsync();
        return true;
    }

    /// <summary>Returns my submitted answer for an assignment (null if I have not submitted).</summary>
    public Submission? GetMySubmission(Assignment assignment) =>
        assignment.Submissions.FirstOrDefault(s => s.StudentId == student.Id);
}
