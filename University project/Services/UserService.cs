using System.Security.Cryptography;
using System.Text;
using University_project.Contracts;
using University_project.Models;

namespace University_project.Services;

/// <summary>
/// მომხმარებლების საერთო სერვისი (მოსწავლე, ლექტორი, ადმინი): ლოგინი, ძებნა, მოსწავლის რეგისტრაცია.
/// მონაცემებს რეპოზიტორიებიდან იღებს. ადმინი ფაილში არ ინახება და კოდში იქმნება.
/// </summary>
internal class UserService
{
    private const int MinPasswordLength = 4;

    private readonly IRepository<Student> studentRepository;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly Admin admin;

    public UserService(IRepository<Student> studentRepository, IRepository<Teacher> teacherRepository)
    {
        this.studentRepository = studentRepository;
        this.teacherRepository = teacherRepository;

        // ადმინად თვითრეგისტრაცია შეუძლებელია, ამიტომ ის სისტემას თავიდანვე აქვს
        admin = new Admin("Admin", "Admin", new DateOnly(2000, 1, 1),
                          "admin", Hash("admin123"), "admin@academy.ge");
    }

    /// <summary>
    /// დროებითი მოსწავლე, რომელზეც UI ამოწმებს ველებს სათითაოდ (მოდელის წესებით).
    /// ობიექტი არსად ინახება.
    /// </summary>
    public Student CreateProbe() =>
        new Student("Probe", "Probe", new DateOnly(2000, 1, 1), "probe_user", Hash("probe"), "probe@mail.com");

    /// <summary>ყველა მომხმარებელი (ადმინი, მოსწავლეები, ლექტორები).</summary>
    public IEnumerable<User> GetAllUsers() =>
        new User[] { admin }
            .Concat(studentRepository.GetAll())
            .Concat(teacherRepository.GetAll());

    /// <summary>ყველა მოსწავლე.</summary>
    public IReadOnlyList<Student> GetAllStudents() => studentRepository.GetAll();

    /// <summary>ყველა ლექტორი.</summary>
    public IReadOnlyList<Teacher> GetAllTeachers() => teacherRepository.GetAll();

    /// <summary>პოულობს ნებისმიერი როლის მომხმარებელს Id-ით ან აბრუნებს null-ს.</summary>
    public User? GetById(Guid id) => GetAllUsers().FirstOrDefault(u => u.Id == id);

    /// <summary>ამოწმებს მომხმარებლის სახელსა და პაროლს. აბრუნებს მომხმარებელს ან null-ს.</summary>
    public User? Login(string username, string password)
    {
        string hash = Hash(password);

        return GetAllUsers().FirstOrDefault(u =>
            string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == hash);
    }

    /// <summary>
    /// არეგისტრირებს მოსწავლეს (ლოგინამდე ხდება, ამიტომ აქ არის). false, თუ მომხმარებლის სახელი
    /// დაკავებულია ან პაროლი მოკლეა. არასწორი მონაცემებისას მოდელი ArgumentException-ს აგდებს.
    /// </summary>
    public bool RegisterStudent(string name,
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

        studentRepository.Add(new Student(name, lastName, birthDate, username, Hash(password), email));
        return true;
    }

    /// <summary>ინახავს მოსწავლეების ცვლილებებს (ჩარიცხვა, ქულები) ფაილში.</summary>
    public void SaveStudents() => studentRepository.SaveChanges();

    /// <summary>მომხმარებლის სახელი დაკავებულია თუ არა (ყველა როლს შორის, რეგისტრის გარეშე).</summary>
    public bool IsUsernameTaken(string username) =>
        GetAllUsers().Any(u => string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>პაროლი ცარიელი არ უნდა იყოს და მინიმალური სიგრძე უნდა ჰქონდეს.</summary>
    public static bool IsPasswordValid(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Length >= MinPasswordLength;

    /// <summary>პაროლის SHA256 ჰეში (hex სტრიქონის სახით).</summary>
    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}