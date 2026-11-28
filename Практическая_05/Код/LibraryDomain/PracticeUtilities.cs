namespace LibraryDomain;

public static class NumberUtilities
{
    public static bool IsEven(int number) => number % 2 == 0;
}

public static class StringValidator
{
    public static bool IsPalindrome(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var value = new string(text.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
        return value == new string(value.Reverse().ToArray());
    }

    public static string ReverseString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new string(input.Reverse().ToArray());
    }

    public static int CountWords(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return System.Text.RegularExpressions.Regex.Matches(text.Trim(), @"\S+").Count;
    }
}

public static class StringUtilities
{
    public static bool IsPalindrome(string text) => StringValidator.IsPalindrome(text);
    public static string ReverseString(string input) => StringValidator.ReverseString(input);
    public static int CountVowels(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Count(c => "aeiouAEIOU".Contains(c));
    }
}

public static class Calculator
{
    public static decimal Divide(decimal a, decimal b) =>
        b == 0 ? throw new DivideByZeroException("Division by zero") : a / b;

    public static double SquareRoot(double number) =>
        number < 0 ? throw new ArgumentOutOfRangeException(nameof(number)) : Math.Sqrt(number);

    public static int Factorial(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        checked
        {
            var result = 1;
            for (var i = 2; i <= n; i++) result *= i;
            return result;
        }
    }
}
