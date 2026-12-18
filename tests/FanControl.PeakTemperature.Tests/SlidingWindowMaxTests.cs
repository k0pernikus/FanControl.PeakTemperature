using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class SlidingWindowMaxTests
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(300);

    private static TimeSpan At(int seconds)
    {
        return TimeSpan.FromSeconds(seconds);
    }

    [Fact]
    public void TheNextHighestSampleInsideTheWindowTakesOverTheMomentThePeakExpires()
    {
        var window = new SlidingWindowMax(Window);
        window.Add(At(0), 90f);
        window.Add(At(100), 70f);
        window.Add(At(200), 60f);

        WindowAssertions.AssertMaxIs(window, At(299), 90f);
        WindowAssertions.AssertMaxIs(window, At(300), 70f);
        WindowAssertions.AssertMaxIs(window, At(400), 60f);
        WindowAssertions.AssertMaxIs(window, At(500), null);
    }

    [Fact]
    public void ALowerSampleAfterAPeakDoesNotLowerTheMaximumInsideTheWindow()
    {
        var window = new SlidingWindowMax(Window);
        window.Add(At(0), 80f);
        window.Add(At(10), 60f);
        window.Add(At(20), 50f);

        WindowAssertions.AssertMaxIs(window, At(20), 80f);
    }

    [Fact]
    public void AHigherSampleRaisesTheMaximumAtOnce()
    {
        var window = new SlidingWindowMax(Window);
        window.Add(At(0), 60f);
        window.Add(At(5), 75f);

        WindowAssertions.AssertMaxIs(window, At(5), 75f);
    }

    [Fact]
    public void ASampleOlderThanTheLatestOneIsRefused()
    {
        var window = new SlidingWindowMax(Window);
        window.Add(At(10), 60f);

        Assert.Throws<ArgumentOutOfRangeException>(() => window.Add(At(5), 70f));
    }
}
