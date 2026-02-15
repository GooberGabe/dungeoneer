using System;
using Dungeoneer.Core.ECS;

namespace Dungeoneer.Core.World;

public sealed class WorldContext : IWorldContext
{
    public WorldContext(EntityManager entities, IServiceProvider? services = null)
    {
        Entities = entities;
        Services = services;
    }

    public EntityManager Entities { get; }

    public IServiceProvider? Services { get; }

    public ComponentPool<TComponent> GetPool<TComponent>() where TComponent : class, IComponent
    {
        return Entities.GetPool<TComponent>();
    }
}
