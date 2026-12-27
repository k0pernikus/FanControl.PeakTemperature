using System;
using System.Threading;
using FanControl.Plugins;

namespace FanControl.PeakTemperature;

internal sealed class PeakSensor(PeakSpec spec) : IPluginSensor
{
    private readonly SlidingWindowMax window = new(spec.Window);
    private float current = float.NaN;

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

    public void Sample(TimeSpan now, float? reading)
    {
        if (reading is { } value)
        {
            window.Add(now, value);
        }

        Volatile.Write(ref current, window.MaxAt(now) ?? float.NaN);
    }

    public void Update()
    {
    }
}
