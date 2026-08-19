public class SessionService
{
    public bool IsLoggedIn { get; private set; }
    public string? Username { get; private set; }
    public string? Email { get; private set; }

    private string? registeredUsername;
    private string? registeredEmail;
    private string? registeredPassword;

    public bool Register(string username, string email, string password)
    {
        if (registeredUsername is not null)
        {
            return false;
        }

        registeredUsername = username;
        registeredEmail = email;
        Email = registeredEmail;
        registeredPassword = password;
        StartSession(username);
        return true;
    }

    public bool Login(string email, string password)
    {
        if (email != registeredEmail || password != registeredPassword)
        {
            return false;
        }

        Email = registeredEmail;
        StartSession(registeredUsername!);
        return true;
    }

    public void StartSession(string username)
    {
        IsLoggedIn = true;
        Username = username;
    }

    public void EndSession()
    {
        IsLoggedIn = false;
        Username = null;
        Email = null;
    }
}
