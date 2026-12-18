using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakSpecTests
{
    [Theory]
    [InlineData(300, "CPU, last 5 min")]
    [InlineData(60, "CPU, last 1 min")]
    [InlineData(90, "CPU, last 90 s")]
    [InlineData(45, "CPU, last 45 s")]
    [InlineData(3600, "CPU, last 1 h")]
    [InlineData(5400, "CPU, last 90 min")]
    public void TheDisplayNameStatesTheWindowInTheLargestWholeUnit(int seconds, string expected)
    {
        var spec = new PeakSpec("CPU", "/amdcpu/0/temperature/22", TimeSpan.FromSeconds(seconds));

        Assert.Equal(expected, spec.DisplayName);
    }
}
