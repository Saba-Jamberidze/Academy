using Academy.Contracts;
using Academy.Models;

namespace Academy.Services;

/// <summary>Shared course service: finding courses, students of a course, building the weekly schedule.</summary>
internal class CourseService
{
    private readonly IRepository<Course> courseRepository;
    private readonly UserService userService;

    /// <summary>Creates the service.</summary>
    /// <param name="courseRepository">Repository of courses.</param>
    /// <param name="userService">Shared user service (used to find students).</param>
    public CourseService(IRepository<Course> courseRepository, UserService userService)
    {
        this.courseRepository = courseRepository;
        this.userService = userService;
    }

    /// <summary>Returns all courses.</summary>
    public IReadOnlyList<Course> GetAllCourses() => courseRepository.GetAll();

    /// <summary>Returns a course by Id, or null.</summary>
    public Course? GetById(Guid id) => courseRepository.GetById(id);

    /// <summary>Returns all courses of a teacher.</summary>
    public IEnumerable<Course> GetCoursesForTeacher(Guid teacherId) =>
        courseRepository.GetAll().Where(c => c.TeacherId == teacherId);

    /// <summary>Returns all courses of a student (by the course Ids the student is enrolled in).</summary>
    public IEnumerable<Course> GetCoursesForStudent(Student student) =>
        courseRepository.GetAll().Where(c => student.CourseIds.Contains(c.Id));

    /// <summary>Returns the students enrolled in a course.</summary>
    public IEnumerable<Student> GetStudentsInCourse(Guid courseId) =>
        userService.GetAllStudents().Where(s => s.CourseIds.Contains(courseId));

    /// <summary>
    /// Builds a weekly schedule: lessons of the given courses (active courses only),
    /// ordered by weekday (starting from Monday) and then by time.
    /// </summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> BuildSchedule(IEnumerable<Course> courses) =>
        courses.Where(c => c.IsActive)
               .SelectMany(c => c.Lessons.Select(l => (Course: c, Slot: l)))
               .OrderBy(x => DayOrder(x.Slot.Day))
               .ThenBy(x => x.Slot.Start);

    /// <summary>Asynchronously saves course changes (lessons, assignments, submissions) to the file.</summary>
    public Task SaveChangesAsync() => courseRepository.SaveChangesAsync();

    /// <summary>The week starts on Monday (Sunday is 0 in <see cref="DayOfWeek"/>, so it moves to the end).</summary>
    private static int DayOrder(DayOfWeek day) => ((int)day + 6) % 7;
}
