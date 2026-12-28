# AmmunitionLoading

Client-side SPT 5.0.x BepInEx IL2CPP plugin, version 1.0.0.

The plugin keeps magazine loading active after closing the inventory, lets the player walk while loading, and retains quick loading and magazine preset support. A live configuration toggle enables or disables the plugin; walking speed while loading is configurable from 0% (stopped) to 100% (normal walking speed). Fika is an optional dependency.

Use the in-game configuration manager to toggle **Enable Mod** and adjust **Walking Speed While Loading (%)**. Start loading a magazine normally, then close the inventory to continue loading while moving.

Adapted from [SPT-ContinuousLoadAmmo](https://github.com/ozen-m/SPT-ContinuousLoadAmmo) by ozen-m.

## Build

Build `AmmunitionLoading.csproj` with the .NET 10 SDK. By default, game references are read from `D:\Escape From Tarkov SPT 5.0.1`; override the `SPTPath` MSBuild property if the installation is elsewhere.

Copy `bin\Release\net10.0\AmmunitionLoading.dll` to `BepInEx\plugins\AmmunitionLoading` in the matching SPT installation.

The source is distributed under GPL-3.0-or-later; see [LICENSE](./LICENSE).
