using AdventOfCode.Solutions;
using AwesomeAssertions;

namespace AdventOfCode;

public class Day02Test
{
    public static TheoryData<string, string> ExampleDataPart1 =>
        [("obbvb", "16"), ("roygbv", "11"), ("vbgyor", "30"), ("vvvvvv", "35")];

    [Theory]
    [MemberData(nameof(ExampleDataPart1))]
    public async Task Part1(string input, string expected)
    {
        // Arrange
        var day02 = new Day02();

        // Act
        var actual = await day02.Part1(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected);
    }

    public static TheoryData<string, string> ExampleDataPart2 =>
        [("rybryb", "32"), ("vrvbvg", "33"), ("groovyyoyo", "55"), ("roygbvroygbvroygbv", "103")];

    [Theory]
    [MemberData(nameof(ExampleDataPart2))]
    public async Task Part2(string input, string expected)
    {
        // Arrange
        var day02 = new Day02();

        // Act
        var actual = await day02.Part2(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected);
    }
}
