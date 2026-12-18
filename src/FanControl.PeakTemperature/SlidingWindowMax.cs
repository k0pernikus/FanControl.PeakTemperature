using System;
using System.Collections.Generic;

namespace FanControl.PeakTemperature;

public sealed class SlidingWindowMax
{
    private readonly TimeSpan window;
    private readonly LinkedList<Sample> samples = new();
    private TimeSpan latest = TimeSpan.MinValue;

    public SlidingWindowMax(TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(window), window, "the window must be longer than zero");
        }

        this.window = window;
    }

    public void Add(TimeSpan at, float value)
    {
        if (at < latest)
        {
            throw new ArgumentOutOfRangeException(nameof(at), at, $"a sample at {at} is older than the latest sample at {latest}");
        }

        latest = at;

        while (samples.Last is { } tail && tail.Value.Value <= value)
        {
            samples.RemoveLast();
        }

        samples.AddLast(new Sample(at, value));
    }

    public float? MaxAt(TimeSpan at)
    {
        while (samples.First is { } head && at - head.Value.At >= window)
        {
            samples.RemoveFirst();
        }

        return samples.First?.Value.Value;
    }

    private readonly record struct Sample(TimeSpan At, float Value);
}
