using AdventOfCode.Solutions;

namespace AdventOfCode;

public class Day04Test
{
    [Theory]
    [InlineData("o??v???y", "5")]
    [InlineData("??bg?v??", "4")]
    [InlineData("??b?????", "1")]
    [InlineData(
        """
        o??v???y
        ??bg?v??
        ??b?????
        """,
        "10"
    )]
    public async Task Part1(string input, string expected)
    {
        // Act
        var actual = await Day04.Part1(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(
        """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """,
        "16"
    )]
    public async Task Part2(string input, string expected)
    {
        // Act
        var actual = await Day04.Part2(
            new StringReader(input),
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(expected, actual);
    }
}
