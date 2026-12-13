using AdventOfCode.Solutions;
using AwesomeAssertions;

namespace AdventOfCode;

public class Day06Test
{
    [Theory]
    [InlineData(
        """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """,
        6
    )]
    public async Task Part1(string connections, int expected)
    {
        // Arrange
        var reader = new StringReader(connections);

        // Act
        var actual = await Day06.Part1(reader, TestContext.Current.CancellationToken);

        // Assert
        actual.Should().Be(expected);
    }

    [Fact]
    public async Task Part2()
    {
        // Arrange
        var reader = new StringReader(
            """
            2026-8
            6-9,8
            1-4,6
            5-2026,6,2
            9-2,4
            3-1
            8-3
            """
        );
        var coordinates1 = (11, 20);
        var coordinates2 = (10, 22);
        var coordinates3 = (12, 20);
        var expected = (12, 22);

        // Act
        var actual = await Day06.Part2(
            coordinates1,
            coordinates2,
            coordinates3,
            reader,
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected);
    }
}
