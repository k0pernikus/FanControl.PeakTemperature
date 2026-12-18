# FanControl.PeakTemperature

A [FanControl](https://getfancontrol.com) plugin that publishes the highest temperature of the last few minutes as a sensor.

FanControl's Time Average sensor smooths a short spike away. This plugin keeps it: each sensor shows the highest reading of its source temperature over a sliding window, and when that peak leaves the window the next highest reading still inside the window takes over at once. Use it as a tray icon or graph source.

## Install

Copy the files of a release into a folder of its own under FanControl's `Plugins` folder (`Plugins\FanControl.PeakTemperature`), rename `FanControl.PeakTemperature.example.json` to `FanControl.PeakTemperature.json`, edit it and restart FanControl. FanControl names each sensor `Peak Temperature/<name>`; use that identifier wherever its configuration names a sensor, for example for a tray icon. The name it displays, and shows on hover, leads with the peak symbol `T̂` and states the window: `T̂ CPU, last 5 min`.

## Configure

Put `FanControl.PeakTemperature.json` next to the plugin DLL:

```json
{
  "sensors": [
    { "name": "CPU", "source": "/amdcpu/0/temperature/22", "seconds": 300 }
  ]
}
```

- `name` is the sensor name and must be unique. FanControl shows it as `T̂ <name>, last <window>`, for example `T̂ CPU, last 5 min`.
- `source` is the identifier of a CPU, GPU or motherboard temperature sensor, the form FanControl shows (`/amdcpu/0/temperature/2`).
- `seconds` is the window length, a whole number above 0.

A wrong file or an unknown `source` stops the plugin with an error naming the problem; an unknown `source` lists every available one.

## Build

```
mise install
dotnet build --configuration Release
dotnet test
```

The plugin is `src/FanControl.PeakTemperature/bin/Release/net10.0/FanControl.PeakTemperature.dll`.

## Compatibility

The target framework follows FanControl. FanControl V289 runs on .NET 10, and a .NET 10 runtime cannot load an assembly built for a newer .NET, so the plugin targets `net10.0` even though the SDK that builds it is the newest one. When FanControl moves to a newer runtime, the target moves with it.

The tests run on that same .NET 10 runtime, so `mise install` sets up the .NET 10 SDK next to the newest one.

Tested with FanControl V289.

The plugin compiles against LibreHardwareMonitorLib 0.9.6, the version FanControl V289 ships, and uses FanControl's own copy at run time. `Dlls/FanControl.Plugins.dll` is the plugin API copied from the same FanControl release.

## License

MIT
