using Dungeoneer.Core.ECS;

namespace Dungeoneer.Core.World;

public interface IWorldContext
{
    EntityManager Entities { get; }

    ComponentPool<TComponent> GetPool<TComponent>() where TComponent : class, IComponent;
}
