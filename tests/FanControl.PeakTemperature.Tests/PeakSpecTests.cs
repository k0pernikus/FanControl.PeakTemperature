using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakSpecTests
{
    [Theory]
    [InlineData(300, "Peak CPU, last 5 min")]
    [InlineData(60, "Peak CPU, last 1 min")]
    [InlineData(90, "Peak CPU, last 90 s")]
    [InlineData(45, "Peak CPU, last 45 s")]
    [InlineData(3600, "Peak CPU, last 1 h")]
    [InlineData(5400, "Peak CPU, last 90 min")]
    public void TheDisplayNameStatesTheWindowInTheLargestWholeUnit(int seconds, string expected)
    {
        var spec = new PeakSpec("Peak CPU", "/amdcpu/0/temperature/22", TimeSpan.FromSeconds(seconds));

        Assert.Equal(expected, spec.DisplayName);
    }
}
