using System.Text;

namespace AdventOfCode.Solutions;

public class Day04 : ISolution<Day04, int>
{
    public static async ValueTask<int> Part1(TextReader reader, CancellationToken cancellation)
    {
        var sum = await reader
            .ReadLinesAsync()
            .Select(s => ShortestPrefixLength(s))
            .SumAsync(cancellation);
        return sum;
    }

    public static async ValueTask<int> Part2(TextReader reader, CancellationToken cancellation)
    {
        var allLines = await reader
            .ReadLinesAsync()
            .AggregateAsync(
                new StringBuilder(),
                (sb, s) => sb.Append(s),
                sb => sb.ToString(),
                cancellation
            );
        return ShortestPrefixLength(allLines);
    }

    private static int ShortestPrefixLength(ReadOnlySpan<char> input)
    {
        var buffer = input.Length switch
        {
            <= 512 => stackalloc char[input.Length],
            _ => new char[input.Length],
        };

        outer:
        for (var prefixLength = 1; prefixLength < input.Length; prefixLength++)
        {
            var prefix = buffer[..prefixLength];
            input[..prefix.Length].CopyTo(prefix);

            for (var i = prefixLength; i < input.Length; i++)
            {
                if (input[i] is '?' || input[i] == buffer[i % prefixLength])
                {
                    continue;
                }

                if (buffer[i % prefixLength] is '?')
                {
                    buffer[i % prefixLength] = input[i];
                    continue;
                }

                continue outer;
            }

            return prefixLength;
        }

        return input.Length;
    }
}
