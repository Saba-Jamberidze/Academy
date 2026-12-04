//https://github.com/Saba-Jamberidze/Academy

using Academy.Contracts;
using Academy.Models;
using Academy.Repositories;
using Academy.Services;
using Academy.UI;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

try
{
    // Wiring: files -> repositories -> services -> menu.
    // The three files are independent, so they are loaded concurrently as tasks.
    Task<Repository<Student>> studentRepoTask = Repository<Student>.CreateAsync(new JsonFileService<Student>("students.json"));
    Task<Repository<Teacher>> teacherRepoTask = Repository<Teacher>.CreateAsync(new JsonFileService<Teacher>("teachers.json"));
    Task<Repository<Course>> courseRepoTask = Repository<Course>.CreateAsync(new JsonFileService<Course>("courses.json"));

    await Task.WhenAll(studentRepoTask, teacherRepoTask, courseRepoTask);

    IRepository<Student> studentRepo = await studentRepoTask;
    IRepository<Teacher> teacherRepo = await teacherRepoTask;
    IRepository<Course> courseRepo = await courseRepoTask;

    var userService = new UserService(studentRepo, teacherRepo);
    var courseService = new CourseService(courseRepo, userService);
    var session = new SessionService(userService);

    await new MainMenu(userService, courseService, session, teacherRepo, courseRepo).RunAsync();
}
catch (Exception ex)
{
    ConsoleStyle.Error($"მოულოდნელი შეცდომა: {ex.Message}");
}
