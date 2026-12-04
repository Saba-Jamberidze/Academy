using Academy.Services;

namespace Academy.UI;

/// <summary>User data form: validates fields one by one and makes the user re-enter only the invalid field.</summary>
internal static class UserForm
{
    /// <summary>The entered data.</summary>
    public record Data(string Name, string LastName, DateOnly BirthDate,
                       string Username, string Password, string Email);

    /// <summary>Reads and validates all fields step by step.</summary>
    /// <param name="userService">Used to check whether the username is already taken.</param>
    public static Data Read(UserService userService)
    {
        var probe = userService.CreateProbe(); // temporary object used to validate with the model's rules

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
