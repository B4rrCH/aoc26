using System.Collections.Frozen;
using System.Diagnostics;

namespace AdventOfCode.Solutions;

public abstract class Day03 : ISolution
{
    public static async Task<string> Part1(TextReader reader, CancellationToken cancellation)
    {
        var map = await reader
            .ReadLinesAsync()
            .Select(l => l.Select(c => c is '#').ToArray())
            .ToArrayAsync(cancellation);

        var squares = 0;

        for (var top = 0; top < map.Length; top++)
        {
            for (var left = 0; left < map[top].Length; left++)
            {
                if (map[top][left] is false)
                {
                    continue;
                }

                for (var bottom = top + 1; bottom < map.Length; bottom++)
                {
                    if (map[bottom][left] is false)
                    {
                        continue;
                    }

                    var right = left + bottom - top;
                    if (
                        right >= map[top].Length
                        || map[top][right] is false
                        || map[bottom][right] is false
                    )
                    {
                        continue;
                    }

                    Debug.WriteLine($"Found square: ({left},{top}) -> ({bottom},{right})");
                    ++squares;
                }
            }
        }

        return squares.ToString();
    }

    public static async Task<string> Part2(TextReader reader, CancellationToken cancellation)
    {
        var map = await reader
            .ReadLinesAsync()
            .Select(l => l.Select(c => c is '#').ToArray())
            .ToArrayAsync(cancellation);

        var treeSet = map.SelectMany(
                (line, x) => line.Select((c, y) => (c, y)).Where(t => t.c).Select(t => (x, t.y))
            )
            .ToFrozenSet();
        var trees = treeSet.ToArray();

        var squares = 0;

        /*
         * e.g. we select 0 and 1, then we can define where 2 and 3 should be and just check
         * ....0..
         * .......
         * 1......
         * .......
         * ......3
         * .......
         * ..2....
         */
        foreach (var (x0, y0) in trees)
        {
            foreach (var (x1, y1) in trees)
            {
                if ((x0, y0) == (x1, y1))
                {
                    continue;
                }

                var (x2, y2) = (x1 + (y0 - y1), y1 + (x1 - x0));
                if (treeSet.Contains((x2, y2)) is false)
                {
                    continue;
                }

                var (x3, y3) = (x0 + (y0 - y1), y0 + (x1 - x0));
                if (treeSet.Contains((x3, y3)) is false)
                {
                    continue;
                }
                ++squares;
            }
        }

        // We counted every square four times this way (0, 1), (1, 2), (2, 3) and (3, 0)
        return (squares / 4).ToString();
    }
}
