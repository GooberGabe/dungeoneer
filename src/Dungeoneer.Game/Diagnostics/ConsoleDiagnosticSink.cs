using Dungeoneer.Core.Diagnostics;

namespace Dungeoneer.Game.Diagnostics;

public sealed class ConsoleDiagnosticSink : IDiagnosticSink
{
    private readonly object _gate = new();

    public void Publish(string message)
    {
        lock (_gate)
        {
            System.Console.WriteLine($"[Diag] {message}");
        }
    }
}
