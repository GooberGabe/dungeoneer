using System.Numerics;
using Dungeoneer.Core.ECS;

namespace Dungeoneer.Core.Components;

public sealed class TransformComponent : IComponent
{
    public Vector2 Position { get; set; }

    public Vector2 Velocity { get; set; }

    public float Rotation { get; set; }

    public TransformComponent(Vector2 position, Vector2 velocity)
    {
        Position = position;
        Velocity = velocity;
    }

    public TransformComponent()
    {
    }
}
