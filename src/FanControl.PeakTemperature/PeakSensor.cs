using System;
using System.Threading;
using FanControl.Plugins;
using LibreHardwareMonitor.Hardware;

namespace FanControl.PeakTemperature;

internal sealed class PeakSensor(PeakSpec spec, IHardware owner, ISensor source) : IPluginSensor
{
    private readonly SlidingWindowMax window = new(spec.Window);
    private float current = float.NaN;

    public IHardware Owner => owner;

    public PeakSpec Spec => spec;

    public string Id => spec.Name;

    public string Name => spec.DisplayName;

    public float? Value
    {
        get
        {
            var reading = Volatile.Read(ref current);

            if (float.IsNaN(reading))
            {
                return null;
            }

            return reading;
        }
    }

    public void Sample(TimeSpan now)
    {
        if (source.Value is { } reading)
        {
            window.Add(now, reading);
        }

        Volatile.Write(ref current, window.MaxAt(now) ?? float.NaN);
    }

    public void Update()
    {
    }
}
