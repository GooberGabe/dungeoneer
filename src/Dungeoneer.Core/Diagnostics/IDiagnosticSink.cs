namespace Dungeoneer.Core.Diagnostics;

public interface IDiagnosticSink
{
    void Publish(string message);
}

public sealed class NullDiagnosticSink : IDiagnosticSink
{
    public void Publish(string message)
    {
        // Intentionally no-op.
    }
}
