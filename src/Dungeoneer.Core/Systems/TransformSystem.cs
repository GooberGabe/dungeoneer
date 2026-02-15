using Dungeoneer.Core.Components;
using Dungeoneer.Core.ECS;
using Dungeoneer.Core.Timing;
using Dungeoneer.Core.World;

namespace Dungeoneer.Core.Systems;

/// <summary>
/// Advances entity positions according to their velocity.
/// </summary>
public sealed class TransformSystem : ISystem
{
    private readonly ComponentPool<TransformComponent> _transforms;

    public string Name => nameof(TransformSystem);

    public TransformSystem(EntityManager entityManager)
    {
        _transforms = entityManager.GetPool<TransformComponent>();
    }

    public void Update(in Tick tick, IWorldContext context)
    {
        var delta = (float)tick.DeltaSeconds;
        foreach (var (entity, transform) in _transforms.Enumerate())
        {
            transform.Position += transform.Velocity * delta;
        }
    }
}
