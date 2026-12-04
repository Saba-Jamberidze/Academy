using Academy.Contracts;
using Academy.Models;
using Academy.Services;

namespace Academy.UI;

/// <summary>Main menu: login, student registration (with automatic login) and opening the role menu.</summary>
internal class MainMenu
{
    private static readonly string[] Options = { "შესვლა", "რეგისტრაცია (მოსწავლე)" };

    private readonly UserService userService;
    private readonly CourseService courseService;
    private readonly SessionService session;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly IRepository<Course> courseRepository;

    /// <summary>Creates the main menu with all the services it needs to open role menus.</summary>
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

    /// <summary>Main loop that runs until the user leaves the program.</summary>
    public async Task RunAsync()
    {
        while (true)
        {
            int choice = ConsoleInput.ShowMenu("Educational Academy - მთავარი მენიუ", Options, "პროგრამიდან გასვლა");
            switch (choice)
            {
                case 1: await RunSafeAsync(LoginAsync); break;
                case 2: await RunSafeAsync(RegisterAsync); break;
                case 0: return;
            }
        }
    }

    /// <summary>Runs an action; going back with Enter and invalid data are handled here.</summary>
    private static async Task RunSafeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (BackException)
        {
            // The user pressed Enter - return to the main menu.
        }
        catch (ArgumentException ex)
        {
            ConsoleStyle.Error($"არასწორი მონაცემი: {ex.Message}");
            ConsoleInput.Pause();
        }
    }

    /// <summary>Authorization.</summary>
    private async Task LoginAsync()
    {
        Console.Clear();
        string username = ConsoleInput.ReadText("მომხმარებლის სახელი");
        string password = ConsoleInput.ReadText("პაროლი");

        if (!session.Login(username, password))
        {
            ConsoleStyle.Error("სახელი ან პაროლი არასწორია.");
            ConsoleInput.Pause();
            return;
        }

        await OpenRoleMenuAsync();
    }

    /// <summary>Registers a student with step-by-step validation, then logs in automatically.</summary>
    private async Task RegisterAsync()
    {
        Console.Clear();
        UserForm.Data d = UserForm.Read(userService);

        bool success = await userService.RegisterStudentAsync(d.Name, d.LastName, d.BirthDate, d.Username, d.Password, d.Email);
        if (!success || !session.Login(d.Username, d.Password))
        {
            ConsoleStyle.Error("რეგისტრაცია ვერ მოხერხდა.");
            ConsoleInput.Pause();
            return;
        }

        await OpenRoleMenuAsync();
    }

    /// <summary>Opens the menu that matches the user's role; the user is logged out when it finishes.</summary>
    private async Task OpenRoleMenuAsync()
    {
        switch (session.CurrentUser)
        {
            case Admin admin:
                var adminService = new AdminService(admin, userService, teacherRepository, courseRepository);
                await new AdminMenu(adminService, userService, courseService).RunAsync();
                break;
            case Teacher teacher:
                await new TeacherMenu(new TeacherService(teacher, courseService, userService), userService).RunAsync();
                break;
            case Student student:
                await new StudentMenu(new StudentService(student, courseService)).RunAsync();
                break;
        }

        session.Logout();
    }
}
