using System.Buffers;
using System.Runtime.CompilerServices;

namespace AdventOfCode;

internal static class TextReadExtensions
{
    extension(TextReader reader)
    {
        public IAsyncEnumerable<string> ReadLinesAsync()
        {
            return Impl(reader);

            static async IAsyncEnumerable<string> Impl(
                TextReader reader,
                [EnumeratorCancellation] CancellationToken cancellationToken = default
            )
            {
                while (await reader.ReadLineAsync(cancellationToken) is { } line)
                {
                    yield return line;
                }
            }
        }

        public IAsyncEnumerable<char> ReadCharsAsync()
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
}
