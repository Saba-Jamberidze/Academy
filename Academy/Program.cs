//https://github.com/Saba-Jamberidze/Academy-project

using Academy.Contracts;
using Academy.Models;
using Academy.Repositories;
using Academy.Services;
using Academy.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ობიექტების აწყობა: ფაილები -> რეპოზიტორიები -> სერვისები -> მენიუ
IRepository<Student> studentRepo = new Repository<Student>(new JsonFileService<Student>("students.json"));
IRepository<Teacher> teacherRepo = new Repository<Teacher>(new JsonFileService<Teacher>("teachers.json"));
IRepository<Course> courseRepo = new Repository<Course>(new JsonFileService<Course>("courses.json"));

var userService = new UserService(studentRepo, teacherRepo);
var courseService = new CourseService(courseRepo, userService);
var session = new SessionService(userService);

try
{
    new MainMenu(userService, courseService, session, teacherRepo, courseRepo).Run();
}
catch (Exception ex)
{
    Console.WriteLine($"მოულოდნელი შეცდომა: {ex.Message}");
}