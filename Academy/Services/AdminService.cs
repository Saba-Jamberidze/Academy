using Academy.Contracts;
using Academy.Models;

namespace Academy.Services;

/// <summary>
/// Admin service: adding teachers, creating courses, building the schedule, enrolling students.
/// Created only when an admin is logged in.
/// </summary>
internal class AdminService
{
    private readonly UserService userService;
    private readonly IRepository<Teacher> teacherRepository;
    private readonly IRepository<Course> courseRepository;

    /// <summary>Creates the service for the logged-in admin.</summary>
    /// <param name="admin">The admin the service was created for.</param>
    /// <param name="userService">Shared user service.</param>
    /// <param name="teacherRepository">Repository of teachers.</param>
    /// <param name="courseRepository">Repository of courses.</param>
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

    /// <summary>The admin the service was created for.</summary>
    public Admin Admin { get; }

    /// <summary>Returns all users (for viewing).</summary>
    public IEnumerable<User> GetAllUsers() => userService.GetAllUsers();

    /// <summary>Asynchronously adds a teacher. Returns false if the username is taken or the password is too short.</summary>
    public async Task<bool> AddTeacherAsync(string name,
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

        await teacherRepository.AddAsync(new Teacher(name, lastName, birthDate, username,
                                                     UserService.Hash(password), email)
        {
            Specialization = specialization
        });
        return true;
    }

    /// <summary>
    /// Asynchronously creates a course. Returns null if the name is empty, the duration is not positive
    /// or <paramref name="teacherId"/> does not belong to a teacher.
    /// </summary>
    public async Task<Course?> CreateCourseAsync(string name,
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

        await courseRepository.AddAsync(course);
        return course;
    }

    /// <summary>
    /// Asynchronously adds a lesson to the weekly schedule of a course. Returns false if the course does not exist
    /// or the teacher already has another lesson at that time. <see cref="LessonSlot"/> throws
    /// <see cref="ArgumentException"/> if end &lt;= start.
    /// </summary>
    public async Task<bool> AddLessonAsync(Guid courseId, DayOfWeek day, TimeOnly start, TimeOnly end)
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
        await courseRepository.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Asynchronously enrolls a student in a course. Returns false if the student or course does not exist
    /// or the student is already enrolled.
    /// </summary>
    public async Task<bool> EnrollStudentAsync(Guid studentId, Guid courseId)
    {
        if (userService.GetById(studentId) is not Student student ||
            courseRepository.GetById(courseId) is null ||
            student.CourseIds.Contains(courseId))
        {
            return false;
        }

        student.CourseIds.Add(courseId);
        await userService.SaveStudentsAsync();
        return true;
    }
}
