using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

[assembly: AssemblyFixture<AdventOfCode.XunitTraceListener>]

namespace AdventOfCode;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
internal sealed class XunitTraceListener : TraceListener
{
    public XunitTraceListener()
    {
        Trace.Listeners.Add(this);
    }

    protected override void Dispose(bool disposing)
    {
        Trace.Listeners.Remove(this);
        base.Dispose(disposing);
    }

    public override void Write(string? message)
    {
        if (message is not null)
        {
            TestContext.Current.TestOutputHelper?.Write(message);
        }
    }

    public override void WriteLine(string? message)
    {
        TestContext.Current.TestOutputHelper?.WriteLine(message ?? string.Empty);
    }
}
