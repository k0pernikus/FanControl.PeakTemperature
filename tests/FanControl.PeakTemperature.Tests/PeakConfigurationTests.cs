using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakConfigurationTests
{
    private static void AssertRejectedWithAll(string json, params string[] fragments)
    {
        var exception = Assert.Throws<PeakConfigurationException>(() => PeakConfiguration.Parse(json));

        Assert.All(fragments, fragment => Assert.Contains(fragment, exception.Message, StringComparison.Ordinal));
    }

    [Fact]
    public void EveryDeclaredSensorBecomesASpecWithItsWindowInSeconds()
    {
        const string json = """
            { "sensors": [
                { "name": "Peak CPU", "source": "/amdcpu/0/temperature/22", "seconds": 300 },
                { "name": "Peak GPU", "source": "/gpu-intel/0xE20B/temperature/0", "seconds": 60 }
            ] }
            """;

        var expected = new[]
        {
            new PeakSpec("Peak CPU", "Peak CPU", "/amdcpu/0/temperature/22", TimeSpan.FromSeconds(300)),
            new PeakSpec("Peak GPU", "Peak GPU", "/gpu-intel/0xE20B/temperature/0", TimeSpan.FromSeconds(60)),
        };

        Assert.Equal<PeakSpec>(expected, PeakConfiguration.Parse(json));
    }

    [Theory]
    [InlineData("""{ "sensors": [] }""", "sensors is empty")]
    [InlineData("""{ }""", "cannot be read")]
    [InlineData("""{ "sensors": """, "cannot be read")]
    [InlineData("""null""", "JSON value null")]
    [InlineData("""{ "sensors": [ { "name": "a", "source": "/x", "seconds": 300, "unit": "C" } ] }""", "cannot be read")]
    [InlineData("""{ "sensors": [ { "name": "a", "source": "/x", "seconds": 0 } ] }""", "has 0 seconds")]
    [InlineData("""{ "sensors": [ { "name": "a", "source": "/x", "seconds": -5 } ] }""", "has -5 seconds")]
    [InlineData("""{ "sensors": [ { "name": "a", "source": "/x", "seconds": 300 }, { "name": "a", "source": "/y", "seconds": 300 } ] }""", "'a' is used by 2 sensors")]
    public void AConfigurationThatCannotWorkIsRefusedWithTheReason(string json, string reason)
    {
        AssertRejectedWithAll(json, reason);
    }

    [Fact]
    public void EveryProblemOfAConfigurationIsReportedInOneError()
    {
        AssertRejectedWithAll(
            """{ "sensors": [ { "name": "", "source": "", "seconds": 0 } ] }""",
            "sensors[0] has an empty name",
            "sensors[0] has an empty source",
            "sensors[0] has 0 seconds");
    }
}
