using LibraryDomain;
using Moq;
using Xunit;

namespace LibraryTests;

[Trait("Category", "unit")]
public sealed class UnitAndMoqTests
{
    [Theory]
    [InlineData(2, true)]
    [InlineData(3, false)]
    [InlineData(0, true)]
    [InlineData(-4, true)]
    public void IsEven_ReturnsExpected(int n, bool expected) => Assert.Equal(expected, NumberUtilities.IsEven(n));

    // Практическая работа №10, вариант 1: UserService + IUserRepository + IEmailSender.
    [Fact]
    public void UserRegister_SavesAndSendsWelcome()
    {
        var repo = new Mock<IUserRepository>();
        var sender = new Mock<IEmailSender>();
        repo.Setup(x => x.FindByEmail("a@example.test")).Returns((User?)null);
        var service = new UserService(repo.Object, sender.Object);

        var user = service.Register("a@example.test");

        Assert.Equal("a@example.test", user.Email);
        repo.Verify(x => x.Add(It.Is<User>(u => u.Email == "a@example.test")), Times.Once);
        sender.Verify(x => x.SendWelcome("a@example.test"), Times.Once);
    }

    [Fact]
    public void UserRegister_DuplicateDoesNotSaveOrSendEmail()
    {
        var repo = new Mock<IUserRepository>();
        var sender = new Mock<IEmailSender>();
        repo.Setup(x => x.FindByEmail("a@example.test")).Returns(new User(1, "a@example.test"));
        var service = new UserService(repo.Object, sender.Object);

        Assert.Throws<InvalidOperationException>(() => service.Register("a@example.test"));

        repo.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
        sender.Verify(x => x.SendWelcome(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void UserRegister_InvalidEmailDoesNotCallDependencies()
    {
        var repo = new Mock<IUserRepository>();
        var sender = new Mock<IEmailSender>();
        var service = new UserService(repo.Object, sender.Object);

        Assert.Throws<ArgumentException>(() => service.Register("not-an-email"));
        repo.Verify(x => x.FindByEmail(It.IsAny<string>()), Times.Never);
        repo.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
        sender.Verify(x => x.SendWelcome(It.IsAny<string>()), Times.Never);
    }

    // Практическая работа №11, вариант 1: SendEmail() и EmailCount.
    [Fact]
    public void EmailNotification_SendsEmailAndIncrementsCounter()
    {
        var email = new Mock<IEmailClient>();
        email.SetupProperty(x => x.EmailCount, 0);
        var service = new EmailNotificationService(email.Object);

        service.SendWelcomeEmail("student@example.test");

        email.Verify(x => x.SendEmail(
            "student@example.test",
            "Добро пожаловать",
            It.Is<string>(body => body.Contains("Спасибо"))), Times.Once);
        email.VerifySet(x => x.EmailCount = 1, Times.Once);
        Assert.Equal(1, email.Object.EmailCount);
    }

    [Fact]
    public void EmailNotification_UsesExistingCounterValue()
    {
        var email = new Mock<IEmailClient>();
        email.SetupGet(x => x.EmailCount).Returns(4);
        var service = new EmailNotificationService(email.Object);

        service.SendWelcomeEmail("student@example.test");

        email.VerifyGet(x => x.EmailCount, Times.Once);
        email.VerifySet(x => x.EmailCount = 5, Times.Once);
        email.Verify(x => x.SendEmail("student@example.test", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void EmailNotification_DoesNotIncrementCounterWhenSendFails()
    {
        var email = new Mock<IEmailClient>();
        email.SetupProperty(x => x.EmailCount, 2);
        email.Setup(x => x.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .Throws(new InvalidOperationException("SMTP unavailable"));
        var service = new EmailNotificationService(email.Object);

        Assert.Throws<InvalidOperationException>(() => service.SendWelcomeEmail("student@example.test"));
        Assert.Equal(2, email.Object.EmailCount);
        email.VerifySet(x => x.EmailCount = It.IsAny<int>(), Times.Never);
    }

    [Fact]
    public void EmailNotification_RejectsInvalidRecipient()
    {
        var email = new Mock<IEmailClient>();
        var service = new EmailNotificationService(email.Object);

        Assert.Throws<ArgumentException>(() => service.SendWelcomeEmail("invalid-address"));
        email.Verify(x => x.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void MessageProcessor_SetsPropertyAndSends()
    {
        var notification = new Mock<INotificationService>();
        var processor = new MessageProcessor(notification.Object);

        processor.Process("Hello");

        notification.VerifySet(x => x.LastMessage = "Hello", Times.Once);
        notification.Verify(x => x.Send("Hello"), Times.Once);
    }

    [Fact]
    public void MessageProcessor_EmptyDoesNotSend()
    {
        var notification = new Mock<INotificationService>();
        var processor = new MessageProcessor(notification.Object);

        Assert.Throws<ArgumentException>(() => processor.Process(" "));
        notification.Verify(x => x.Send(It.IsAny<string>()), Times.Never);
    }
}
