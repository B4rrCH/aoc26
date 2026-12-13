using System.Diagnostics;

namespace AdventOfCode;

public interface ISolution<TSelf, TResult> : ISolution<TSelf, TResult, TResult>
    where TSelf : ISolution<TSelf, TResult>;

public interface ISolution<TSelf, TResult1, TResult2>
    : ISolvePart1<TSelf, TResult1>,
        ISolvePart2<TSelf, TResult2>
    where TSelf : ISolution<TSelf, TResult1, TResult2>;

public interface ISolvePart1<TSelf, TResult> : ISolution
    where TSelf : ISolvePart1<TSelf, TResult>
{
    static abstract ValueTask<TResult> Part1(TextReader reader, CancellationToken cancellation);
    static async ValueTask<(string, TimeSpan)> ISolution.Part1String(
        TextReader reader,
        CancellationToken cancellation
    )
    {
        var stopwatch = Stopwatch.StartNew();
        var value = await TSelf.Part1(reader, cancellation);
        stopwatch.Stop();
        return ($"{value}", stopwatch.Elapsed);
    }
}

public interface ISolvePart2<TSelf, TResult> : ISolution
    where TSelf : ISolvePart2<TSelf, TResult>
{
    static abstract ValueTask<TResult> Part2(TextReader reader, CancellationToken cancellation);

    static async ValueTask<(string, TimeSpan)> ISolution.Part2String(
        TextReader reader,
        CancellationToken cancellation
    )
    {
        var stopwatch = Stopwatch.StartNew();
        var value = await TSelf.Part2(reader, cancellation);
        stopwatch.Stop();
        return ($"{value}", stopwatch.Elapsed);
    }
}

public interface ISolution
{
    static abstract ValueTask<(string, TimeSpan)> Part1String(
        TextReader reader,
        CancellationToken cancellation
    );
    static abstract ValueTask<(string, TimeSpan)> Part2String(
        TextReader reader,
        CancellationToken cancellation
    );
}

public static class SolutionExtensions
{
    extension<TSolution>(TSolution)
        where TSolution : ISolution
    {
        public static async Task Run(CancellationToken cancellationToken)
        {
            var file = $"Input/{typeof(TSolution).Name}";

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 1: ");
                var (solution1, timeTaken) = await TSolution.Part1String(reader, cancellationToken);
                Console.WriteLine($"{solution1, -20} in {timeTaken.TotalMilliseconds:F1} ms");
            }

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 2: ");
                var (solution2, timeTaken) = await TSolution.Part2String(reader, cancellationToken);
                Console.WriteLine($"{solution2, -20} in {timeTaken.TotalMilliseconds:F1} ms");
            }

            Console.WriteLine();
        }
    }
}
