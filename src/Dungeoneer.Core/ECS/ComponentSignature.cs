using System;
using System.Collections.Generic;

namespace Dungeoneer.Core.ECS;

internal sealed class ComponentSignature
{
    private readonly HashSet<Type> _types = new();

    public IReadOnlyCollection<Type> Types => _types;

    public void Add(Type type) => _types.Add(type);

    public void Remove(Type type) => _types.Remove(type);

    public bool Contains(Type type) => _types.Contains(type);

    public bool Matches(ReadOnlySpan<Type> required)
    {
        foreach (var type in required)
        {
            if (!_types.Contains(type))
            {
                return false;
            }
        }

        return true;
    }

}
