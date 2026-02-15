using System;
using System.Collections.Generic;
using System.Linq;
using Dungeoneer.Core.Timing;
using Dungeoneer.Core.World;

namespace Dungeoneer.Core.Systems;

public sealed class SystemRegistry
{
    private readonly List<RegisteredSystem> _systems = new();
    private readonly IWorldContext _worldContext;

    public SystemRegistry(IWorldContext worldContext)
    {
        _worldContext = worldContext;
    }

    public void Register(ISystem system, int order = 0)
    {
        _systems.Add(new RegisteredSystem(system, order));
        _systems.Sort(static (left, right) => left.Order.CompareTo(right.Order));
    }

    public IReadOnlyCollection<string> RegisteredSystemNames => _systems.Select(s => s.System.Name).ToArray();

    public void UpdateAll(in Tick tick)
    {
        foreach (var entry in _systems)
        {
            entry.System.Update(tick, _worldContext);
        }
    }

    private sealed record RegisteredSystem(ISystem System, int Order);
}
