using System;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakConfigurationTests
{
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
            new PeakSpec("Peak CPU", "/amdcpu/0/temperature/22", TimeSpan.FromSeconds(300)),
            new PeakSpec("Peak GPU", "/gpu-intel/0xE20B/temperature/0", TimeSpan.FromSeconds(60)),
        };

        ConfigurationAssertions.AssertParsesTo(json, expected);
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
        ConfigurationAssertions.AssertRejectedWithAll(json, reason);
    }

    [Fact]
    public void EveryProblemOfAConfigurationIsReportedInOneError()
    {
        ConfigurationAssertions.AssertRejectedWithAll(
            """{ "sensors": [ { "name": "", "source": "", "seconds": 0 } ] }""",
            "sensors[0] has an empty name",
            "sensors[0] has an empty source",
            "sensors[0] has 0 seconds");
    }
}
