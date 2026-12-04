using Academy.Models;

namespace Academy.Services;

/// <summary>
/// Teacher service: own courses and schedule, writing lesson scores,
/// giving assignments and grading submitted work.
/// A teacher works only with their own courses.
/// </summary>
internal class TeacherService
{
    private readonly Teacher teacher;
    private readonly CourseService courseService;
    private readonly UserService userService;

    /// <summary>Creates the service for one logged-in teacher.</summary>
    /// <param name="teacher">The teacher the service works for.</param>
    /// <param name="courseService">Shared course service.</param>
    /// <param name="userService">Shared user service.</param>
    public TeacherService(Teacher teacher, CourseService courseService, UserService userService)
    {
        this.teacher = teacher;
        this.courseService = courseService;
        this.userService = userService;
    }

    /// <summary>Returns all courses of the teacher.</summary>
    public IEnumerable<Course> GetMyCourses() => courseService.GetCoursesForTeacher(teacher.Id);

    /// <summary>Returns the active courses of the teacher.</summary>
    public IEnumerable<Course> GetMyActiveCourses() => GetMyCourses().Where(c => c.IsActive);

    /// <summary>Returns the teacher's weekly schedule (lessons of active courses).</summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> GetMySchedule() =>
        courseService.BuildSchedule(GetMyCourses());

    /// <summary>Returns the students enrolled in my course (an empty list for someone else's course).</summary>
    public IEnumerable<Student> GetStudentsInCourse(Guid courseId) =>
        IsMyCourse(courseId) ? courseService.GetStudentsInCourse(courseId) : Enumerable.Empty<Student>();

    /// <summary>
    /// Asynchronously writes a lesson score for a student (as a letter, e.g. "a+").
    /// Returns false if the course belongs to someone else, the student is not enrolled or the letter is invalid.
    /// </summary>
    public async Task<bool> AddLessonScoreAsync(Guid courseId, Guid studentId, string title, string letter)
    {
        if (!IsMyCourse(courseId) || !GradeScale.TryParse(letter, out int points))
        {
            return false;
        }

        if (userService.GetById(studentId) is not Student student || !student.CourseIds.Contains(courseId))
        {
            return false;
        }

        student.Scores.Add(new ScoreEntry(courseId, ScoreType.Lesson, title, points));
        await userService.SaveStudentsAsync();
        return true;
    }

    /// <summary>
    /// Asynchronously gives an assignment to the students of my course. Returns null if the course is not mine.
    /// <see cref="Assignment"/> throws <see cref="ArgumentException"/> for an empty title.
    /// </summary>
    public async Task<Assignment?> CreateAssignmentAsync(Guid courseId, string title, string description, DateOnly dueDate)
    {
        Course? course = GetMyCourseById(courseId);
        if (course is null)
        {
            return null;
        }

        var assignment = new Assignment(title, description, dueDate);
        course.Assignments.Add(assignment);
        await courseService.SaveChangesAsync();
        return assignment;
    }

    /// <summary>Returns the submitted but not yet graded answers of my course.</summary>
    public IEnumerable<(Assignment Assignment, Submission Submission)> GetUngradedSubmissions(Guid courseId)
    {
        Course? course = GetMyCourseById(courseId);
        if (course is null)
        {
            return Enumerable.Empty<(Assignment Assignment, Submission Submission)>();
        }

        return course.Assignments.SelectMany(a =>
            a.Submissions.Where(s => !s.IsGraded).Select(s => (Assignment: a, Submission: s)));
    }

    /// <summary>
    /// Asynchronously grades a submitted assignment (as a letter, e.g. "A-"): the score is added to the student
    /// and the submission becomes graded. Returns false if it was not found, is already graded or the letter is invalid.
    /// The students file and the courses file are saved concurrently.
    /// </summary>
    public async Task<bool> GradeSubmissionAsync(Guid courseId, Guid assignmentId, Guid submissionId, string letter, string? comment = null)
    {
        Course? course = GetMyCourseById(courseId);
        Assignment? assignment = course?.Assignments.FirstOrDefault(a => a.Id == assignmentId);
        Submission? submission = assignment?.Submissions.FirstOrDefault(s => s.Id == submissionId);

        if (course is null || assignment is null || submission is null ||
            submission.IsGraded || !GradeScale.TryParse(letter, out int points))
        {
            return false;
        }

        if (userService.GetById(submission.StudentId) is not Student student)
        {
            return false;
        }

        student.Scores.Add(new ScoreEntry(course.Id, ScoreType.Assignment, assignment.Title, points)
        {
            AssignmentId = assignment.Id
        });
        submission.IsGraded = true;
        submission.TeacherComment = comment;

        // The two files are independent, so both saves run at the same time.
        await Task.WhenAll(userService.SaveStudentsAsync(), courseService.SaveChangesAsync());
        return true;
    }

    /// <summary>Returns the course if it belongs to this teacher; otherwise null.</summary>
    private Course? GetMyCourseById(Guid courseId)
    {
        Course? course = courseService.GetById(courseId);
        return course is not null && course.TeacherId == teacher.Id ? course : null;
    }

    /// <summary>Checks whether the course belongs to this teacher.</summary>
    private bool IsMyCourse(Guid courseId) => GetMyCourseById(courseId) is not null;
}
