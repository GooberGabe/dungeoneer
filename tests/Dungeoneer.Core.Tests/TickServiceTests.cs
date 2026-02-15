using Dungeoneer.Core.Timing;

namespace Dungeoneer.Core.Tests;

public class TickServiceTests
{
    [Fact]
    public void EmitsTicksBasedOnElapsedTime()
    {
        var tickService = new TickService(TimeSpan.FromSeconds(1.0 / 60.0));
        var emittedTicks = 0;
        tickService.TickProcessed += _ => emittedTicks++;

        tickService.Advance(TimeSpan.FromSeconds(0.5));

        Assert.Equal(30, emittedTicks);
    }

    [Fact]
    public void SpeedMultiplierAcceleratesTickEmission()
    {
        var tickService = new TickService(TimeSpan.FromSeconds(1.0 / 60.0))
        {
            SpeedMultiplier = 2.0
        };

        var emittedTicks = 0;
        tickService.TickProcessed += _ => emittedTicks++;

        tickService.Advance(TimeSpan.FromSeconds(0.25));

        Assert.Equal(30, emittedTicks);
    }
}
