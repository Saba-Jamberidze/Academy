using University_project.Contracts;
using University_project.Models;

namespace University_project.Services;

/// <summary>კურსების საერთო სერვისი: კურსების ძებნა, მოსწავლეები კურსზე, კვირეული განრიგის აგება.</summary>
internal class CourseService
{
    private readonly IRepository<Course> courseRepository;
    private readonly UserService userService;

    public CourseService(IRepository<Course> courseRepository, UserService userService)
    {
        this.courseRepository = courseRepository;
        this.userService = userService;
    }

    /// <summary>ყველა კურსი.</summary>
    public IReadOnlyList<Course> GetAllCourses() => courseRepository.GetAll();

    /// <summary>კურსი Id-ით ან null.</summary>
    public Course? GetById(Guid id) => courseRepository.GetById(id);

    /// <summary>ლექტორის ყველა კურსი.</summary>
    public IEnumerable<Course> GetCoursesForTeacher(Guid teacherId) =>
        courseRepository.GetAll().Where(c => c.TeacherId == teacherId);

    /// <summary>მოსწავლის ყველა კურსი (იმ Id-ების მიხედვით, რომლებზეც ჩარიცხულია).</summary>
    public IEnumerable<Course> GetCoursesForStudent(Student student) =>
        courseRepository.GetAll().Where(c => student.CourseIds.Contains(c.Id));

    /// <summary>კურსზე ჩარიცხული მოსწავლეები.</summary>
    public IEnumerable<Student> GetStudentsInCourse(Guid courseId) =>
        userService.GetAllStudents().Where(s => s.CourseIds.Contains(courseId));

    /// <summary>
    /// აგებს კვირეულ განრიგს: მითითებული კურსებიდან მხოლოდ აქტიური კურსების გაკვეთილებს,
    /// დალაგებულს კვირის დღისა (ორშაბათიდან) და დროის მიხედვით.
    /// </summary>
    public IEnumerable<(Course Course, LessonSlot Slot)> BuildSchedule(IEnumerable<Course> courses) =>
        courses.Where(c => c.IsActive)
               .SelectMany(c => c.Lessons.Select(l => (Course: c, Slot: l)))
               .OrderBy(x => DayOrder(x.Slot.Day))
               .ThenBy(x => x.Slot.Start);

    /// <summary>ინახავს კურსების ცვლილებებს (გაკვეთილები, დავალებები, პასუხები) ფაილში.</summary>
    public void SaveChanges() => courseRepository.SaveChanges();

    /// <summary>კვირა ორშაბათიდან იწყება (DayOfWeek-ში კვირა = 0, ამიტომ გადაინაცვლებს ბოლოში).</summary>
    private static int DayOrder(DayOfWeek day) => ((int)day + 6) % 7;
}