namespace AdventOfCode.Solutions;

public abstract class Day01 : ISolution<Day01, int>
{
    public static async ValueTask<int> Part1(TextReader reader, CancellationToken cancellationToken)
    {
        var idCounts = await CountIds(reader, cancellationToken);
        return idCounts
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, kvp) => product * kvp.Key);
    }

    public static async ValueTask<int> Part2(TextReader reader, CancellationToken cancellationToken)
    {
        var idCounts = await CountIds(reader, cancellationToken);
        return idCounts
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, kvp) => product * kvp.Key);
    }

    private static async ValueTask<Dictionary<int, int>> CountIds(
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
