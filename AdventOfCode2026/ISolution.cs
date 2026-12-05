namespace AdventOfCode;

public interface ISolution
{
    Task<string> Part1(TextReader reader, CancellationToken cancellation);
    Task<string> Part2(TextReader reader, CancellationToken cancellation);
}

public static class SolutionExtensions
{
    extension<TSolution>(TSolution)
        where TSolution : ISolution, new()
    {
        public static async Task Run(CancellationToken cancellationToken)
        {
            var solution = new TSolution();

            var file = $"Input/{typeof(TSolution).Name}";

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 1: ");
                Console.WriteLine(await solution.Part1(reader, cancellationToken));
            }

            using (var reader = new StreamReader(file))
            {
                Console.Write(typeof(TSolution).Name + " Part 2: ");
                Console.WriteLine(await solution.Part2(reader, cancellationToken));
            }
        }
    }
}
