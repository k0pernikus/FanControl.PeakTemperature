using System;
using System.Collections.Generic;
using System.Linq;

namespace FanControl.PeakTemperature;

public sealed record PresetSource(string HardwareName, string SensorName, string Identifier);

public static class PeakPresets
{
    private static readonly TimeSpan[] Windows =
    [
        TimeSpan.FromMinutes(5),
        TimeSpan.FromMinutes(15),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(4),
        TimeSpan.FromDays(1),
    ];

    public static IReadOnlyList<PeakSpec> Create(IEnumerable<PresetSource> sources)
    {
        var ordered = sources.OrderBy(source => source.Identifier, StringComparer.Ordinal).ToList();
        var ambiguous = ordered
            .GroupBy(Label, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.Ordinal);

        return ordered
            .SelectMany(source => Windows.Select(window => Spec(source, window, ambiguous)))
            .ToList();
    }

    private static string Label(PresetSource source)
    {
        return $"{source.HardwareName} {source.SensorName}";
    }

    private static string LabelFor(PresetSource source, ISet<string> ambiguous)
    {
        var label = Label(source);

        if (!ambiguous.Contains(label))
        {
            return label;
        }

        return $"{label} ({source.Identifier})";
    }

    private static PeakSpec Spec(PresetSource source, TimeSpan window, ISet<string> ambiguous)
    {
        var label = LabelFor(source, ambiguous);
        var spec = new PeakSpec(label, label, source.Identifier, window);

        return spec with { Id = spec.DisplayName };
    }
}
