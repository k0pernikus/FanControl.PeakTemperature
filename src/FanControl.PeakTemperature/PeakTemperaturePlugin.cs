using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using FanControl.Plugins;
using LibreHardwareMonitor.Hardware;

namespace FanControl.PeakTemperature;

public sealed class PeakTemperaturePlugin(IPluginLogger logger) : IPlugin2
{
    private const string ConfigurationFileName = "FanControl.PeakTemperature.json";

    private Computer? computer;
    private IReadOnlyList<PeakSensor> sensors = [];
    private long startedAt;

    public string Name => "Peak Temperature";

    public void Initialize()
    {
        var path = ConfigurationPath();
        var opened = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMotherboardEnabled = true,
        };
        opened.Open();

        try
        {
            sensors = Resolve(opened, SpecsFor(opened, path));
        }
        catch
        {
            opened.Close();
            throw;
        }

        computer = opened;
        startedAt = Stopwatch.GetTimestamp();
    }

    public void Load(IPluginSensorsContainer _container)
    {
        foreach (var sensor in sensors)
        {
            _container.TempSensors.Add(sensor);
            logger.Log($"Peak Temperature: '{sensor.Name}' follows {sensor.Spec.Source} over {sensor.Spec.Window.TotalSeconds:0} s");
        }
    }

    public void Update()
    {
        var now = Stopwatch.GetElapsedTime(startedAt);

        foreach (var owner in sensors.Select(sensor => sensor.Owner).Distinct())
        {
            owner.Update();
        }

        foreach (var sensor in sensors)
        {
            sensor.Sample(now);
        }
    }

    public void Close()
    {
        computer?.Close();
        computer = null;
        sensors = [];
    }

    private static string ConfigurationPath()
    {
        var directory = Path.GetDirectoryName(typeof(PeakTemperaturePlugin).Assembly.Location)
            ?? throw new InvalidOperationException("the Peak Temperature plugin assembly has no file location");

        return Path.Combine(directory, ConfigurationFileName);
    }

    private IReadOnlyList<PeakSpec> SpecsFor(Computer opened, string path)
    {
        if (File.Exists(path))
        {
            return ReadSpecs(path);
        }

        var presets = PeakPresets.Create(PresetSources(opened));

        if (presets.Count == 0)
        {
            throw new InvalidOperationException($"{path} does not exist and the computer has no CPU or GPU temperature sensor to create the preset sensors from");
        }

        logger.Log($"Peak Temperature: {path} does not exist, creating {presets.Count} preset sensors for the CPU and GPU temperatures");

        return presets;
    }

    private static IEnumerable<PresetSource> PresetSources(Computer opened)
    {
        return opened.Hardware
            .Where(hardware => hardware.HardwareType is HardwareType.Cpu or HardwareType.GpuNvidia or HardwareType.GpuAmd or HardwareType.GpuIntel)
            .SelectMany(hardware => hardware.Sensors
                .Where(sensor => sensor.SensorType == SensorType.Temperature)
                .Select(sensor => new PresetSource(hardware.Name, sensor.Name, sensor.Identifier.ToString())));
    }

    private static IReadOnlyList<PeakSpec> ReadSpecs(string path)
    {
        try
        {
            return PeakConfiguration.Parse(File.ReadAllText(path));
        }
        catch (PeakConfigurationException exception)
        {
            throw new PeakConfigurationException($"{path}: {exception.Message}", exception);
        }
    }

    private static List<PeakSensor> Resolve(Computer computer, IReadOnlyList<PeakSpec> specs)
    {
        var temperatures = computer.Hardware
            .SelectMany(Locate)
            .Where(located => located.Sensor.SensorType == SensorType.Temperature)
            .ToList();

        return specs
            .Select(spec => Resolve(spec, temperatures))
            .ToList();
    }

    private static PeakSensor Resolve(PeakSpec spec, IReadOnlyList<Located> temperatures)
    {
        var match = temperatures.FirstOrDefault(located => located.Sensor.Identifier.ToString() == spec.Source);

        if (match is null)
        {
            var available = string.Join(Environment.NewLine, temperatures.Select(located => $"{located.Sensor.Identifier} ({located.Sensor.Name})"));
            throw new InvalidOperationException($"the source '{spec.Source}' of sensor '{spec.Id}' is not a temperature sensor of the CPU, GPU or motherboard; the available sources are:{Environment.NewLine}{available}");
        }

        return new PeakSensor(spec, match.Hardware, match.Sensor);
    }

    private static IEnumerable<Located> Locate(IHardware hardware)
    {
        foreach (var sensor in hardware.Sensors)
        {
            yield return new Located(hardware, sensor);
        }

        foreach (var located in hardware.SubHardware.SelectMany(Locate))
        {
            yield return located;
        }
    }

    private sealed record Located(IHardware Hardware, ISensor Sensor);
}
