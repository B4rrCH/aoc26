using System.Buffers;

namespace AdventOfCode.Solutions;

public class Day05 : ISolution<Day05, int>
{
    private static readonly SearchValues<char> OperationSeparators = SearchValues.Create(
        ' ',
        '[',
        ']'
    );

    public static async ValueTask<int> Part1(TextReader reader, CancellationToken cancellation)
    {
        var operations = await ParseOperations(reader, cancellation);

        var seen = new HashSet<int> { 0 };
        for (var i = 0; i < 3; ++i)
        {
            var toAdd = operations.SelectMany(op => seen.Select(op.Apply)).ToHashSet();
            seen.UnionWith(toAdd);
        }

        return seen.Sum();
    }

    public static async ValueTask<int> Part2(TextReader reader, CancellationToken cancellation)
    {
        var operations = await ParseOperations(reader, cancellation);

        var seen = new HashSet<int> { 0 };
        while (true)
        {
            var toAdd = operations
                .SelectMany(op => seen.Select(op.Apply))
                .Where(n => n < 10_000)
                .ToHashSet();

            if (seen.IsSupersetOf(toAdd))
            {
                return toAdd.Sum();
            }
            seen.UnionWith(toAdd);
        }
    }

    private static async ValueTask<List<Operation>> ParseOperations(
        TextReader reader,
        CancellationToken cancellation
    )
    {
        var line = await reader.ReadToEndAsync(cancellation);
        var operations = new List<Operation>();
        foreach (var range in line.SplitAny(OperationSeparators))
        {
            var part = line.AsSpan(range);
            if (part.IsWhiteSpace())
            {
                continue;
            }

            operations.Add(
                part switch
                {
                    "oct" => new Octal(),
                    "bksp" => new Backspace(),
                    _ when int.TryParse(part, out var digit) => new Append(digit),
                    ['/', ..] when int.TryParse(part[1..], out var divisor) => new Divide(divisor),
                    ['*', ..] when int.TryParse(part[1..], out var factor) => new Multiply(factor),
                    _ when part.IndexOf("->") is > 0 and var arrow
                            && int.TryParse(part[..arrow], out var from)
                            && int.TryParse(part[(arrow + 2)..], out var to) => new Replace(
                        from,
                        to
                    ),
                    _ => new Noop(),
                }
            );
        }
        return operations;
    }

    private closed record Operation
    {
        public int Apply(int value)
        {
            return this switch
            {
                Append append => 10 * value + append.Digits,
                Divide divide => value / divide.Divisor,
                Multiply multiply => value * multiply.Factor,
                Noop => value,
                Backspace => value / 10,
                Octal => Digits(value, 8).Aggregate(0, (acc, digit) => 10 * acc + digit),
                Replace replace => Digits(value)
                    .Select(digit => digit == replace.From ? replace.To : digit)
                    .Aggregate(0, (acc, digit) => 10 * acc + digit),
            };
        }

        private static IEnumerable<int> Digits(int value, int @base = 10)
        {
            return value is 0 ? [0] : ReverseDigits(value, @base).Reverse();

            static IEnumerable<int> ReverseDigits(int value, int @base = 10)
            {
                while (value > 0)
                {
                    yield return value % @base;
                    value /= @base;
                }
            }
        }
    }

    private sealed record Append(int Digits) : Operation;

    private sealed record Noop : Operation;

    private sealed record Multiply(int Factor) : Operation;

    private sealed record Divide(int Divisor) : Operation;

    private sealed record Replace(int From, int To) : Operation;

    private sealed record Octal : Operation;

    private sealed record Backspace : Operation;
}
