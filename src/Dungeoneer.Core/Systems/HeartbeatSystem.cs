using Dungeoneer.Core.Diagnostics;
using Dungeoneer.Core.Timing;
using Dungeoneer.Core.World;

namespace Dungeoneer.Core.Systems;

/// <summary>
/// Emits periodic diagnostic messages so we can verify the tick loop is alive.
/// </summary>
public sealed class HeartbeatSystem : ISystem
{
    private readonly IDiagnosticSink _sink;
    private readonly int _interval;
    private long _lastReportedTick;

    public HeartbeatSystem(IDiagnosticSink sink, int interval = 60)
    {
        _sink = sink;
        _interval = interval;
    }

    public string Name => nameof(HeartbeatSystem);

    public void Update(in Tick tick, IWorldContext context)
    {
        if (tick.Number - _lastReportedTick < _interval)
        {
            return;
        }

        _lastReportedTick = tick.Number;
        _sink.Publish($"Heartbeat tick {tick.Number} @ {tick.SpeedMultiplier:0.00}x speed");
    }
}
