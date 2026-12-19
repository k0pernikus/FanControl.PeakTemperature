# FanControl.PeakTemperature

A [FanControl](https://getfancontrol.com) plugin that publishes the highest temperature of the last few minutes as a sensor.

FanControl's Time Average sensor smooths a short spike away. This plugin keeps it: each sensor shows the highest reading of its source temperature over a sliding window, and when that peak leaves the window the next highest reading still inside the window takes over at once. Use it as a tray icon or graph source.

## Install

Each release has two files that FanControl's own plugin installer accepts:

- `FanControl.PeakTemperature.dll` alone, which creates the preset sensors (see Presets).
- `FanControl.PeakTemperature-<tag>.zip`, the same plugin plus an example configuration; FanControl unpacks it into its `Plugins\PeakTemperature` folder.

Install either with FanControl's plugin installer, or copy the files into `Plugins\PeakTemperature` yourself, and restart FanControl. FanControl names each sensor `Peak Temperature/<name>`; use that identifier wherever its configuration names a sensor, for example for a tray icon. The name it displays, and shows on hover, states the window: `CPU, last 5 min`.

## Configure

Put `FanControl.PeakTemperature.json` next to the plugin DLL:

```json
{
  "sensors": [
    { "name": "CPU", "source": "/amdcpu/0/temperature/22", "seconds": 300 }
  ]
}
```

- `name` is the sensor name and must be unique. FanControl shows it as `<name>, last <window>`, for example `CPU, last 5 min`.
- `source` is the identifier of a CPU, GPU or motherboard temperature sensor, the form FanControl shows (`/amdcpu/0/temperature/2`).
- `seconds` is the window length, a whole number above 0.

A wrong file or an unknown `source` stops the plugin with an error naming the problem; an unknown `source` lists every available one.

## Presets

Without a configuration file the plugin creates preset sensors: every temperature sensor of the CPU and the GPU, each over 5 minutes, 15 minutes, 1 hour, 4 hours and 1 day, named `<hardware> <sensor>, last <window>`. They can be picked in FanControl's own screens, for example the tray icons page, without editing a file. A configuration file replaces the presets with exactly the sensors it declares.

## Versioning

Releases follow [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html) and start at 1.0.0. A release is a Git tag `vMAJOR.MINOR.PATCH`; a tag with a suffix, such as `v1.1.0-rc.1`, is published as a prerelease. A published tag is never moved; a faulty release is fixed by the next patch version.

The public API, which decides the next version:

- the configuration file: `sensors` with `name`, `source` and `seconds`
- the sensor identifier `Peak Temperature/<name>` and the names of the preset sensors
- the preset windows: adding one raises the minor version, removing one the major version
- the release files `FanControl.PeakTemperature.dll` and `FanControl.PeakTemperature-<tag>.zip`
- the .NET version the plugin targets, which follows FanControl (see Compatibility)

A change that makes an existing setup stop working raises the major version.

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
