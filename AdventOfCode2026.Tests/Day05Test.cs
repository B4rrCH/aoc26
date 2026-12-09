using AdventOfCode.Solutions;
using AwesomeAssertions;

namespace AdventOfCode;

public class Day05Test
{
    [Theory]
    [InlineData("[9]", 9 + 99 + 999)]
    [InlineData("[*9]", 0)]
    [InlineData("[1] [*9]", 1 + 11 + 1 * 9 + 111 + 11 * 9 + 9 * 9 + 91)]
    [InlineData("[9] [*9]", 9 + 99 + 999 + 9 * 9 + 9 * 9 * 9 + 99 * 9 + (10 * 9 * 9 + 9))]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    [InlineData("[1] [oct]", 1 + 11 + 111 + 13)]
    [InlineData(
        "[1] [2]",
        1 + 2 + 11 + 12 + 21 + 22 + 111 + 112 + 121 + 122 + 211 + 212 + 221 + 222
    )]
    [InlineData("[0->9]", 9)]
    public async Task Part1(string input, int expected)
    {
        // Act
        var actual = await Day05.Part1(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData("[9]", 9 + 99 + 999 + 9999)]
    [InlineData(
        "[1] [2]",
        1
            + 2
            + 11
            + 12
            + 21
            + 22
            + 111
            + 112
            + 121
            + 122
            + 211
            + 212
            + 221
            + 222
            + 1111
            + 1112
            + 1121
            + 1122
            + 1211
            + 1212
            + 1221
            + 1222
            + 2111
            + 2112
            + 2121
            + 2122
            + 2211
            + 2212
            + 2221
            + 2222
    )]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public async Task Part2(string input, int expected)
    {
        // Act
        var actual = await Day05.Part2(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected);
    }
}
