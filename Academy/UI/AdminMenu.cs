using Academy.Models;
using Academy.Services;

namespace Academy.UI;

/// <summary>Admin menu: teachers, courses, schedule, enrollment, viewing users.</summary>
internal class AdminMenu
{
    /// <summary>Main menu options.</summary>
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

    /// <summary>Creates the admin menu.</summary>
    /// <param name="adminService">The service of the logged-in admin.</param>
    /// <param name="userService">Shared user service.</param>
    /// <param name="courseService">Shared course service.</param>
    public AdminMenu(AdminService adminService, UserService userService, CourseService courseService)
    {
        this.adminService = adminService;
        this.userService = userService;
        this.courseService = courseService;
    }

    /// <summary>Menu loop that runs until the admin leaves.</summary>
    public async Task RunAsync()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("ადმინის მენიუ", Options);
            switch (choice)
            {
                case 1: await ConsoleInput.ExecuteAsync(AddTeacherAsync); break;
                case 2: await ConsoleInput.ExecuteAsync(CreateCourseAsync); break;
                case 3: await ConsoleInput.ExecuteAsync(AddLessonAsync); break;
                case 4: await ConsoleInput.ExecuteAsync(EnrollStudentAsync); break;
                case 5: ConsoleInput.Execute(ShowUsers); break;
                case 6: ConsoleInput.Execute(ShowCourses); break;
                case 0: return;
            }
        }
    }

    /// <summary>Reads the data and asynchronously adds a new teacher.</summary>
    private async Task AddTeacherAsync()
    {
        UserForm.Data d = UserForm.Read(userService);
        string specialization = ConsoleInput.ReadText("სპეციალიზაცია");

        bool success = await adminService.AddTeacherAsync(d.Name, d.LastName, d.BirthDate, d.Username, d.Password, d.Email, specialization);
        Console.WriteLine(success ? "ლექტორი დაემატა." : "ლექტორის დამატება ვერ მოხერხდა.");
    }

    /// <summary>Reads the data and asynchronously creates a new course for a chosen teacher.</summary>
    private async Task CreateCourseAsync()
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

        Course? course = await adminService.CreateCourseAsync(name, description, months, startDate, teachers[teacherIndex].Id);
        Console.WriteLine(course is not null ? "კურსი შეიქმნა." : "კურსის შექმნა ვერ მოხერხდა.");
    }

    /// <summary>Reads the data and asynchronously adds a lesson to a course's weekly schedule.</summary>
    private async Task AddLessonAsync()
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

        bool success = await adminService.AddLessonAsync(courses[courseIndex].Id, day, start, end);
        Console.WriteLine(success
            ? "გაკვეთილი დაემატა განრიგში."
            : "ვერ დაემატა (ლექტორს ამ დროს სხვა გაკვეთილი აქვს).");
    }

    /// <summary>Asynchronously enrolls a chosen student in a chosen course.</summary>
    private async Task EnrollStudentAsync()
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

        bool success = await adminService.EnrollStudentAsync(students[studentIndex].Id, courses[courseIndex].Id);
        Console.WriteLine(success ? "მოსწავლე ჩაირიცხა." : "ვერ ჩაირიცხა (შესაძლოა უკვე ჩარიცხულია).");
    }

    /// <summary>Shows all users with their roles.</summary>
    private void ShowUsers()
    {
        Console.WriteLine();
        foreach (User user in adminService.GetAllUsers())
        {
            Console.WriteLine($"[{user.Role}] {user.GetInfo()}");
        }
    }

    /// <summary>Shows all courses with teacher, lessons, assignments and student count.</summary>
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