using University_project.Contracts;
using University_project.Models;

namespace University_project.Services;

/// <summary>
/// ადმინის სერვისი: ლექტორის დამატება, კურსის შექმნა, განრიგის შედგენა, მოსწავლის ჩარიცხვა.
/// იქმნება მხოლოდ მაშინ, როცა სისტემაში ადმინია შესული.
/// </summary>
internal class AdminService
{
    private readonly UserService userService;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly IRepository<Course> courseRepository;

    public AdminService(Admin admin,
                        UserService userService,
                        IRepository<Teacher> teacherRepository,
                        IRepository<Course> courseRepository)
    {
        Admin = admin;
        this.userService = userService;
        this.teacherRepository = teacherRepository;
        this.courseRepository = courseRepository;
    }

    /// <summary>ადმინი, რომლისთვისაც სერვისი შეიქმნა.</summary>
    public Admin Admin { get; }

    /// <summary>ყველა მომხმარებელი (ნახვისთვის).</summary>
    public IEnumerable<User> GetAllUsers() => userService.GetAllUsers();

    /// <summary>ამატებს ლექტორს. false, თუ მომხმარებლის სახელი დაკავებულია ან პაროლი მოკლეა.</summary>
    public bool AddTeacher(string name,
                           string lastName,
                           DateOnly birthDate,
                           string username,
                           string password,
                           string email,
                           string specialization)
    {
        if (!UserService.IsPasswordValid(password) || userService.IsUsernameTaken(username))
        {
            return false;
        }

        teacherRepository.Add(new Teacher(name, lastName, birthDate, username,
                                          UserService.Hash(password), email)
        {
            Specialization = specialization
        });
        return true;
    }

    /// <summary>
    /// ქმნის კურსს. აბრუნებს null-ს, თუ სახელი ცარიელია, ხანგრძლივობა 0-ზე ნაკლებია
    /// ან teacherId არ ეკუთვნის ლექტორს.
    /// </summary>
    public Course? CreateCourse(string name,
                                string description,
                                int durationMonths,
                                DateOnly startDate,
                                Guid teacherId)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            durationMonths <= 0 ||
            userService.GetById(teacherId) is not Teacher)
        {
            return null;
        }

        var course = new Course
        {
            Name = name.Trim(),
            Description = description,
            DurationMonths = durationMonths,
            StartDate = startDate,
            TeacherId = teacherId
        };

        courseRepository.Add(course);
        return course;
    }

    /// <summary>
    /// ამატებს გაკვეთილს კურსის კვირეულ განრიგში. false, თუ კურსი არ არსებობს ან ლექტორს
    /// ამავე დროს სხვა გაკვეთილი აქვს. თუ end <= start, LessonSlot ArgumentException-ს აგდებს.
    /// </summary>
    public bool AddLesson(Guid courseId, DayOfWeek day, TimeOnly start, TimeOnly end)
    {
        Course? course = courseRepository.GetById(courseId);
        if (course is null)
        {
            return false;
        }

        var slot = new LessonSlot(day, start, end);

        bool teacherBusy = courseRepository.GetAll()
            .Where(c => c.TeacherId == course.TeacherId)
            .SelectMany(c => c.Lessons)
            .Any(l => l.Day == day && start < l.End && end > l.Start);

        if (teacherBusy)
        {
            return false;
        }

        course.Lessons.Add(slot);
        courseRepository.SaveChanges();
        return true;
    }

    /// <summary>ჩარიცხავს მოსწავლეს კურსზე. false, თუ მოსწავლე/კურსი არ არსებობს ან უკვე ჩარიცხულია.</summary>
    public bool EnrollStudent(Guid studentId, Guid courseId)
    {
        if (userService.GetById(studentId) is not Student student ||
            courseRepository.GetById(courseId) is null ||
            student.CourseIds.Contains(courseId))
        {
            return false;
        }

        student.CourseIds.Add(courseId);
        userService.SaveStudents();
        return true;
    }
}