using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace UiTests;

public static class DriverFactory
{
    public static IWebDriver Create(string browser = "chrome")
    {
        var headless = string.Equals(
            Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);

        return browser.ToLowerInvariant() switch
        {
            "chrome" => CreateChrome(headless),
            "firefox" => CreateFirefox(headless),
            _ => throw new ArgumentException($"Unsupported browser: {browser}", nameof(browser))
        };
    }

    private static IWebDriver CreateChrome(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArguments(
                "--headless=new",
                "--no-sandbox",
                "--disable-dev-shm-usage",
                "--window-size=1920,1080");
        }
        return new ChromeDriver(options);
    }

    private static IWebDriver CreateFirefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless) options.AddArgument("-headless");
        return new FirefoxDriver(options);
    }
}
