using University_project.Services;

namespace University_project.UI;

/// <summary>მომხმარებლის მონაცემების ფორმა: ველებს სათითაოდ ამოწმებს და არასწორზე მხოლოდ ამ ველს ასწორებინებს.</summary>
internal static class UserForm
{
    /// <summary>შეყვანილი მონაცემები.</summary>
    public record Data(string Name, string LastName, DateOnly BirthDate,
                       string Username, string Password, string Email);

    /// <summary>კითხულობს და ამოწმებს ყველა ველს ნაბიჯ-ნაბიჯ.</summary>
    public static Data Read(UserService userService)
    {
        var probe = userService.CreateProbe(); // დროებითი ობიექტი მოდელის წესებით შესამოწმებლად

        string name = ConsoleInput.ReadValid(() => ConsoleInput.ReadText("სახელი"), v => probe.Name = v);
        string lastName = ConsoleInput.ReadValid(() => ConsoleInput.ReadText("გვარი"), v => probe.LastName = v);
        DateOnly birthDate = ConsoleInput.ReadValid(() => ConsoleInput.ReadDate("დაბადების თარიღი"), v => probe.BirthDate = v);

        string username = ConsoleInput.ReadValid(() => ConsoleInput.ReadText("მომხმარებლის სახელი (თვითონ აირჩიე)"), v =>
        {
            probe.Username = v;
            if (userService.IsUsernameTaken(v))
            {
                throw new ArgumentException("ეს მომხმარებლის სახელი დაკავებულია.");
            }
        });

        string password = ConsoleInput.ReadValid(() => ConsoleInput.ReadText("პაროლი (მინიმუმ 4 სიმბოლო)"), v =>
        {
            if (!UserService.IsPasswordValid(v))
            {
                throw new ArgumentException("პაროლი მინიმუმ 4 სიმბოლო უნდა იყოს.");
            }
        });

        string email = ConsoleInput.ReadValid(() => ConsoleInput.ReadText("ელფოსტა"), v => probe.Email = v);

        return new Data(name, lastName, birthDate, username, password, email);
    }
}