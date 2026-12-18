using System;
using System.Linq;
using Xunit;

namespace FanControl.PeakTemperature.Tests;

[Trait("Tier", "unit")]
public sealed class PeakPresetsTests
{
    [Fact]
    public void EverySourceGetsOneStableSensorPerPresetWindow()
    {
        var specs = PeakPresets.Create(
        [
            new PresetSource("AMD Ryzen 9 5950X", "Core (Tctl/Tdie)", "/amdcpu/0/temperature/2"),
        ]);

        Assert.Equal<(string, string, TimeSpan)>(
            [
                ("AMD Ryzen 9 5950X Core (Tctl/Tdie), last 5 min", "/amdcpu/0/temperature/2", TimeSpan.FromMinutes(5)),
                ("AMD Ryzen 9 5950X Core (Tctl/Tdie), last 15 min", "/amdcpu/0/temperature/2", TimeSpan.FromMinutes(15)),
                ("AMD Ryzen 9 5950X Core (Tctl/Tdie), last 1 h", "/amdcpu/0/temperature/2", TimeSpan.FromHours(1)),
                ("AMD Ryzen 9 5950X Core (Tctl/Tdie), last 4 h", "/amdcpu/0/temperature/2", TimeSpan.FromHours(4)),
                ("AMD Ryzen 9 5950X Core (Tctl/Tdie), last 1 d", "/amdcpu/0/temperature/2", TimeSpan.FromDays(1)),
            ],
            specs.Select(spec => (spec.Id, spec.Source, spec.Window)));
    }

    [Fact]
    public void TwoSourcesWithTheSameHardwareAndSensorNameStillGetUniqueIds()
    {
        var specs = PeakPresets.Create(
        [
            new PresetSource("NVIDIA GeForce RTX 4090", "GPU Core", "/gpu-nvidia/1/temperature/0"),
            new PresetSource("NVIDIA GeForce RTX 4090", "GPU Core", "/gpu-nvidia/0/temperature/0"),
        ]);

        Assert.Equal(specs.Count, specs.Select(spec => spec.Id).Distinct(StringComparer.Ordinal).Count());
    }
}
