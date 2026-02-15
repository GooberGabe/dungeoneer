using System.Threading;

namespace Dungeoneer.Core.ECS;

/// <summary>
/// Immutable identifier for entities managed by the ECS world.
/// </summary>
public readonly record struct EntityId(int Value)
{
    private static int _nextId;

    public static EntityId New()
    {
        var id = Interlocked.Increment(ref _nextId);
        return new EntityId(id);
    }

    public bool IsValid => Value > 0;

    public static EntityId Invalid => default;

    public override string ToString() => IsValid ? $"Entity:{Value}" : "Entity:Invalid";
}
