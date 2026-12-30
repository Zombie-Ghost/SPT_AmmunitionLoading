/*
    Continuous Load Ammo - You are now able to continuously load or unload ammo outside your inventory!
    Copyright (C) 2026  ozen-m

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using Comfort.Common;
using AmmunitionLoading.Components;
using AmmunitionLoading.Models;
using AmmunitionLoading.Patches;
using AmmunitionLoading.Utils;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace AmmunitionLoading;

[BepInPlugin("com.zombieghost.ammunitionloading", "AmmunitionLoading", "1.0.0")]
[BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
public class AmmunitionLoading : BasePlugin
{
    private PatchManager _patchManager;
    private ScreensPatches.MultiSelectStopLoadingPatch _multiSelectPatch;
    private bool _patchesEnabled;

    public static ConfigEntry<bool> ModEnabled { get; private set; }
    public static ConfigEntry<float> SpeedLimit { get; private set; }
    public static ConfigEntry<bool> ReachableOnly { get; private set; }
    public static ConfigEntry<bool> InventoryTabs { get; private set; }
    public static ConfigEntry<bool> MagPresetFallback { get; private set; }
    public static ConfigEntry<bool> QuickLoadNotify { get; private set; }
    public static ConfigEntry<QuickLoadMode> QuickLoadMode { get; private set; }
    public static ConfigEntry<KeyboardShortcut> QuickLoadHotkey { get; private set; }

    public override void Load()
    {
        L.SetLogger(Log);
        ClassInjector.RegisterTypeInIl2Cpp<QuickAmmoSelector>();

        ModEnabled = Config.Bind(
            "General",
            "Enable Mod",
            true,
            new ConfigDescription(
                "Enable or disable all AmmunitionLoading features without restarting the game.",
                null,
                new ConfigurationManagerAttributes { Order = 6 }
            )
        );
        SpeedLimit = Config.Bind(
            "General",
            "Walking Speed While Loading (%)",
            45f,
            new ConfigDescription(
                "Walking speed while loading ammo outside the inventory. 0 stops movement; 100 is normal walking speed.",
                new AcceptableValueRange<float>(0f, 100f),
                new ConfigurationManagerAttributes { Order = 5 }
            )
        );
        ReachableOnly = Config.Bind(
            "General",
            "Reachable Places Only",
            true,
            new ConfigDescription(
                "Allow loading ammo outside the inventory only when Magazine and Ammo is in your Vest, Pockets, or Secure Container",
                null,
                new ConfigurationManagerAttributes { Order = 4 }
            )
        );
        InventoryTabs = Config.Bind(
            "General",
            "Inventory Tabs",
            true,
            new ConfigDescription(
                "Do not interrupt loading ammo when switching inventory tabs (maps tab, tasks tab, etc.)",
                null,
                new ConfigurationManagerAttributes { Order = 3 }
            )
        );
        MagPresetFallback = Config.Bind(
            "General",
            "Mag Preset Fallback",
            true,
            new ConfigDescription(
                "Fallback to quick load if magazine preset is unavailable",
                null,
                new ConfigurationManagerAttributes { Order = 2 }
            )
        );
        QuickLoadHotkey = Config.Bind(
            "Quick Load",
            "Hotkey",
            new KeyboardShortcut(KeyCode.K),
            new ConfigDescription("Key used to load ammo outside the inventory", null, new ConfigurationManagerAttributes { Order = 2 })
        );
        QuickLoadMode = Config.Bind(
            "Quick Load",
            "Mode",
            Models.QuickLoadMode.HighestPenetration,
            new ConfigDescription(
                "Highest Penetration Available - choose ammo that has the highest penetration power.\nLast Bullet in Magazine - prioritize the last ammo of the current weapon's magazine.\nLast Used Magazine Preset - load the last used magazine preset",
                null,
                new ConfigurationManagerAttributes { Order = 1 }
            )
        );
        QuickLoadNotify = Config.Bind(
            "Quick Load",
            "Notify",
            true,
            new ConfigDescription(
                "When using Quick Load, notify the player of the ammo being loaded",
                null,
                new ConfigurationManagerAttributes { Order = 0 }
            )
        );

        _patchManager = new PatchManager(this, true);
        _multiSelectPatch = MultiSelectInterop.StopLoadingMethod is not null
            ? new ScreensPatches.MultiSelectStopLoadingPatch()
            : null;
        ProfileMagazinePresetStore.LoadProfileLastPresets();
        ModEnabled.SettingChanged += OnModEnabledChanged;
        SpeedLimit.SettingChanged += OnSpeedLimitChanged;
        ApplyModEnabledState();
    }

    public override bool Unload()
    {
        ModEnabled.SettingChanged -= OnModEnabledChanged;
        SpeedLimit.SettingChanged -= OnSpeedLimitChanged;
        DisableModFeatures();
        RegisterPlayerPatch.DisposeLoadAmmoController();
        return true;
    }

    private void OnModEnabledChanged(object sender, EventArgs args)
    {
        ApplyModEnabledState();
    }

    private void OnSpeedLimitChanged(object sender, EventArgs args)
    {
        RegisterPlayerPatch.UpdateLoadingSpeedLimit();
    }

    private void ApplyModEnabledState()
    {
        if (ModEnabled.Value == _patchesEnabled) return;

        if (ModEnabled.Value)
        {
            _patchManager.EnablePatches();
            LoadingEndPatches.Enable();
            _multiSelectPatch?.Enable();
            _patchesEnabled = true;
            RegisterPlayerPatch.RefreshCurrentPlayer();
            Log.LogInfo("AmmunitionLoading enabled.");
            return;
        }

        DisableModFeatures();
        Log.LogInfo("AmmunitionLoading disabled.");
    }

    private void DisableModFeatures()
    {
        if (!_patchesEnabled) return;

        _multiSelectPatch?.Disable();
        LoadingEndPatches.Disable();
        _patchManager.DisablePatches();
        _patchesEnabled = false;
        RegisterPlayerPatch.DisposeLoadAmmoController();
    }
}
