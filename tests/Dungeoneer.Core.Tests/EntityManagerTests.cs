using Dungeoneer.Core.Components;
using Dungeoneer.Core.ECS;

namespace Dungeoneer.Core.Tests;

public class EntityManagerTests
{
    [Fact]
    public void CanCreateEntityAndAttachComponent()
    {
        var manager = new EntityManager();
        var entity = manager.CreateEntity();

        manager.AddComponent(entity, new TransformComponent());

        Assert.True(manager.HasComponent<TransformComponent>(entity));
    }

    [Fact]
    public void RemovingComponentUpdatesSignature()
    {
        var manager = new EntityManager();
        var entity = manager.CreateEntity();
        manager.AddComponent(entity, new TransformComponent());

        var removed = manager.RemoveComponent<TransformComponent>(entity);

        Assert.True(removed);
        Assert.False(manager.HasComponent<TransformComponent>(entity));
    }
}
