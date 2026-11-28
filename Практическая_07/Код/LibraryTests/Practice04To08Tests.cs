using LibraryDomain;
using Xunit;

namespace LibraryTests;

[Trait("Category", "unit")]
public sealed class Practice04To08Tests
{
    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    [InlineData(0, true)]
    [InlineData(-2, true)]
    [InlineData(-3, false)]
    public void IsEven_Works(int n, bool expected) =>
        Assert.Equal(expected, NumberUtilities.IsEven(n));

    [Fact]
    public void StringValidator_HandlesVariantOneMethods()
    {
        Assert.True(StringValidator.IsPalindrome("level"));
        Assert.True(StringValidator.IsPalindrome("A man, a plan, a canal: Panama"));
        Assert.False(StringValidator.IsPalindrome("library"));
        Assert.Equal("cba", StringValidator.ReverseString("abc"));
        Assert.Equal("", StringValidator.ReverseString(""));
        Assert.Equal(3, StringValidator.CountWords("one two three"));
        Assert.Equal(0, StringValidator.CountWords("   \t\n"));
    }

    [Theory]
    [InlineData("level", true)]
    [InlineData("world", false)]
    [InlineData("", true)]
    [InlineData("No lemon, no melon", true)]
    public void StringUtilities_PalindromeData(string value, bool expected) =>
        Assert.Equal(expected, StringUtilities.IsPalindrome(value));

    [Theory]
    [InlineData("hello", 2)]
    [InlineData("AEIOU", 5)]
    [InlineData("xyz", 0)]
    [InlineData("Automation 2026", 6)]
    public void StringUtilities_CountVowels_ReturnsExpectedCount(string value, int expected) =>
        Assert.Equal(expected, StringUtilities.CountVowels(value));

    [Fact]
    public void Calculator_ThrowsExpectedExceptions()
    {
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Calculator.SquareRoot(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Calculator.Factorial(-1));
        Assert.Throws<OverflowException>(() => Calculator.Factorial(13));
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(-9, 3, -3)]
    [InlineData(0, 4, 0)]
    public void Calculator_Divide_ReturnsExpectedValue(decimal a, decimal b, decimal expected) =>
        Assert.Equal(expected, Calculator.Divide(a, b));

    [Theory]
    [InlineData(0d, 0d)]
    [InlineData(4d, 2d)]
    [InlineData(9d, 3d)]
    [InlineData(2.25d, 1.5d)]
    public void Calculator_SquareRoot_ReturnsExpectedValue(double value, double expected) =>
        Assert.Equal(expected, Calculator.SquareRoot(value), precision: 10);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    public void Calculator_Factorial_ReturnsExpectedValue(int n, int expected) =>
        Assert.Equal(expected, Calculator.Factorial(n));


}


// Практическая работа №8, вариант 1: категории и приоритеты вынесены на сами тесты.
public sealed class Practice08OrderManagementTests
{
    [Fact]
    [Trait("Category", "unit")]
    [Trait("Priority", "medium")]
    public void OrderManagement_RejectsNonPositiveTotal()
    {
        var manager = new OrderManagement();
        Assert.Throws<ArgumentOutOfRangeException>(() => manager.Create(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => manager.Create(-1m));
    }

    [Fact]
    [Trait("Category", "smoke")]
    [Trait("Priority", "critical")]
    public void OrderManagement_CreatesOrder()
    {
        var manager = new OrderManagement();
        var order = manager.Create(100m);
        Assert.Equal("Created", order.Status);
        Assert.Equal(100m, order.Total);
        Assert.True(order.Id > 0);
    }

    [Fact]
    [Trait("Category", "integration")]
    [Trait("Priority", "high")]
    public void OrderManagement_CreateUpdateCancelWorkflow_Completes()
    {
        var manager = new OrderManagement();
        var order = manager.Create(100m);
        var updated = manager.Update(order.Id, 125m);
        manager.Cancel(order.Id);

        Assert.Equal(125m, updated.Total);
        Assert.Equal("Cancelled", manager.GetStatus(order.Id));
    }

    [Fact]
    [Trait("Category", "regression")]
    [Trait("Priority", "medium")]
    public void OrderManagement_RejectsInvalidTransitions()
    {
        var manager = new OrderManagement();
        Assert.Throws<ArgumentOutOfRangeException>(() => manager.Create(0m));
        var order = manager.Create(100m);
        manager.Cancel(order.Id);
        Assert.Throws<InvalidOperationException>(() => manager.Update(order.Id, 150m));
        Assert.Throws<InvalidOperationException>(() => manager.Cancel(order.Id));
        Assert.Throws<KeyNotFoundException>(() => manager.Update(999, 10m));
    }
}

// Практическая работа №5, вариант 1: используем разные группы Assert.
[Trait("Category", "unit")]
public sealed class Practice05AssertTests
{
    [Fact]
    public void StringValidator_UsesDifferentAssertMethods()
    {
        var reversed = StringValidator.ReverseString("abc");
        var words = StringValidator.CountWords("one two");
        var emptyWords = StringValidator.CountWords("   ");
        string? missing = null;
        object actual = reversed;

        Assert.Equal("cba", reversed);                         // Equal
        Assert.NotEqual("abc", reversed);                     // NotEqual
        Assert.True(StringValidator.IsPalindrome("level"));   // True
        Assert.False(StringValidator.IsPalindrome("hello")); // False
        Assert.Null(missing);                                   // Null
        Assert.NotNull(reversed);                                // NotNull
        Assert.Contains('c', reversed);                         // Contains
        Assert.DoesNotContain('z', reversed);                   // DoesNotContain
        Assert.Equal(2, words);
        Assert.Equal(0, emptyWords);
        Assert.IsType<string>(actual);                          // IsType
        Assert.IsAssignableFrom<IEnumerable<char>>(actual);    // IsAssignableFrom
        Assert.Throws<ArgumentNullException>(() => StringValidator.ReverseString(null!));
    }
}

// Практическая работа №6, вариант 1: InlineData, MemberData и ClassData.
[Trait("Category", "unit")]
public sealed class Practice06ParameterizedTests
{
    public static IEnumerable<object[]> PalindromeCases => new[]
    {
        new object[] { "level", true },
        new object[] { "world", false },
        new object[] { "", true },
        new object[] { "No lemon, no melon", true }
    };

    [Theory]
    [InlineData("abc", "cba")]
    [InlineData("", "")]
    [InlineData("A man", "nam A")]
    public void ReverseString_InlineData_ReturnsExpected(string input, string expected) =>
        Assert.Equal(expected, StringUtilities.ReverseString(input));

    [Theory]
    [MemberData(nameof(PalindromeCases))]
    public void IsPalindrome_MemberData_ReturnsExpected(string input, bool expected) =>
        Assert.Equal(expected, StringUtilities.IsPalindrome(input));

    [Theory]
    [ClassData(typeof(VowelCountCases))]
    public void CountVowels_ClassData_ReturnsExpected(string input, int expected) =>
        Assert.Equal(expected, StringUtilities.CountVowels(input));
}

public sealed class VowelCountCases : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { "hello", 2 };
        yield return new object[] { "AEIOU", 5 };
        yield return new object[] { "rhythm", 0 };
        yield return new object[] { "Automation 2026", 6 };
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
