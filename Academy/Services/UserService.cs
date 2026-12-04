using System.Security.Cryptography;
using System.Text;
using Academy.Contracts;
using Academy.Models;

namespace Academy.Services;

/// <summary>
/// Shared user service (students, teachers, admin): login, lookup and student registration.
/// Reads data from the repositories. The admin is not stored in a file; it is created in code.
/// </summary>
internal class UserService
{
    private const int MinPasswordLength = 4;

    private readonly IRepository<Student> studentRepository;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly Admin admin;

    /// <summary>Creates the service and the built-in admin account.</summary>
    /// <param name="studentRepository">Repository of students.</param>
    /// <param name="teacherRepository">Repository of teachers.</param>
    public UserService(IRepository<Student> studentRepository, IRepository<Teacher> teacherRepository)
    {
        this.studentRepository = studentRepository;
        this.teacherRepository = teacherRepository;

        // Self-registration as admin is impossible, so the system has the admin from the start.
        admin = new Admin("Admin", "Admin", new DateOnly(2000, 1, 1),
                          "admin", Hash("admin123"), "admin@academy.ge");
    }

    /// <summary>
    /// Creates a temporary student that the UI uses to validate fields one by one (with the model's own rules).
    /// The object is never stored anywhere.
    /// </summary>
    public Student CreateProbe() =>
        new Student("Probe", "Probe", new DateOnly(2000, 1, 1), "probe_user", Hash("probe"), "probe@mail.com");

    /// <summary>Returns all users (admin, students, teachers).</summary>
    public IEnumerable<User> GetAllUsers() =>
        new User[] { admin }
            .Concat(studentRepository.GetAll())
            .Concat(teacherRepository.GetAll());

    /// <summary>Returns all students.</summary>
    public IReadOnlyList<Student> GetAllStudents() => studentRepository.GetAll();

    /// <summary>Returns all teachers.</summary>
    public IReadOnlyList<Teacher> GetAllTeachers() => teacherRepository.GetAll();

    /// <summary>Finds a user of any role by Id, or returns null.</summary>
    public User? GetById(Guid id) => GetAllUsers().FirstOrDefault(u => u.Id == id);

    /// <summary>Checks the username and password. Returns the user or null.</summary>
    public User? Login(string username, string password)
    {
        string hash = Hash(password);

        return GetAllUsers().FirstOrDefault(u =>
            string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == hash);
    }

    /// <summary>
    /// Asynchronously registers a student (happens before login, so it lives here).
    /// Returns false if the username is taken or the password is too short.
    /// The model throws <see cref="ArgumentException"/> for invalid data.
    /// </summary>
    public async Task<bool> RegisterStudentAsync(string name,
                                                 string lastName,
                                                 DateOnly birthDate,
                                                 string username,
                                                 string password,
                                                 string email)
    {
        if (!IsPasswordValid(password) || IsUsernameTaken(username))
        {
            return false;
        }

        await studentRepository.AddAsync(new Student(name, lastName, birthDate, username, Hash(password), email));
        return true;
    }

    /// <summary>Asynchronously saves student changes (enrollment, scores) to the file.</summary>
    public Task SaveStudentsAsync() => studentRepository.SaveChangesAsync();

    /// <summary>Checks whether the username is taken by any role (case-insensitive).</summary>
    public bool IsUsernameTaken(string username) =>
        GetAllUsers().Any(u => string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>The password must not be empty and must have the minimum length.</summary>
    public static bool IsPasswordValid(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Length >= MinPasswordLength;

    /// <summary>SHA256 hash of the password (as a hex string).</summary>
    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
