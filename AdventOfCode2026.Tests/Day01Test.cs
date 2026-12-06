using AdventOfCode.Solutions;
using AwesomeAssertions;

namespace AdventOfCode;

public class Day01Test
{
    private const string exampleInput = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public async Task Part1()
    {
        // Act
        var actual = await Day01.Part1(
            new StringReader(exampleInput),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be("186276");
    }

    [Fact]
    public async Task Part2()
    {
        // Act
        var actual = await Day01.Part2(
            new StringReader(exampleInput),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be("193050");
    }
}
