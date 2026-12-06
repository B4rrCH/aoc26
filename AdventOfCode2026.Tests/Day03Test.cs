using AdventOfCode.Solutions;
using AwesomeAssertions;

namespace AdventOfCode;

public class Day03Test
{
    [Theory]
    [InlineData(
        """
        ## 
        ##
        """,
        1
    )]
    [InlineData(
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
        1
    )]
    [InlineData(
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
        1
    )]
    [InlineData(
        """
        #..#
        .##.
        .##.
        #..#
        """,
        2
    )]
    [InlineData(
        """
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """,
        5
    )]
    [InlineData(
        """
        #####
        #####
        #####
        #####
        #####
        """,
        30
    )]
    public async Task Part1(string map, int expected)
    {
        // Act
        var actual = await Day03.Part1(
            new StringReader(map),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected.ToString());
    }

    [Theory]
    [InlineData(
        """
        ## 
        ##
        """,
        1
    )]
    [InlineData(
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
        1
    )]
    [InlineData(
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """,
        1
    )]
    [InlineData(
        """
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """,
        6
    )]
    [InlineData(
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
        5
    )]
    [InlineData(
        """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """,
        196
    )]
    public async Task Part2(string map, int expected)
    {
        // Act
        var actual = await Day03.Part2(
            new StringReader(map),
            TestContext.Current.CancellationToken
        );

        // Assert
        actual.Should().Be(expected.ToString());
    }
}
