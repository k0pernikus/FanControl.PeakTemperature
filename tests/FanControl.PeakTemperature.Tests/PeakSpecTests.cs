using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakSpecTests
{
    [Theory]
    [InlineData(300, "T\u0302 CPU, last 5 min")]
    [InlineData(60, "T\u0302 CPU, last 1 min")]
    [InlineData(90, "T\u0302 CPU, last 90 s")]
    [InlineData(45, "T\u0302 CPU, last 45 s")]
    [InlineData(3600, "T\u0302 CPU, last 1 h")]
    [InlineData(5400, "T\u0302 CPU, last 90 min")]
    public void TheDisplayNameLeadsWithThePeakSymbolAndStatesTheWindowInTheLargestWholeUnit(int seconds, string expected)
    {
        var spec = new PeakSpec("CPU", "/amdcpu/0/temperature/22", TimeSpan.FromSeconds(seconds));

        Assert.Equal(expected, spec.DisplayName);
    }
}
