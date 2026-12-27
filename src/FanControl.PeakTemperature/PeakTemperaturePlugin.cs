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
    private const string ConfigurationGuide = "https://github.com/k0pernikus/FanControl.PeakTemperature#configure";

    private Computer? computer;
    private List<PeakSensor> sensors = [];
    private IReadOnlyList<Followed> followed = [];
    private bool awaitsFirstUpdate;
    private long startedAt;

    public string Name => "Peak Temperature";

    public void Initialize()
    {
        sensors = ReadSpecs(ConfigurationPath())
            .Select(spec => new PeakSensor(spec))
            .ToList();
        awaitsFirstUpdate = true;
        startedAt = Stopwatch.GetTimestamp();
    }

    public void Load(IPluginSensorsContainer _container)
    {
        foreach (var sensor in sensors)
        {
            _container.TempSensors.Add(sensor);
        }
    }

    public void Update()
    {
        if (awaitsFirstUpdate)
        {
            awaitsFirstUpdate = false;
            Attach();
        }

        var now = Stopwatch.GetElapsedTime(startedAt);

        foreach (var owner in followed.Select(entry => entry.Owner).Distinct())
        {
            owner.Update();
        }

        foreach (var entry in followed)
        {
            entry.Sensor.Sample(now, entry.Source.Value);
        }
    }

    public void Close()
    {
        computer?.Close();
        computer = null;
        followed = [];
        sensors = [];
        awaitsFirstUpdate = false;
    }

    private static string ConfigurationPath()
    {
        var directory = Path.GetDirectoryName(typeof(PeakTemperaturePlugin).Assembly.Location)
            ?? throw new InvalidOperationException("the Peak Temperature plugin assembly has no file location");

        return Path.Combine(directory, ConfigurationFileName);
    }

    private static IReadOnlyList<PeakSpec> ReadSpecs(string path)
    {
        if (!File.Exists(path))
        {
            throw new PeakConfigurationException($"{path} does not exist; the plugin needs it to know which temperatures to follow, and {ConfigurationGuide} describes its format");
        }

        try
        {
            return PeakConfiguration.Parse(File.ReadAllText(path));
        }
        catch (PeakConfigurationException exception)
        {
            throw new PeakConfigurationException($"{path}: {exception.Message}", exception);
        }
    }

    private void Attach()
    {
        var opened = Open();

        try
        {
            followed = Resolve(opened, sensors);
        }
        catch
        {
            opened.Close();
            throw;
        }

        computer = opened;

        foreach (var entry in followed)
        {
            logger.Log($"Peak Temperature: '{entry.Sensor.Name}' follows {entry.Sensor.Spec.Source} over {entry.Sensor.Spec.Window.TotalSeconds:0} s");
        }
    }

    private static Computer Open()
    {
        var opened = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMotherboardEnabled = true,
        };
        opened.Open();

        try
        {
            foreach (var hardware in opened.Hardware)
            {
                Refresh(hardware);
            }
        }
        catch
        {
            opened.Close();
            throw;
        }

        return opened;
    }

    private static void Refresh(IHardware hardware)
    {
        hardware.Update();

        foreach (var part in hardware.SubHardware)
        {
            Refresh(part);
        }
    }

    private static List<Followed> Resolve(Computer opened, IReadOnlyList<PeakSensor> waiting)
    {
        var temperatures = opened.Hardware
            .SelectMany(Locate)
            .Where(located => located.Sensor.SensorType == SensorType.Temperature)
            .ToList();

        return waiting
            .Select(sensor => Resolve(sensor, temperatures))
            .ToList();
    }

    private static Followed Resolve(PeakSensor sensor, IReadOnlyList<Located> temperatures)
    {
        var match = temperatures.FirstOrDefault(located => located.Sensor.Identifier.ToString() == sensor.Spec.Source);

        if (match is null)
        {
            var available = string.Join(Environment.NewLine, temperatures.Select(located => $"{located.Sensor.Identifier} ({located.Sensor.Name})"));
            throw new InvalidOperationException($"the source '{sensor.Spec.Source}' of sensor '{sensor.Spec.Name}' is not a temperature sensor of the CPU, GPU or motherboard; the available sources are:{Environment.NewLine}{available}");
        }

        return new Followed(sensor, match.Hardware, match.Sensor);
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

    private sealed record Followed(PeakSensor Sensor, IHardware Owner, ISensor Source);
}
