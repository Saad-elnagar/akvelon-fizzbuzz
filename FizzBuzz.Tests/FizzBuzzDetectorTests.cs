using FizzBuzz;
using Xunit;

namespace FizzBuzz.Tests;

public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector = new();

    [Fact]
    public void GetOverlappings_SpecExample_ReturnsExpectedOutputAndCount()
    {
        const string input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        const string expected =
            "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        var result = _detector.GetOverlappings(input);

        Assert.Equal(expected, result.Output);
        Assert.Equal(9, result.Count);
    }

    [Fact]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(101)]
    public void GetOverlappings_LengthOutOfRange_ThrowsArgumentOutOfRangeException(int length)
    {
        string input = new string('a', length);

        Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(100)]
    public void GetOverlappings_LengthAtBoundaries_IsAccepted(int length)
    {
        string input = new string('a', length);   // a single word, nothing replaced

        var result = _detector.GetOverlappings(input);

        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverlappings_FewerThanThreeWords_ReturnsInputUnchanged()
    {
        var result = _detector.GetOverlappings("hello world");

        Assert.Equal("hello world", result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverlappings_FifteenWords_ReplacesFizzBuzzAndCountsEachOnce()
    {
        const string input = "w1 w2 w3 w4 w5 w6 w7 w8 w9 w10 w11 w12 w13 w14 w15";
        const string expected = "w1 w2 Fizz w4 Buzz Fizz w7 w8 Fizz Buzz w11 Fizz w13 w14 FizzBuzz";

        var result = _detector.GetOverlappings(input);

        Assert.Equal(expected, result.Output);
        Assert.Equal(7, result.Count);   // 3, 5, 6, 9, 10, 12, 15
    }

    [Fact]
    public void GetOverlappings_SymbolOnlyTokens_AreSkippedAndNotCountedAsWords()
    {
        var result = _detector.GetOverlappings("a - b - c");

        Assert.Equal("a - b - Fizz", result.Output);
        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_PunctuationAroundReplacedWord_IsPreserved()
    {
        var result = _detector.GetOverlappings("one two three, four");

        Assert.Equal("one two Fizz, four", result.Output);
        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_WhitespaceIsPreservedExactly()
    {
        var result = _detector.GetOverlappings("a  b\tc\nd e");

        Assert.Equal("a  b\tFizz\nd Buzz", result.Output);
        Assert.Equal(2, result.Count);
    }
}
