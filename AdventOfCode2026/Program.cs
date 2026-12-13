using AdventOfCode;
using AdventOfCode.Solutions;

using var userCancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    // ReSharper disable once AccessToDisposedClosure
    userCancel.Cancel();
};

await Day01.Run(userCancel.Token);
await Day02.Run(userCancel.Token);
await Day03.Run(userCancel.Token);
await Day04.Run(userCancel.Token);
await Day05.Run(userCancel.Token);
await Day06.Run(userCancel.Token);
