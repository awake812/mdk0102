namespace LibraryDomain;

public sealed record User(int Id, string Email);
public interface IUserRepository
{
    User? FindByEmail(string email);
    void Add(User user);
}
public interface IEmailSender { void SendWelcome(string email); }

public sealed class UserService(IUserRepository users, IEmailSender email)
{
    public User Register(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || !address.Contains('@'))
            throw new ArgumentException("Invalid email", nameof(address));
        if (users.FindByEmail(address) is not null)
            throw new InvalidOperationException("User already exists");
        var user = new User(0, address);
        users.Add(user);
        email.SendWelcome(address);
        return user;
    }
}

public interface INotificationService
{
    string LastMessage { get; set; }
    void Send(string message);
}
public sealed class MessageProcessor(INotificationService notification)
{
    public void Process(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Message cannot be empty", nameof(text));
        notification.LastMessage = text;
        notification.Send(text);
    }
}



// Практическая работа №11, вариант 1.
public interface IEmailClient
{
    int EmailCount { get; set; }
    void SendEmail(string recipient, string subject, string body);
}

public sealed class EmailNotificationService(IEmailClient emailClient)
{
    public void SendWelcomeEmail(string recipient)
    {
        if (string.IsNullOrWhiteSpace(recipient) || !recipient.Contains('@'))
            throw new ArgumentException("Recipient must be a valid email address", nameof(recipient));

        emailClient.SendEmail(
            recipient,
            "Добро пожаловать",
            "Спасибо за регистрацию.");

        // Счётчик увеличивается только после успешной отправки.
        emailClient.EmailCount++;
    }
}
