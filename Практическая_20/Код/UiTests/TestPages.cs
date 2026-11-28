namespace UiTests;

public static class TestPages
{
    private static string Page(string file)
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "test-site", file));
        return new Uri(path).AbsoluteUri;
    }

    public static string LoginUrl => Page("login.html");
    public static string DynamicUrl => Page("dynamic.html");
    public static string AlertsUrl => Page("alerts.html");
    public static string IframeUrl => Page("iframe.html");
}
