using University_project.Contracts;
using University_project.Models;
using University_project.Services;

namespace University_project.UI;

/// <summary>მთავარი მენიუ: შესვლა, მოსწავლის რეგისტრაცია (ავტომატური შესვლით) და როლის მენიუს გახსნა.</summary>
internal class MainMenu
{
    private static readonly string[] Options = { "შესვლა", "რეგისტრაცია (მოსწავლე)" };

    private readonly UserService userService;
    private readonly CourseService courseService;
    private readonly SessionService session;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly IRepository<Course> courseRepository;

    public MainMenu(UserService userService,
                    CourseService courseService,
                    SessionService session,
                    IRepository<Teacher> teacherRepository,
                    IRepository<Course> courseRepository)
    {
        this.userService = userService;
        this.courseService = courseService;
        this.session = session;
        this.teacherRepository = teacherRepository;
        this.courseRepository = courseRepository;
    }

    /// <summary>მთავარი ციკლი, სანამ მომხმარებელი პროგრამიდან არ გავა.</summary>
    public void Run()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("Educational Academy - მთავარი მენიუ", Options, "პროგრამიდან გასვლა");
            switch (choice)
            {
                case 1: RunSafe(Login); break;
                case 2: RunSafe(Register); break;
                case 0: return;
            }
        }
    }

    /// <summary>ასრულებს მოქმედებას; Enter-ით უკან დაბრუნება და არასწორი მონაცემები დამუშავებულია.</summary>
    private static void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (BackException)
        {
            // მომხმარებელმა Enter დააჭირა - ვბრუნდებით მთავარ მენიუში
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"არასწორი მონაცემი: {ex.Message}");
            ConsoleInput.Pause();
        }
    }

    /// <summary>ავტორიზაცია.</summary>
    private void Login()
    {
        Console.Clear();
        string username = ConsoleInput.ReadText("მომხმარებლის სახელი");
        string password = ConsoleInput.ReadText("პაროლი");

        if (!session.Login(username, password))
        {
            Console.WriteLine("სახელი ან პაროლი არასწორია.");
            ConsoleInput.Pause();
            return;
        }

        OpenRoleMenu();
    }

    /// <summary>მოსწავლის რეგისტრაცია ნაბიჯ-ნაბიჯ ვალიდაციით და მერე ავტომატური შესვლა.</summary>
    private void Register()
    {
        Console.Clear();
        UserForm.Data d = UserForm.Read(userService);

        bool success = userService.RegisterStudent(d.Name, d.LastName, d.BirthDate, d.Username, d.Password, d.Email);
        if (!success || !session.Login(d.Username, d.Password))
        {
            Console.WriteLine("რეგისტრაცია ვერ მოხერხდა.");
            ConsoleInput.Pause();
            return;
        }

        OpenRoleMenu();
    }

    /// <summary>როლის მიხედვით შესაბამისი მენიუს გახსნა; დასრულებისას მომხმარებელი გამოდის სისტემიდან.</summary>
    private void OpenRoleMenu()
    {
        switch (session.CurrentUser)
        {
            case Admin admin:
                var adminService = new AdminService(admin, userService, teacherRepository, courseRepository);
                new AdminMenu(adminService, userService, courseService).Run();
                break;
            case Teacher teacher:
                new TeacherMenu(new TeacherService(teacher, courseService, userService), userService).Run();
                break;
            case Student student:
                new StudentMenu(new StudentService(student, courseService)).Run();
                break;
        }

        session.Logout();
    }
}