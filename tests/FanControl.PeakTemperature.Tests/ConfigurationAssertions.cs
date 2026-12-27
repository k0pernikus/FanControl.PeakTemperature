using System;
using System.Collections.Generic;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

internal static class ConfigurationAssertions
{
    public static void AssertParsesTo(string json, IReadOnlyList<PeakSpec> expected)
    {
        Assert.Equal<PeakSpec>(expected, PeakConfiguration.Parse(json));
    }

    public static void AssertRejectedWithAll(string json, params string[] fragments)
    {
        var exception = Assert.Throws<PeakConfigurationException>(() => PeakConfiguration.Parse(json));

        Assert.All(fragments, fragment => Assert.Contains(fragment, exception.Message, StringComparison.Ordinal));
    }

    public static void AssertDisplayNameIs(PeakSpec spec, string expected)
    {
        Assert.Equal(expected, spec.DisplayName);
    }
}
