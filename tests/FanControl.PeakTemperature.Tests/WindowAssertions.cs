using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

internal static class WindowAssertions
{
    public static void AssertMaxIs(SlidingWindowMax window, TimeSpan at, float? expected)
    {
        Assert.Equal(expected, window.MaxAt(at));
    }
}
