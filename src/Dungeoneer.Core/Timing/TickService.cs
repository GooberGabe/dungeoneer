using System;

namespace Dungeoneer.Core.Timing;

public sealed class TickService
{
    private readonly double _tickDurationSeconds;
    private double _accumulator;
    private long _ticksProcessed;
    private double _speedMultiplier = 1d;

    public TickService(TimeSpan targetTickLength)
    {
        if (targetTickLength <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(targetTickLength), "Tick length must be positive.");
        }

        _tickDurationSeconds = targetTickLength.TotalSeconds;
    }

    public event Action<Tick>? TickProcessed;

    public double SpeedMultiplier
    {
        get => _speedMultiplier;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Speed multiplier must be positive.");
            }

            _speedMultiplier = value;
        }
    }

    public double TargetTickRate => 1d / _tickDurationSeconds;

    public void Advance(TimeSpan elapsed)
    {
        var scaledSeconds = elapsed.TotalSeconds * _speedMultiplier;
        _accumulator += scaledSeconds;

        while (_accumulator >= _tickDurationSeconds)
        {
            _accumulator -= _tickDurationSeconds;
            _ticksProcessed++;
            TickProcessed?.Invoke(new Tick(_ticksProcessed, _tickDurationSeconds, _speedMultiplier));
        }
    }

    public void Reset()
    {
        _accumulator = 0;
        _ticksProcessed = 0;
    }
}
