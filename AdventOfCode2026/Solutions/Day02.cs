using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Solutions;

public class Day02 : ISolution
{
    private const string Pattern = "roygbv";

    public async Task<string> Part1(TextReader reader, CancellationToken cancellation)
    {
        var steps = 0;
        var instructions = await reader
            .ReadCharsAsync()
            .TakeWhile(Pattern.Contains)
            .ToArrayAsync(cancellation);
        foreach (var instruction in instructions)
        {
            var distanceToNext = Distance(Pattern[steps % Pattern.Length], instruction);
            Debug.WriteLine($"Moving {distanceToNext} steps to next {instruction}");
            steps += distanceToNext;
        }
        return steps.ToString();
    }

    public async Task<string> Part2(TextReader reader, CancellationToken cancellation)
    {
        var instructionCounts = await reader
            .ReadCharsAsync()
            .TakeWhile(Pattern.Contains)
            .AggregateAsync(
                new Dictionary<char, int>(),
                (counts, instruction) =>
                {
                    counts.TryAdd(instruction, 0);
                    ++counts[instruction];
                    return counts;
                },
                cancellation
            );

        var steps = 0;
        while (instructionCounts.Count > 0)
        {
            var best = RemoveBestInstruction(steps);
            var distance = Distance(Pattern[steps % Pattern.Length], best);
            Debug.WriteLine($"Moving {distance} steps to next {best}");
            steps += distance;
        }

        return steps.ToString();

        char RemoveBestInstruction(int currentIndex)
        {
            for (var distance = Pattern.Length; distance > 0; distance--)
            {
                var bestIndex = (currentIndex + distance) % Pattern.Length;
                var best = Pattern[bestIndex];

                if (instructionCounts.ContainsKey(Pattern[bestIndex]) is false)
                {
                    continue;
                }
                if (--instructionCounts[best] is 0)
                {
                    instructionCounts.Remove(best);
                }
                return best;
            }

            throw new UnreachableException();
        }
    }

    private static int Distance(char instruction1, char instruction2)
    {
        var index1 = Pattern.IndexOf(instruction1);
        var index2 = Pattern.IndexOf(instruction2);
        // -1 before mod, then +1 after, so the values are in the interval [1, Pattern.Length]
        var distance = (index2 - index1 - 1 + 2 * Pattern.Length) % Pattern.Length + 1;
        return distance;
    }
}

file static class TextReadExtensions
{
    public static IAsyncEnumerable<char> ReadCharsAsync(this TextReader reader)
    {
        return Impl(reader);

        static async IAsyncEnumerable<char> Impl(
            TextReader reader,
            [EnumeratorCancellation] CancellationToken cancellationToken = default
        )
        {
            using var memoryOwner = MemoryPool<char>.Shared.Rent();
            var buffer = memoryOwner.Memory;
            while (true)
            {
                var read = await reader.ReadAsync(buffer, cancellationToken);
                if (read == 0)
                {
                    yield break;
                }

                for (var i = 0; i < read; i++)
                {
                    yield return buffer.Span[i];
                }
            }
        }
    }
}
