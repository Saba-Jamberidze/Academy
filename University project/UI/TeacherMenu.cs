using University_project.Models;
using University_project.Services;

namespace University_project.UI;

/// <summary>ლექტორის მენიუ: კურსები, განრიგი, ქულები გაკვეთილზე, დავალების გაცემა და შეფასება.</summary>
internal class TeacherMenu
{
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

    public TeacherMenu(TeacherService teacherService, UserService userService)
    {
        this.teacherService = teacherService;
        this.userService = userService;
    }

    /// <summary>მენიუს ციკლი, სანამ ლექტორი არ გამოვა.</summary>
    public void Run()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("ლექტორის მენიუ", Options);
            switch (choice)
            {
                case 1: ConsoleInput.Execute(ShowMyCourses); break;
                case 2: ConsoleInput.Execute(ShowSchedule); break;
                case 3: ConsoleInput.Execute(ShowStudents); break;
                case 4: ConsoleInput.Execute(AddLessonScore); break;
                case 5: ConsoleInput.Execute(CreateAssignment); break;
                case 6: ConsoleInput.Execute(GradeSubmissions); break;
                case 0: return;
            }
        }
    }

    /// <summary>ათხოვებს ლექტორს თავისი აქტიური კურსის არჩევას (null = უკან).</summary>
    private Course? ChooseCourse()
    {
        List<Course> courses = teacherService.GetMyActiveCourses().ToList();
        int index = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        return index < 0 ? null : courses[index];
    }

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

    private void AddLessonScore()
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

        bool success = teacherService.AddLessonScore(course.Id, students[studentIndex].Id, title, letter);
        Console.WriteLine(success ? "ქულა დაიწერა." : "ქულის დაწერა ვერ მოხერხდა.");
    }

    private void CreateAssignment()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        string title = ConsoleInput.ReadText("დავალების სათაური");
        string description = ConsoleInput.ReadText("აღწერა");
        DateOnly dueDate = ConsoleInput.ReadDate("ვადა");

        Assignment? assignment = teacherService.CreateAssignment(course.Id, title, description, dueDate);
        Console.WriteLine(assignment is not null ? "დავალება გაიცა." : "დავალების გაცემა ვერ მოხერხდა.");
    }

    private void GradeSubmissions()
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

        bool success = teacherService.GradeSubmission(course.Id, assignment.Id, submission.Id, letter, comment);
        Console.WriteLine(success ? "დავალება შეფასდა." : "შეფასება ვერ მოხერხდა.");
    }
}