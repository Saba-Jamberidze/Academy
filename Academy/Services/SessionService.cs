using Academy.Models;

namespace Academy.Services;

/// <summary>Current session: tracks who is currently logged in.</summary>
internal class SessionService
{
    private readonly UserService userService;

    /// <summary>Takes the shared <see cref="UserService"/> so that user data lives in one place.</summary>
    /// <param name="userService">The shared user service.</param>
    public SessionService(UserService userService)
    {
        this.userService = userService;
    }

    /// <summary>The logged-in user (null if nobody is logged in).</summary>
    public User? CurrentUser { get; private set; }

    /// <summary>True if any user is logged in.</summary>
    public bool IsLoggedIn => CurrentUser is not null;

    /// <summary>True if the logged-in user is an admin.</summary>
    public bool IsAdmin => CurrentUser is Admin;

    /// <summary>True if the logged-in user is a teacher.</summary>
    public bool IsTeacher => CurrentUser is Teacher;

    /// <summary>True if the logged-in user is a student.</summary>
    public bool IsStudent => CurrentUser is Student;

    /// <summary>Logs in. Returns false if someone is already logged in or the username/password is wrong.</summary>
    public bool Login(string? username, string? password)
    {
        if (CurrentUser is not null)
        {
            return false;
        }

        CurrentUser = userService.Login(username ?? string.Empty, password ?? string.Empty);
        return CurrentUser is not null;
    }

    /// <summary>Logs out. Returns false if nobody was logged in.</summary>
    public bool Logout()
    {
        if (CurrentUser is null)
        {
            return false;
        }

        CurrentUser = null;
        return true;
    }
}
