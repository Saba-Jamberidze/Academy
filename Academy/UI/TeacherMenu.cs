using Academy.Models;
using Academy.Services;

namespace Academy.UI;

/// <summary>Teacher menu: courses, schedule, lesson scores, giving and grading assignments.</summary>
internal class TeacherMenu
{
    /// <summary>Main menu options.</summary>
    private static readonly string[] Options =
    {
        "ჩემი კურსები",
        "ჩემი განრიგი",
        "მოსწავლეები კურსზე",
        "ქულის დაწერა გაკვეთილზე",
        "დავალების გაცემა",
        "გაგზავნილი დავალებების შეფასება"
    };

    private readonly TeacherService teacherService;
    private readonly UserService userService;

    /// <summary>Creates the menu for one teacher.</summary>
    /// <param name="teacherService">The service of the logged-in teacher.</param>
    /// <param name="userService">Shared user service (used to show student info).</param>
    public TeacherMenu(TeacherService teacherService, UserService userService)
    {
        this.teacherService = teacherService;
        this.userService = userService;
    }

    /// <summary>Menu loop that runs until the teacher leaves.</summary>
    public async Task RunAsync()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("ლექტორის მენიუ", Options);
            switch (choice)
            {
                case 1: ConsoleInput.Execute(ShowMyCourses); break;
                case 2: ConsoleInput.Execute(ShowSchedule); break;
                case 3: ConsoleInput.Execute(ShowStudents); break;
                case 4: await ConsoleInput.ExecuteAsync(AddLessonScoreAsync); break;
                case 5: await ConsoleInput.ExecuteAsync(CreateAssignmentAsync); break;
                case 6: await ConsoleInput.ExecuteAsync(GradeSubmissionsAsync); break;
                case 0: return;
            }
        }
    }

    /// <summary>Lets the teacher choose one of their active courses (null = back).</summary>
    private Course? ChooseCourse()
    {
        List<Course> courses = teacherService.GetMyActiveCourses().ToList();
        int index = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        return index < 0 ? null : courses[index];
    }

    /// <summary>Shows all courses of the teacher.</summary>
    private void ShowMyCourses()
    {
        List<Course> courses = teacherService.GetMyCourses().ToList();
        if (courses.Count == 0)
        {
            Console.WriteLine("კურსები ჯერ არ გაქვს.");
            return;
        }

        Console.WriteLine();
        foreach (Course course in courses)
        {
            Console.WriteLine(Display.CourseLabel(course));
        }
    }

    /// <summary>Shows the teacher's weekly schedule.</summary>
    private void ShowSchedule()
    {
        List<(Course Course, LessonSlot Slot)> schedule = teacherService.GetMySchedule().ToList();
        if (schedule.Count == 0)
        {
            Console.WriteLine("განრიგი ცარიელია.");
            return;
        }

        Console.WriteLine();
        foreach (var (course, slot) in schedule)
        {
            Console.WriteLine($"{Display.SlotLabel(slot)}  {course.Name}");
        }
    }

    /// <summary>Shows the students of a chosen course.</summary>
    private void ShowStudents()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        List<Student> students = teacherService.GetStudentsInCourse(course.Id).ToList();
        Console.WriteLine(students.Count == 0 ? "ამ კურსზე მოსწავლეები ჯერ არ არის." : string.Empty);
        foreach (Student student in students)
        {
            Console.WriteLine(student.GetInfo());
        }
    }

    /// <summary>Reads the data and asynchronously writes a lesson score for a student.</summary>
    private async Task AddLessonScoreAsync()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        List<Student> students = teacherService.GetStudentsInCourse(course.Id).ToList();
        int studentIndex = ConsoleInput.ChooseIndex("აირჩიე მოსწავლე", students, s => s.GetInfo());
        if (studentIndex < 0)
        {
            return;
        }

        string title = ConsoleInput.ReadText("გაკვეთილის სათაური (მაგ. გაკვეთილი 3)");
        string letter = ConsoleInput.ReadLetterGrade("შეფასება");

        bool success = await teacherService.AddLessonScoreAsync(course.Id, students[studentIndex].Id, title, letter);
        Console.WriteLine(success ? "ქულა დაიწერა." : "ქულის დაწერა ვერ მოხერხდა.");
    }

    /// <summary>Reads the data and asynchronously gives a new assignment to a course.</summary>
    private async Task CreateAssignmentAsync()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        string title = ConsoleInput.ReadText("დავალების სათაური");
        string description = ConsoleInput.ReadText("აღწერა");
        DateOnly dueDate = ConsoleInput.ReadDate("ვადა");

        Assignment? assignment = await teacherService.CreateAssignmentAsync(course.Id, title, description, dueDate);
        Console.WriteLine(assignment is not null ? "დავალება გაიცა." : "დავალების გაცემა ვერ მოხერხდა.");
    }

    /// <summary>Lets the teacher pick an ungraded submission and asynchronously grades it.</summary>
    private async Task GradeSubmissionsAsync()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        var pending = teacherService.GetUngradedSubmissions(course.Id).ToList();
        int index = ConsoleInput.ChooseIndex("შეუფასებელი დავალებები", pending, p =>
            $"{p.Assignment.Title} - {userService.GetById(p.Submission.StudentId)?.GetInfo()} " +
            $"({p.Submission.SubmittedAt:yyyy-MM-dd HH:mm})");

        var (assignment, submission) = pending[index];
        Console.WriteLine($"\nდავალება: {assignment.Title}");
        Console.WriteLine($"აღწერა: {assignment.Description}");
        Console.WriteLine($"მოსწავლე: {userService.GetById(submission.StudentId)?.GetInfo()}");
        Console.WriteLine($"მოსწავლის პასუხი: {submission.AnswerText}\n");

        string letter = ConsoleInput.ReadLetterGrade("შეფასება");
        string? comment = ConsoleInput.ReadOptional("კომენტარი (მაგ. რა შეცდომები ჰქონდა)");

        bool success = await teacherService.GradeSubmissionAsync(course.Id, assignment.Id, submission.Id, letter, comment);
        Console.WriteLine(success ? "დავალება შეფასდა." : "შეფასება ვერ მოხერხდა.");
    }
}