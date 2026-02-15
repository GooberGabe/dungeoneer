using System.Collections.Generic;

namespace Dungeoneer.Core.ECS;

internal interface IComponentPool
{
    void Remove(EntityId entityId);
}

/// <summary>
/// Stores component instances of a single type.
/// </summary>
public sealed class ComponentPool<TComponent> : IComponentPool where TComponent : class, IComponent
{
    private readonly Dictionary<EntityId, TComponent> _components = new();

    public int Count => _components.Count;

    public IEnumerable<KeyValuePair<EntityId, TComponent>> Entries => _components;

    public void Set(EntityId entityId, TComponent component)
    {
        _components[entityId] = component;
    }

    public bool TryGet(EntityId entityId, out TComponent component)
    {
        return _components.TryGetValue(entityId, out component!);
    }

    public bool Contains(EntityId entityId) => _components.ContainsKey(entityId);

    public bool Remove(EntityId entityId)
    {
        return _components.Remove(entityId);
    }

    void IComponentPool.Remove(EntityId entityId) => Remove(entityId);

    public IEnumerable<(EntityId Entity, TComponent Component)> Enumerate()
    {
        foreach (var kv in _components)
        {
            yield return (kv.Key, kv.Value);
        }
    }
}
