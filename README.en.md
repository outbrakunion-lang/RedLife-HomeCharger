# RedLife Home Charger

A battery charger appears automatically at the table in garage.

**[Download the ready-to-install v0.3.0 mod](https://github.com/outbrakunion-lang/RedLife-HomeCharger/releases/download/v0.3.0/RedLifeHomeCharger-0.3.0.zip)**

## Installation (Windows, step by step)

**BepInEx, Unity libraries and the actual mod are separate downloads.** GitHub's `Code → Download ZIP` downloads source code, not a ready-to-install mod.

1. In Steam, go to Library → Red Life → gear icon → Manage → Browse local files. This opens the folder containing `Red Life.exe`. Close the game.
2. Download [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Open the ZIP and **extract all its contents directly into the folder containing `Red Life.exe`**, without an extra nested folder. Skip this step if a compatible BepInEx installation is already present.
3. Download [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Create `unity-libs` inside `BepInEx` if needed. Move the downloaded ZIP into that folder **without extracting it**. Its filename must be `6000.3.23.zip`. No renaming is needed if the name is already correct; avoid `.zip.zip`. Skip downloading it again if it is already there.
4. Separately download [RedLifeHomeCharger-0.3.0.zip — the actual mod](https://github.com/outbrakunion-lang/RedLife-HomeCharger/releases/download/v0.3.0/RedLifeHomeCharger-0.3.0.zip). Locate `RedLifeHomeCharger.dll` inside. The mod DLL is not included in BepInEx, the Unity libraries, or the GitHub source-code ZIP.
5. Create `BepInEx/plugins/` if missing. Create `BepInEx/plugins/RedLifeHomeCharger/` and extract the DLL into it. When updating, back up old mod files outside plugins and keep only one copy of each plugin DLL.
6. Launch the game. The first BepInEx IL2CPP launch may take longer while interop assemblies are generated. Load the game world. The charger should appear on the garage table. Check the log for the Home Charger plugin.

### Expected folder layout

```text
Red Life/
├── Red Life.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx/
    ├── core/
    ├── unity-libs/
    │   └── 6000.3.23.zip
    └── plugins/
        └── RedLifeHomeCharger/
            └── RedLifeHomeCharger.dll
```

Only relevant installation files are shown. `winhttp.dll` and `doorstop_config.ini` must be beside the EXE, not inside an extra archive folder.

### Troubleshooting

- Missing DLL: make sure you downloaded the actual mod ZIP from Releases, not the source-code archive.
- Missing `BepInEx/LogOutput.log`: check the BepInEx extraction and the game folder.
- Mod not loading: share `BepInEx/LogOutput.log` and a screenshot of the plugins folder; check for duplicate DLLs and verify game-version compatibility.
- To uninstall, close the game. Delete only `BepInEx/plugins/RedLifeHomeCharger/RedLifeHomeCharger.dll`. Do not remove BepInEx if other mods use it.

Build environment: Windows x64, Red Life on Unity 6000.3.23f1, BepInEx 6.0.0-be.793. Other game versions have not been tested.

## Uninstall

Remove `BepInEx/plugins/RedLifeHomeCharger/RedLifeHomeCharger.dll`. The old `BepInEx/config/local.redlife.homecharger.cfg` is no longer used.

## Verification and limitations

The mod does not directly edit game saves.

This repository contains the [source](src/Plugin.cs), [changelog](CHANGELOG.md), and [test report](TEST-REPORT.md). The release archive does not contain game DLLs or BepInEx.

Code license: [MIT](LICENSE).
