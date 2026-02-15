using Dungeoneer.Core.Timing;
using Dungeoneer.Core.World;

namespace Dungeoneer.Core.Systems;

public interface ISystem
{
    string Name { get; }

    void Update(in Tick tick, IWorldContext context);
}
