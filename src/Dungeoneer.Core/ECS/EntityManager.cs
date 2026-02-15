using System.Collections.Generic;

namespace Dungeoneer.Core.ECS;

/// <summary>
/// Central registry for entities and their components.
/// </summary>
public sealed class EntityManager
{
    private readonly Dictionary<EntityId, ComponentSignature> _signatures = new();
    private readonly Dictionary<Type, IComponentPool> _componentPools = new();

    public int EntityCount => _signatures.Count;

    public EntityId CreateEntity()
    {
        var entity = EntityId.New();
        _signatures[entity] = new ComponentSignature();
        return entity;
    }

    public bool DestroyEntity(EntityId entity)
    {
        if (!_signatures.Remove(entity, out var signature))
        {
            return false;
        }

        foreach (var type in signature.Types)
        {
            if (_componentPools.TryGetValue(type, out var pool))
            {
                pool.Remove(entity);
            }
        }

        return true;
    }

    public ComponentPool<TComponent> GetPool<TComponent>() where TComponent : class, IComponent
    {
        var type = typeof(TComponent);
        if (_componentPools.TryGetValue(type, out var pool))
        {
            return (ComponentPool<TComponent>)pool;
        }

        var componentPool = new ComponentPool<TComponent>();
        _componentPools[type] = componentPool;
        return componentPool;
    }

    public void AddComponent<TComponent>(EntityId entity, TComponent component) where TComponent : class, IComponent
    {
        EnsureEntityExists(entity);
        var pool = GetPool<TComponent>();
        pool.Set(entity, component);
        _signatures[entity].Add(typeof(TComponent));
    }

    public bool RemoveComponent<TComponent>(EntityId entity) where TComponent : class, IComponent
    {
        if (!_signatures.TryGetValue(entity, out var signature))
        {
            return false;
        }

        var pool = GetPool<TComponent>();
        if (!pool.Remove(entity))
        {
            return false;
        }

        signature.Remove(typeof(TComponent));
        return true;
    }

    public bool HasComponent<TComponent>(EntityId entity) where TComponent : class, IComponent
    {
        return _signatures.TryGetValue(entity, out var signature) && signature.Contains(typeof(TComponent));
    }

    public bool TryGetComponent<TComponent>(EntityId entity, out TComponent component) where TComponent : class, IComponent
    {
        component = default!;
        if (!_signatures.ContainsKey(entity))
        {
            return false;
        }

        var pool = GetPool<TComponent>();
        return pool.TryGet(entity, out component);
    }

    public IReadOnlyList<EntityId> Query(params Type[] requiredComponents)
    {
        var matches = new List<EntityId>();
        foreach (var (entity, signature) in _signatures)
        {
            if (signature.Matches(new ReadOnlySpan<Type>(requiredComponents)))
            {
                matches.Add(entity);
            }
        }

        return matches;
    }

    private void EnsureEntityExists(EntityId entity)
    {
        if (!_signatures.ContainsKey(entity))
        {
            throw new InvalidOperationException($"Entity {entity} does not exist.");
        }
    }
}
