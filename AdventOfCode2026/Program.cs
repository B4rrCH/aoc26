using AdventOfCode;
using AdventOfCode.Solutions;

using var userCancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    // ReSharper disable once AccessToDisposedClosure
    userCancel.Cancel();
};

await Day01.Run<Day01, int>(userCancel.Token);
await Day02.Run<Day02, int>(userCancel.Token);
await Day03.Run<Day03, int>(userCancel.Token);
await Day04.Run<Day04, int>(userCancel.Token);
await Day05.Run<Day05, int>(userCancel.Token);
