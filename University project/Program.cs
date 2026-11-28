using University_project.Contracts;
using University_project.Models;
using University_project.Repositories;
using University_project.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

IRepository<Student> students = new Repository<Student>(new JsonFileService<Student>("students.json"));
Console.WriteLine($"მოსწავლეები ფაილში: {students.GetAll().Count}");

var ana = new Student("Ana", "Beridze", new DateOnly(2005, 3, 14), "ana", "hash", "ana@mail.com");
Guid courseId = Guid.NewGuid();
ana.CourseIds.Add(courseId);
ana.Scores.Add(new ScoreEntry(courseId, ScoreType.Lesson, "გაკვეთილი 1", 10));
ana.Scores.Add(new ScoreEntry(courseId, ScoreType.Assignment, "დავალება 1", 12));
students.Add(ana);

Console.WriteLine($"ჯამური შეფასება: {ana.GetFinalLetter(courseId)}");   // A  ((10 + 12*2) / 3 = 11.33 -> 11)