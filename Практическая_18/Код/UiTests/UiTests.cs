using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace UiTests;

public abstract class BaseTest : IDisposable
{
    protected IWebDriver Driver { get; }

    protected BaseTest(string browser = "chrome")
    {
        Driver = DriverFactory.Create(browser);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
    }

    public virtual void Dispose()
    {
        try { Driver.Quit(); }
        finally { Driver.Dispose(); }
    }
}

public abstract class BasePage(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;
    private WebDriverWait Wait => new(Driver, TimeSpan.FromSeconds(10));

    protected IWebElement WaitVisible(By locator) =>
        Wait.Until(d => d.FindElements(locator).FirstOrDefault(element => element.Displayed))!;

    public void Click(By locator) => WaitVisible(locator).Click();

    public void EnterText(By locator, string value)
    {
        var element = WaitVisible(locator);
        element.Clear();
        element.SendKeys(value);
    }

    public string GetText(By locator) => WaitVisible(locator).Text;
}

// Практическая работа №19: Page Object страницы входа.
// Практическая работа №20: LoginPage использует общие операции BasePage.
public sealed class LoginPage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By Username = By.Id("username");
    private static readonly By Password = By.Id("password");
    private static readonly By LoginButton = By.Id("loginBtn");
    private static readonly By Welcome = By.Id("welcome");
    private static readonly By LoginError = By.Id("loginError");

    public void Open() => Driver.Navigate().GoToUrl(TestPages.LoginUrl);

    public void Login(string username, string password)
    {
        EnterText(Username, username);
        EnterText(Password, password);
        Click(LoginButton);
    }

    public bool IsLoggedIn => Driver.FindElements(Welcome).Any(element => element.Displayed);
    public bool HasLoginError => Driver.FindElements(LoginError).Any(element => element.Displayed);
    public string LoginErrorText => GetText(LoginError);
}

public sealed class LoginUiTests : BaseTest
{
    // Практическая работа №12, вариант 1: все пункты навигационного меню видимы.
    [Fact]
    public void NavigationMenu_AllItemsAreVisible()
    {
        var page = new LoginPage(Driver);
        page.Open();
        var menuItems = new[] { "menuHome", "menuCatalog", "menuAbout" };

        Assert.All(menuItems, id => Assert.True(Driver.FindElement(By.Id(id)).Displayed));
    }

    [Fact]
    public void LoginControls_AreVisible()
    {
        var page = new LoginPage(Driver);
        page.Open();
        Assert.True(Driver.FindElement(By.Id("username")).Displayed);
        Assert.True(Driver.FindElement(By.Id("password")).Displayed);
        Assert.True(Driver.FindElement(By.Id("loginBtn")).Displayed);
    }

    [Fact]
    public void Username_CanBeFoundById()
    {
        var page = new LoginPage(Driver);
        page.Open();
        Assert.True(Driver.FindElement(By.Id("username")).Displayed);
    }

    [Fact]
    public void LoginFlow_SucceedsOnDemoPage()
    {
        var page = new LoginPage(Driver);
        page.Open();
        page.Login("student@example.test", "Passw0rd!");
        Assert.True(page.IsLoggedIn);
        Assert.False(page.HasLoginError);
    }

    // Практическая работа №22, вариант 1: отрицательный сценарий авторизации.
    [Fact]
    public void InvalidLogin_ShowsErrorAndDoesNotAuthenticate()
    {
        var page = new LoginPage(Driver);
        page.Open();
        page.Login("wrong@example.test", "wrong-password");

        Assert.True(page.HasLoginError);
        Assert.Equal("Неверный логин или пароль", page.LoginErrorText);
        Assert.False(page.IsLoggedIn);
    }

    // Практическая работа №15, вариант 1: явное ожидание кнопки Start, клик и ожидание Completed.
    [Fact]
    public void StartButton_ExplicitWait_ClickShowsCompleted()
    {
        Driver.Navigate().GoToUrl(TestPages.DynamicUrl);
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(8));
        var startButton = wait.Until(d => d.FindElements(By.Id("startButton")).FirstOrDefault(e => e.Displayed));
        Assert.NotNull(startButton);
        startButton!.Click();

        var completed = wait.Until(d => d.FindElements(By.Id("completedMessage")).FirstOrDefault(e => e.Displayed));
        Assert.NotNull(completed);
        Assert.Equal("Completed", completed!.Text);
    }

    [Fact]
    public void DynamicElement_IsWaitedForExplicitly()
    {
        Driver.Navigate().GoToUrl(TestPages.DynamicUrl);
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(8));
        var element = wait.Until(d =>
        {
            var found = d.FindElement(By.Id("loadedMessage"));
            return found.Displayed ? found : null;
        });
        Assert.Equal("Данные загружены", element.Text);
    }

    // Практическая работа №16, вариант 1: Implicit Wait для кнопки Start.
    [Fact]
    public void StartButton_IsFoundUsingImplicitWait()
    {
        Driver.Navigate().GoToUrl(TestPages.DynamicUrl);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        var startButton = Driver.FindElement(By.Id("startButton"));
        Assert.True(startButton.Displayed);
        Assert.Equal("Start", startButton.Text);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
    }

    // Практическая работа №17, вариант 1: принять простой JavaScript alert.
    [Fact]
    public void SimpleAlert_IsAccepted()
    {
        Driver.Navigate().GoToUrl(TestPages.AlertsUrl);
        Driver.FindElement(By.Id("alertBtn")).Click();
        var alert = Driver.SwitchTo().Alert();
        Assert.Equal("Привет!", alert.Text);
        alert.Accept();
    }

    [Fact]
    public void AlertConfirmAndPrompt_AreHandled()
    {
        Driver.Navigate().GoToUrl(TestPages.AlertsUrl);
        Driver.FindElement(By.Id("alertBtn")).Click();
        var alert = Driver.SwitchTo().Alert();
        Assert.Equal("Привет!", alert.Text);
        alert.Accept();

        Driver.FindElement(By.Id("confirmBtn")).Click();
        Driver.SwitchTo().Alert().Dismiss();
        Assert.Equal("Отменено", Driver.FindElement(By.Id("result")).Text);

        Driver.FindElement(By.Id("promptBtn")).Click();
        var prompt = Driver.SwitchTo().Alert();
        prompt.SendKeys("Тест");
        prompt.Accept();
        Assert.Equal("Тест", Driver.FindElement(By.Id("result")).Text);
    }

    // Практическая работа №18, вариант 1: найти iframe по имени и ввести текст.
    [Fact]
    public void Iframe_ByName_AcceptsTextInput()
    {
        Driver.Navigate().GoToUrl(TestPages.IframeUrl);
        var frame = Driver.FindElement(By.Name("demoFrame"));
        Driver.SwitchTo().Frame(frame);
        var input = Driver.FindElement(By.Name("message"));
        input.SendKeys("Hello iframe");
        Assert.Equal("Hello iframe", input.GetAttribute("value"));
        Driver.SwitchTo().DefaultContent();
        Assert.True(Driver.FindElement(By.Id("mainPageMarker")).Displayed);
    }
}

// Практическая работа №21, вариант 1: запуск теста в Chrome.
public sealed class ChromeSmokeTests : BaseTest
{
    [Fact]
    public void HomePage_LoadsInChrome()
    {
        Driver.Navigate().GoToUrl("https://example.com");
        Assert.Equal("Example Domain", Driver.Title);
    }
}
