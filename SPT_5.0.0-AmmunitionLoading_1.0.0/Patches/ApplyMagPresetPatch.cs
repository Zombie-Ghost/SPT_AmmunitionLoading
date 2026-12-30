using System;
using System.Collections.Generic;
using System.Reflection;
using AmmunitionLoading.Utils;
using Diz.LanguageExtensions;
using EFT.Builds;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace AmmunitionLoading.Patches;

public class ApplyMagPresetPatch : ModulePatch
{
    public static event Action<MagPreset, List<Magazine>> OnApplyMagPreset;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemUiContext).GetMethod(nameof(ItemUiContext.ApplyMagPreset));
    }

    [PatchPrefix]
    protected static bool Prefix(
        ItemUiContext __instance,
        MagPreset preset,
        Il2CppSystem.Collections.Generic.IReadOnlyCollection<Magazine> magazines,
        ref Il2CppSystem.Threading.Tasks.Task<Option> __result
    )
    {
        ProfileMagazinePresetStore.UpdateMagPreset(preset);

        if (!CommonUtils.InRaid) return true;

        __result = Il2CppSystem.Threading.Tasks.Task.FromResult(default(Option));
        var magazineList = new List<Magazine>();
        foreach (var magazine in magazines)
        {
            magazineList.Add(magazine);
        }

        OnApplyMagPreset?.Invoke(preset, magazineList);
        return false;
    }
}
