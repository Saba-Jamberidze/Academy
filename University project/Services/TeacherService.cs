using University_project.Models;

namespace University_project.Services;

/// <summary>
/// ლექტორის სერვისი: საკუთარი კურსები და განრიგი, ქულის დაწერა გაკვეთილზე,
/// დავალების გაცემა და გაგზავნილი დავალებების შეფასება.
/// ლექტორი მუშაობს მხოლოდ საკუთარ კურსებზე.
/// </summary>
internal class TeacherService
{
    private readonly Teacher teacher;
    private readonly CourseService courseService;
    private readonly UserService userService;

    public TeacherService(Teacher teacher, CourseService courseService, UserService userService)
    {
        this.teacher = teacher;
        this.courseService = courseService;
        this.userService = userService;
    }

    /// <summary>ლექტორის ყველა კურსი.</summary>
    public IEnumerable<Course> GetMyCourses() => courseService.GetCoursesForTeacher(teacher.Id);

    /// <summary>ლექტორის აქტიური კურსები.</summary>
    public IEnumerable<Course> GetMyActiveCourses() => GetMyCourses().Where(c => c.IsActive);

    /// <summary>ლექტორის კვირეული განრიგი (აქტიური კურსების გაკვეთილები).</summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> GetMySchedule() =>
        courseService.BuildSchedule(GetMyCourses());

    /// <summary>ჩემს კურსზე ჩარიცხული მოსწავლეები (სხვის კურსზე ცარიელი სია).</summary>
    public IEnumerable<Student> GetStudentsInCourse(Guid courseId) =>
        IsMyCourse(courseId) ? courseService.GetStudentsInCourse(courseId) : Enumerable.Empty<Student>();

    /// <summary>
    /// წერს მოსწავლეს ქულას გაკვეთილზე (ასოთი, მაგ. "a+"). false, თუ კურსი სხვისია,
    /// მოსწავლე კურსზე არ არის ჩარიცხული ან ასო არასწორია.
    /// </summary>
    public bool AddLessonScore(Guid courseId, Guid studentId, string title, string letter)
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
        userService.SaveStudents();
        return true;
    }

    /// <summary>
    /// აძლევს დავალებას ჩემი კურსის მოსწავლეებს. აბრუნებს null-ს, თუ კურსი ჩემი არ არის.
    /// ცარიელი სათაურისას Assignment ArgumentException-ს აგდებს.
    /// </summary>
    public Assignment? CreateAssignment(Guid courseId, string title, string description, DateOnly dueDate)
    {
        Course? course = GetMyCourseById(courseId);
        if (course is null)
        {
            return null;
        }

        var assignment = new Assignment(title, description, dueDate);
        course.Assignments.Add(assignment);
        courseService.SaveChanges();
        return assignment;
    }

    /// <summary>ჩემი კურსის შეუფასებელი გაგზავნილი პასუხები.</summary>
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
    /// აფასებს გაგზავნილ დავალებას (ასოთი, მაგ. "A-"): ქულა ემატება მოსწავლეს, პასუხი ხდება შეფასებული.
    /// false, თუ ვერ მოიძებნა, უკვე შეფასებულია ან ასო არასწორია.
    /// </summary>
    public bool GradeSubmission(Guid courseId, Guid assignmentId, Guid submissionId, string letter, string? comment = null)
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

        student.Scores.Add(new ScoreEntry(course.Id, ScoreType.Assignment, assignment.Title, points));
        submission.IsGraded = true;
        submission.TeacherComment = comment;

        userService.SaveStudents();
        courseService.SaveChanges();
        return true;
    }

    /// <summary>აბრუნებს კურსს, თუ ის ამ ლექტორისაა, სხვა შემთხვევაში null-ს.</summary>
    private Course? GetMyCourseById(Guid courseId)
    {
        Course? course = courseService.GetById(courseId);
        return course is not null && course.TeacherId == teacher.Id ? course : null;
    }

    private bool IsMyCourse(Guid courseId) => GetMyCourseById(courseId) is not null;
}