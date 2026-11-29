using University_project.Models;
using University_project.Services;

namespace University_project.UI;

/// <summary>ადმინის მენიუ: ლექტორები, კურსები, განრიგი, ჩარიცხვა, მომხმარებლების ნახვა.</summary>
internal class AdminMenu
{
    private static readonly string[] Options =
    {
        "ლექტორის დამატება",
        "კურსის შექმნა",
        "გაკვეთილის დამატება განრიგში",
        "მოსწავლის ჩარიცხვა კურსზე",
        "ყველა მომხმარებლის ნახვა",
        "ყველა კურსის ნახვა"
    };

    private readonly AdminService adminService;
    private readonly UserService userService;
    private readonly CourseService courseService;

    public AdminMenu(AdminService adminService, UserService userService, CourseService courseService)
    {
        this.adminService = adminService;
        this.userService = userService;
        this.courseService = courseService;
    }

    /// <summary>მენიუს ციკლი, სანამ ადმინი არ გამოვა.</summary>
    public void Run()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("ადმინის მენიუ", Options);
            switch (choice)
            {
                case 1: ConsoleInput.Try(AddTeacher); break;
                case 2: ConsoleInput.Try(CreateCourse); break;
                case 3: ConsoleInput.Try(AddLesson); break;
                case 4: ConsoleInput.Try(EnrollStudent); break;
                case 5: ShowUsers(); break;
                case 6: ShowCourses(); break;
                case 0: return;
            }
        }
    }

    private void AddTeacher()
    {
        string name = ConsoleInput.ReadText("სახელი");
        string lastName = ConsoleInput.ReadText("გვარი");
        DateOnly birthDate = ConsoleInput.ReadDate("დაბადების თარიღი");
        string username = ConsoleInput.ReadText("მომხმარებლის სახელი");
        string password = ConsoleInput.ReadText("პაროლი (მინიმუმ 4 სიმბოლო)");
        string email = ConsoleInput.ReadText("ელფოსტა");
        string specialization = ConsoleInput.ReadText("სპეციალიზაცია");

        bool success = adminService.AddTeacher(name, lastName, birthDate, username, password, email, specialization);
        Console.WriteLine(success
            ? "ლექტორი დაემატა."
            : "მომხმარებლის სახელი დაკავებულია ან პაროლი ძალიან მოკლეა.");
    }

    private void CreateCourse()
    {
        var teachers = userService.GetAllTeachers();
        int teacherIndex = ConsoleInput.ChooseIndex("აირჩიე ლექტორი", teachers, t => t.GetInfo());
        if (teacherIndex < 0)
        {
            return;
        }

        string name = ConsoleInput.ReadText("კურსის სახელი");
        string description = ConsoleInput.ReadText("აღწერა");
        int months = ConsoleInput.ReadInt("ხანგრძლივობა თვეებში", 1, 36);
        DateOnly startDate = ConsoleInput.ReadDate("დაწყების თარიღი");

        Course? course = adminService.CreateCourse(name, description, months, startDate, teachers[teacherIndex].Id);
        Console.WriteLine(course is not null ? "კურსი შეიქმნა." : "კურსის შექმნა ვერ მოხერხდა.");
    }

    private void AddLesson()
    {
        var courses = courseService.GetAllCourses();
        int courseIndex = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        if (courseIndex < 0)
        {
            return;
        }

        DayOfWeek day = ConsoleInput.ReadDay();
        TimeOnly start = ConsoleInput.ReadTime("დაწყების დრო");
        TimeOnly end = ConsoleInput.ReadTime("დასრულების დრო");

        bool success = adminService.AddLesson(courses[courseIndex].Id, day, start, end);
        Console.WriteLine(success
            ? "გაკვეთილი დაემატა განრიგში."
            : "ვერ დაემატა (ლექტორს ამ დროს სხვა გაკვეთილი აქვს).");
    }

    private void EnrollStudent()
    {
        var students = userService.GetAllStudents();
        int studentIndex = ConsoleInput.ChooseIndex("აირჩიე მოსწავლე", students, s => s.GetInfo());
        if (studentIndex < 0)
        {
            return;
        }

        var courses = courseService.GetAllCourses();
        int courseIndex = ConsoleInput.ChooseIndex("აირჩიე კურსი", courses, Display.CourseLabel);
        if (courseIndex < 0)
        {
            return;
        }

        bool success = adminService.EnrollStudent(students[studentIndex].Id, courses[courseIndex].Id);
        Console.WriteLine(success ? "მოსწავლე ჩაირიცხა." : "ვერ ჩაირიცხა (შესაძლოა უკვე ჩარიცხულია).");
    }

    private void ShowUsers()
    {
        Console.WriteLine();
        foreach (User user in adminService.GetAllUsers())
        {
            Console.WriteLine($"[{user.Role}] {user.GetInfo()}");
        }
    }

    private void ShowCourses()
    {
        if (courseService.GetAllCourses().Count == 0)
        {
            Console.WriteLine("კურსები ჯერ არ არის.");
            return;
        }

        foreach (Course course in courseService.GetAllCourses())
        {
            string teacherName = userService.GetById(course.TeacherId)?.GetInfo() ?? "?";
            Console.WriteLine($"\n{Display.CourseLabel(course)}");
            Console.WriteLine($"  ლექტორი: {teacherName}");
            foreach (LessonSlot lesson in course.Lessons)
            {
                Console.WriteLine($"  გაკვეთილი: {Display.SlotLabel(lesson)}");
            }
            Console.WriteLine($"  დავალებები: {course.Assignments.Count}, " +
                              $"მოსწავლეები: {courseService.GetStudentsInCourse(course.Id).Count()}");
        }
    }
}