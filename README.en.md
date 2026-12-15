# RedLife Home Charger

A battery charger appears automatically at the table in garage.

**[Download the ready-to-install v0.3.0 mod](https://github.com/outbrakunion-lang/RedLife-HomeCharger/releases/download/v0.3.0/RedLifeHomeCharger-0.3.0.zip)**

## Installation

1. Install [BepInEx 6 Unity IL2CPP for Windows x64, build be.793](https://builds.bepinex.dev/projects/bepinex_be) into the Red Life folder.
2. If needed, download [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) and place the ZIP at `Red Life/BepInEx/unity-libs/6000.3.23.zip` without extracting it.
3. Copy `RedLifeHomeCharger.dll` from the release archive to `Red Life/BepInEx/plugins/RedLifeHomeCharger/`.
4. Launch the game and load the world. The charger should appear in the fixed garage location.

Build environment: Windows x64, Red Life on Unity 6000.3.23f1, BepInEx 6.0.0-be.793. Other game versions have not been tested.

## Uninstall

Remove `BepInEx/plugins/RedLifeHomeCharger/RedLifeHomeCharger.dll`. The old `BepInEx/config/local.redlife.homecharger.cfg` is no longer used.

## Verification and limitations

The mod does not directly edit game saves.

This repository contains the [source](src/Plugin.cs), [changelog](CHANGELOG.md), and [test report](TEST-REPORT.md). The release archive does not contain game DLLs or BepInEx.

Code license: [MIT](LICENSE).
