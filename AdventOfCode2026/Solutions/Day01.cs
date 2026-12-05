using System.Runtime.InteropServices;

namespace AdventOfCode.Solutions;

public sealed class Day01 : ISolution
{
    public async Task<string> Part1(TextReader reader, CancellationToken cancellationToken)
    {
        var idCounts = await CountIds(reader, cancellationToken);
        return idCounts
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, kvp) => product * kvp.Key)
            .ToString();
    }

    public async Task<string> Part2(TextReader reader, CancellationToken cancellationToken)
    {
        var idCounts = await CountIds(reader, cancellationToken);
        return idCounts
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, kvp) => product * kvp.Key)
            .ToString();
    }

    private static async Task<Dictionary<int, int>> CountIds(
        TextReader reader,
        CancellationToken cancellationToken
    )
    {
        var idCounts = new Dictionary<int, int>();

        while (
            await reader.ReadLineAsync(cancellationToken) is { } line
            && int.TryParse(line, out var id)
        )
        {
            idCounts.TryAdd(id, 0);
            idCounts[id]++;
        }
        return idCounts;
    }
}
