using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FanControl.PeakTemperature;

public sealed record PeakSpec(string Id, string Label, string Source, TimeSpan Window)
{
    public string DisplayName => $"{Label}, last {DescribeWindow(Window)}";

    private static string DescribeWindow(TimeSpan window)
    {
        var seconds = (long)window.TotalSeconds;

        if (seconds % 86400 == 0)
        {
            return $"{seconds / 86400} d";
        }

        if (seconds % 3600 == 0)
        {
            return $"{seconds / 3600} h";
        }

        if (seconds % 60 == 0)
        {
            return $"{seconds / 60} min";
        }

        return $"{seconds} s";
    }
}

public sealed class PeakConfigurationException(string message, Exception? inner = null) : Exception(message, inner);

public static class PeakConfiguration
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
    };

    public static IReadOnlyList<PeakSpec> Parse(string json)
    {
        var document = Deserialize(json);
        var problems = Problems(document.Sensors).ToList();

        if (problems.Count > 0)
        {
            throw new PeakConfigurationException($"the Peak Temperature configuration is invalid:{Environment.NewLine}{string.Join(Environment.NewLine, problems)}");
        }

        return document.Sensors
            .Select(entry => new PeakSpec(entry.Name, entry.Name, entry.Source, TimeSpan.FromSeconds(entry.Seconds)))
            .ToList();
    }

    private static ConfigurationDocument Deserialize(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<ConfigurationDocument>(json, Options)
                ?? throw new PeakConfigurationException("the Peak Temperature configuration is the JSON value null, not an object with a sensors list");
        }
        catch (JsonException exception)
        {
            throw new PeakConfigurationException($"the Peak Temperature configuration cannot be read: {exception.Message}", exception);
        }
    }

    private static IEnumerable<string> Problems(IReadOnlyList<SensorEntry> sensors)
    {
        if (sensors.Count == 0)
        {
            yield return "sensors is empty; declare at least one sensor";
        }

        foreach (var (entry, index) in sensors.Select((entry, index) => (entry, index)))
        {
            foreach (var problem in EntryProblems(entry))
            {
                yield return $"sensors[{index}] {problem}";
            }
        }

        foreach (var duplicate in sensors.GroupBy(entry => entry.Name, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            yield return $"the name '{duplicate.Key}' is used by {duplicate.Count()} sensors; every sensor needs its own name";
        }
    }

    private static IEnumerable<string> EntryProblems(SensorEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Name))
        {
            yield return "has an empty name";
        }

        if (string.IsNullOrWhiteSpace(entry.Source))
        {
            yield return "has an empty source";
        }

        if (entry.Seconds <= 0)
        {
            yield return $"has {entry.Seconds} seconds; the window must be a whole number of seconds above 0";
        }
    }

    private sealed record ConfigurationDocument([property: JsonRequired] IReadOnlyList<SensorEntry> Sensors);

    private sealed record SensorEntry(
        [property: JsonRequired] string Name,
        [property: JsonRequired] string Source,
        [property: JsonRequired] int Seconds);
}
