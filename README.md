# Academy

A console application for managing an educational academy, written in C# (.NET 10).
It supports three roles - **admin**, **teacher** and **student** - and stores all data in JSON files.

## Features

### Admin
- Add teachers
- Create courses (name, description, duration, start date, teacher)
- Add lessons to a course's weekly schedule (a teacher cannot have two overlapping lessons)
- Enroll students in courses
- View all users and all courses

### Teacher
- View own courses, weekly schedule and the students of a course
- Write a lesson score for a student
- Give assignments with a due date
- Grade submitted answers and leave a comment

### Student
- Self-registration (automatic login afterwards)
- View own courses, weekly schedule and scores
- Final grade per course (weighted average: assignment = 2, lesson = 1)
- View assignments with filters (graded, ungraded, overdue, still open) and submit answers

Grades use a letter scale from `F` (0) to `A+` (12).

## Asynchronous programming

All file work is asynchronous and based on `Task`:

- `JsonFileService<T>` reads and writes with `StreamReader` / `StreamWriter` and `await`.
  A `SemaphoreSlim` allows only one operation per file at a time (`await` is not allowed inside `lock`).
- `Repository<T>` is created with `CreateAsync`, because a constructor cannot be awaited.
- At startup the three data files are loaded concurrently with `Task.WhenAll`.
- Grading a submission saves the students file and the courses file concurrently.
- Every method that writes to a file returns a `Task` and ends with `Async` (e.g. `RegisterStudentAsync`, `GradeSubmissionAsync`).

## Project structure

```
Academy/
  Contracts/      IEntity, IRepository<T>, IFileService<T>
  Models/         User, Student, Teacher, Admin, Course, LessonSlot,
                  Assignment, Submission, ScoreEntry, GradeScale
  Repositories/   Repository<T> (in-memory list + async file saving)
  Services/       JsonFileService<T>, UserService, SessionService, CourseService,
                  AdminService, TeacherService, StudentService
  UI/             MainMenu, AdminMenu, TeacherMenu, StudentMenu, UserForm,
                  ConsoleInput, ConsoleStyle, Display
  Data/           students.json, teachers.json, courses.json
  Program.cs      Wiring: files -> repositories -> services -> menu
```

Layers depend on abstractions (`IRepository<T>`, `IFileService<T>`), so file storage can be replaced without touching the services.

## Console styling

`ConsoleStyle` provides colored output without external packages:
centered headers, separator lines, and green / red / yellow messages for success, errors and information.

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Saba-Jamberidze/Academy.git
cd Academy
dotnet run --project Academy
```

Or open `Academy.slnx` in Visual Studio and press F5.

Data is stored in the project's `Data` folder (it is created automatically if it is missing).

### Default admin account

| Username | Password   |
|----------|------------|
| `admin`  | `admin123` |

The admin is created in code and is not stored in a file. Teachers are added by the admin; students register themselves.

## Notes

- Passwords are stored as SHA256 hashes.
- Pressing **Enter** on an empty input goes back everywhere.
- The user interface text is in Georgian; code comments are in English.
