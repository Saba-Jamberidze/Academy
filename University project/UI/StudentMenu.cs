using University_project.Models;
using University_project.Services;

namespace University_project.UI;

/// <summary>მოსწავლის მენიუ: კურსები, განრიგი, ქულები და ჯამური შეფასება, დავალებები.</summary>
internal class StudentMenu
{
    private static readonly string[] Options =
    {
        "ჩემი კურსები",
        "ჩემი განრიგი",
        "ჩემი ქულები",
        "დავალებები (ნახვა და გაგზავნა)"
    };

    private static readonly string[] Filters =
{
        "ყველა",
        "შეფასებული",
        "შეუფასებელი (გაგზავნილი)",
        "ვადაგადაცილებული (არ გაგზავნილა)",
        "ვადიანი (ჯერ გასაგზავნი)"
    };

    private readonly StudentService studentService;

    public StudentMenu(StudentService studentService)
    {
        this.studentService = studentService;
    }

    /// <summary>მენიუს ციკლი, სანამ მოსწავლე არ გამოვა.</summary>
    public void Run()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("მოსწავლის მენიუ", Options);
            switch (choice)
            {
                case 1: ConsoleInput.Execute(ShowMyCourses); break;
                case 2: ConsoleInput.Execute(ShowSchedule); break;
                case 3: ConsoleInput.Execute(ShowScores); break;
                case 4: ConsoleInput.Execute(ShowAssignments); break;
                case 0: return;
            }
        }
    }

    /// <summary>ათხოვებს მოსწავლეს თავისი კურსის არჩევას (null = უკან).</summary>
    private Course? ChooseCourse()
    {
        List<Course> courses = studentService.GetMyCourses().ToList();
        int index = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        return index < 0 ? null : courses[index];
    }

    private void ShowMyCourses()
    {
        List<Course> courses = studentService.GetMyCourses().ToList();
        if (courses.Count == 0)
        {
            Console.WriteLine("კურსებზე ჯერ არ ხარ ჩარიცხული.");
            return;
        }

        Console.WriteLine();
        foreach (Course course in courses)
        {
            string final = studentService.GetFinalLetter(course.Id) ?? "-";
            Console.WriteLine($"{Display.CourseLabel(course)}  |  ჯამური შეფასება: {final}");
        }
    }

    private void ShowSchedule()
    {
        List<(Course Course, LessonSlot Slot)> schedule = studentService.GetMySchedule().ToList();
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

    private void ShowScores()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        List<ScoreEntry> scores = studentService.GetMyScores(course.Id).ToList();
        if (scores.Count == 0)
        {
            Console.WriteLine("ქულები ჯერ არ გაქვს.");
            return;
        }

        Console.WriteLine();
        foreach (ScoreEntry score in scores)
        {
            string type = score.Type == ScoreType.Lesson ? "გაკვეთილი" : "დავალება";
            Console.WriteLine($"{score.Date:yyyy-MM-dd}  {type}: {score.Title} - {GradeScale.ToLetter(score.Points)}");
        }

        double? average = studentService.GetFinalAverage(course.Id);
        Console.WriteLine($"\nჯამური შეფასება: {studentService.GetFinalLetter(course.Id)} (საშუალო: {average:F1} / {GradeScale.MaxPoints})");
    }

    private void ShowAssignments()
    {
        Course? course = ChooseCourse();
        if (course is null)
        {
            return;
        }

        // ფილტრის არჩევა (0 ან Enter = უკან)
        int filter = ConsoleInput.ShowMenu("დავალებების ფილტრი", Filters, "უკან");
        if (filter == 0)
        {
            return;
        }

        List<Assignment> assignments = studentService.GetAssignments(course.Id)
            .Where(a => Matches(a, filter))
            .ToList();

        int index = ConsoleInput.ChooseIndex("დავალებები", assignments, a =>
            $"{a.Title} (ვადა: {a.DueDate:yyyy-MM-dd}) - {Status(a)}");

        Assignment assignment = assignments[index];
        Console.WriteLine($"\nდავალება: {assignment.Title}");
        Console.WriteLine($"აღწერა: {assignment.Description}");
        Console.WriteLine($"ვადა: {assignment.DueDate:yyyy-MM-dd}");
        Console.WriteLine($"სტატუსი: {Status(assignment)}");

        Submission? submission = studentService.GetMySubmission(assignment);
        if (submission is not null)
        {
            // ჩემი გაგზავნილი პასუხი, შეფასება და ლექტორის კომენტარი
            Console.WriteLine($"\nშენი პასუხი ({submission.SubmittedAt:yyyy-MM-dd HH:mm}):\n{submission.AnswerText}");

            ScoreEntry? score = studentService.GetMyScores(course.Id)
                .FirstOrDefault(s => s.Type == ScoreType.Assignment && s.Title == assignment.Title);
            if (score is not null)
            {
                Console.WriteLine($"\nშეფასება: {GradeScale.ToLetter(score.Points)}");
            }
            if (!string.IsNullOrWhiteSpace(submission.TeacherComment))
            {
                Console.WriteLine($"ლექტორის კომენტარი: {submission.TeacherComment}");
            }
            return;
        }

        string answer = ConsoleInput.ReadText("\nშენი პასუხი");
        bool success = studentService.SubmitAssignment(course.Id, assignment.Id, answer);
        Console.WriteLine(success ? "პასუხი გაიგზავნა." : "გაგზავნა ვერ მოხერხდა (შესაძლოა ვადა გასულია).");
    }

    /// <summary>დავალების სტატუსი მოსწავლისთვის.</summary>
    private string Status(Assignment assignment)
    {
        Submission? submission = studentService.GetMySubmission(assignment);
        if (submission is not null)
        {
            return submission.IsGraded ? "შეფასებულია" : "გაგზავნილია, შეუფასებელია";
        }
        return assignment.DueDate < DateOnly.FromDateTime(DateTime.Today) ? "ვადა გაცდენილია" : "არ გაგზავნილა";
    }

    /// <summary>ამოწმებს, ემთხვევა თუ არა დავალება არჩეულ ფილტრს (1-ყველა ... 5-ვადიანი).</summary>
    private bool Matches(Assignment assignment, int filter)
    {
        Submission? submission = studentService.GetMySubmission(assignment);
        bool overdue = submission is null && assignment.DueDate < DateOnly.FromDateTime(DateTime.Today);

        return filter switch
        {
            2 => submission is { IsGraded: true },
            3 => submission is { IsGraded: false },
            4 => overdue,
            5 => submission is null && !overdue,
            _ => true
        };
    }
}