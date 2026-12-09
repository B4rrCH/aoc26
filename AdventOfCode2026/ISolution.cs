using System.Diagnostics;

namespace AdventOfCode;

public interface ISolution<TResult>
{
    static abstract Task<TResult> Part1(TextReader reader, CancellationToken cancellation);
    static abstract Task<TResult> Part2(TextReader reader, CancellationToken cancellation);
}

public static class SolutionExtensions
{
    extension<TSolution, TResult>(TSolution)
        where TSolution : ISolution<TResult>
    {
        public static async Task Run(CancellationToken cancellationToken)
        {
            var file = $"Input/{typeof(TSolution).Name}";

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 1: ");
                var stopwatch = Stopwatch.StartNew();
                var solution1 = await TSolution.Part1(reader, cancellationToken);
                stopwatch.Stop();
                Console.WriteLine($"{solution1, -20} in {stopwatch.ElapsedMilliseconds:F1} ms");
            }

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 2: ");
                var stopwatch = Stopwatch.StartNew();
                var solution2 = await TSolution.Part2(reader, cancellationToken);
                stopwatch.Stop();
                Console.WriteLine($"{solution2, -20} in {stopwatch.ElapsedMilliseconds:F1} ms");
            }

            Console.WriteLine();
        }
    }
}
