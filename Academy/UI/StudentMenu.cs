using Academy.Models;
using Academy.Services;

namespace Academy.UI;

/// <summary>Student menu: courses, schedule, scores with the final grade, and assignments.</summary>
internal class StudentMenu
{
    /// <summary>Main menu options.</summary>
    private static readonly string[] Options =
    {
        "ჩემი კურსები",
        "ჩემი განრიგი",
        "ჩემი ქულები",
        "დავალებები (ნახვა და გაგზავნა)"
    };

    /// <summary>Assignment filter options.</summary>
    private static readonly string[] Filters =
    {
        "ყველა",
        "შეფასებული",
        "შეუფასებელი (გაგზავნილი)",
        "ვადაგადაცილებული (არ გაგზავნილა)",
        "ვადიანი (ჯერ გასაგზავნი)"
    };

    private readonly StudentService studentService;

    /// <summary>Creates the menu for one student.</summary>
    /// <param name="studentService">The service of the logged-in student.</param>
    public StudentMenu(StudentService studentService)
    {
        this.studentService = studentService;
    }

    /// <summary>Menu loop that runs until the student leaves.</summary>
    public async Task RunAsync()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("მოსწავლის მენიუ", Options);
            switch (choice)
            {
                case 1: ConsoleInput.Execute(ShowMyCourses); break;
                case 2: ConsoleInput.Execute(ShowSchedule); break;
                case 3: ConsoleInput.Execute(ShowScores); break;
                case 4: await ConsoleInput.ExecuteAsync(ShowAssignmentsAsync); break;
                case 0: return;
            }
        }
    }

    /// <summary>Lets the student choose one of their courses (going back is handled by <see cref="BackException"/>).</summary>
    private Course ChooseCourse()
    {
        List<Course> courses = studentService.GetMyCourses().ToList();
        int index = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        return courses[index];
    }

    /// <summary>Shows the student's courses with the final grade of each.</summary>
    private void ShowMyCourses()
    {
        List<Course> courses = studentService.GetMyCourses().ToList();
        if (courses.Count == 0)
        {
            ConsoleStyle.Info("კურსებზე ჯერ არ ხარ ჩარიცხული.");
            return;
        }

        Console.WriteLine();
        foreach (Course course in courses)
        {
            string final = studentService.GetFinalLetter(course.Id) ?? "-";
            Console.WriteLine($"{Display.CourseLabel(course)}  |  ჯამური შეფასება: {final}");
        }
    }

    /// <summary>Shows the student's weekly schedule.</summary>
    private void ShowSchedule()
    {
        List<(Course Course, LessonSlot Slot)> schedule = studentService.GetMySchedule().ToList();
        if (schedule.Count == 0)
        {
            ConsoleStyle.Info("განრიგი ცარიელია.");
            return;
        }

        Console.WriteLine();
        foreach (var (course, slot) in schedule)
        {
            Console.WriteLine($"{Display.SlotLabel(slot)}  {course.Name}");
        }
    }

    /// <summary>Shows the student's scores in a chosen course and the final grade.</summary>
    private void ShowScores()
    {
        Course course = ChooseCourse();

        List<ScoreEntry> scores = studentService.GetMyScores(course.Id).ToList();
        if (scores.Count == 0)
        {
            ConsoleStyle.Info("ქულები ჯერ არ გაქვს.");
            return;
        }

        Console.WriteLine();
        ConsoleStyle.Header($"ქულები: {course.Name}");
        foreach (ScoreEntry score in scores)
        {
            string type = score.Type == ScoreType.Lesson ? "გაკვეთილი" : "დავალება";
            Console.WriteLine($"{score.Date:yyyy-MM-dd}  {type}: {score.Title} - {GradeScale.ToLetter(score.Points)}");
        }

        double? average = studentService.GetFinalAverage(course.Id);
        Console.WriteLine($"\nჯამური შეფასება: {studentService.GetFinalLetter(course.Id)} (საშუალო: {average:F1} / {GradeScale.MaxPoints})");
    }

    /// <summary>
    /// Shows the assignments of a chosen course (with a filter). For an unsent assignment
    /// it reads the answer and asynchronously submits it; otherwise it shows the existing answer, grade and comment.
    /// </summary>
    private async Task ShowAssignmentsAsync()
    {
        Course course = ChooseCourse();

        // Choose a filter (0 or Enter = back)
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
            // My submitted answer, the grade and the teacher's comment
            Console.WriteLine($"\nშენი პასუხი ({submission.SubmittedAt:yyyy-MM-dd HH:mm}):\n{submission.AnswerText}");

            ScoreEntry? score = studentService.GetMyScores(course.Id)
                .FirstOrDefault(s => s.AssignmentId == assignment.Id ||
                                     (s.AssignmentId is null && s.Type == ScoreType.Assignment && s.Title == assignment.Title));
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
        bool success = await studentService.SubmitAssignmentAsync(course.Id, assignment.Id, answer);
        ConsoleStyle.Result(success, "პასუხი გაიგზავნა.", "გაგზავნა ვერ მოხერხდა (შესაძლოა ვადა გასულია).");
    }

    /// <summary>Returns the status of an assignment for this student.</summary>
    private string Status(Assignment assignment)
    {
        Submission? submission = studentService.GetMySubmission(assignment);
        if (submission is not null)
        {
            return submission.IsGraded ? "შეფასებულია" : "გაგზავნილია, შეუფასებელია";
        }
        return assignment.DueDate < DateOnly.FromDateTime(DateTime.Today) ? "ვადა გაცდენილია" : "არ გაგზავნილა";
    }

    /// <summary>Checks whether the assignment matches the chosen filter (1 = all ... 5 = still open).</summary>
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