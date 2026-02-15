namespace Dungeoneer.Core.Timing;

public readonly record struct Tick(long Number, double DeltaSeconds, double SpeedMultiplier)
{
    public static Tick Zero => new(0, 0, 1);
}
