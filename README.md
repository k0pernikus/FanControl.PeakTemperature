# FanControl.PeakTemperature

A [FanControl](https://getfancontrol.com) plugin that publishes the highest temperature of the last few minutes as a
sensor.

FanControl's Time Average sensor smooths a short spike away. This plugin keeps it: each sensor shows the highest
reading of its source temperature over a sliding window, and when that peak leaves the window the next highest reading
still inside the window takes over at once. Use it as a tray icon or graph source.

## Install

Each release has two files that FanControl's own plugin installer accepts:

- `FanControl.PeakTemperature.dll` alone.
- `FanControl.PeakTemperature-<tag>.zip`, the same plugin plus an example configuration; FanControl unpacks it into
  its `Plugins\PeakTemperature` folder.

Install either with FanControl's plugin installer, or copy the files into `Plugins\PeakTemperature` yourself, add the
configuration file (see Configure), and restart FanControl. FanControl names each sensor `Peak Temperature/<name>`;
use that identifier wherever its configuration names a sensor, for example for a tray icon. The name it displays, and
shows on hover, states the window: `CPU, last 5 min`.

## Configure

Put `FanControl.PeakTemperature.json` next to the plugin DLL:

```json
{
  "sensors": [
    { "name": "CPU", "source": "/amdcpu/0/temperature/22", "seconds": 300 }
  ]
}
```

- `name` is the sensor name and must be unique. FanControl shows it as `<name>, last <window>`, for example
  `CPU, last 5 min`.
- `source` is the identifier of a CPU, GPU or motherboard temperature sensor, the form FanControl shows
  (`/amdcpu/0/temperature/2`).
- `seconds` is the window length, a whole number above 0.

The file is required. A missing or wrong file stops the plugin when FanControl starts it, and FanControl then fails to
load its sensors until the file is right. An unknown `source` stops the plugin at FanControl's first update, while
FanControl keeps running. Either error is written to FanControl's `log.txt` and names the problem; an unknown `source`
lists every available one.

## Hardware Driver

The plugin reads its sources through its own LibreHardwareMonitor session. It opens that session at FanControl's first
update, after FanControl has selected its hardware driver, so it reads through the driver chosen in FanControl's
settings. LibreHardwareMonitor does not switch drivers while a second session is open: restart FanControl after
changing its driver option.

## Versioning

Releases follow [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html) and start at 1.0.0. A release is a
Git tag `vMAJOR.MINOR.PATCH`; a tag with a suffix, such as `v1.1.0-rc.1`, is published as a prerelease. A published
tag is never moved; a faulty release is fixed by the next patch version.

The public API, which decides the next version:

- the configuration file: `sensors` with `name`, `source` and `seconds`
- the sensor identifier `Peak Temperature/<name>`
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

The target framework follows FanControl. FanControl V291 runs on .NET 10, and a .NET 10 runtime cannot load an
assembly built for a newer .NET, so the plugin targets `net10.0` even though the SDK that builds it is the newest one.
When FanControl moves to a newer runtime, the target moves with it.

The tests run on that same .NET 10 runtime, so `mise install` sets up the .NET 10 SDK next to the newest one.

Tested with FanControl V291.

The plugin compiles against LibreHardwareMonitorLib 0.9.6, the version FanControl V291 ships, and uses FanControl's
own copy at run time. `Dlls/FanControl.Plugins.dll` is the plugin API copied from FanControl V289.

## License

MIT
