using System;
using System.Collections.Generic;
using System.Reflection;
using AmmunitionLoading.Utils;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;

namespace AmmunitionLoading.Patches;

public static class LoadingEndPatches
{
    public static event Action OnLoadingEnd;
    private static Harmony _harmony;

    public static void Enable()
    {
        Disable();
        _harmony = new Harmony($"{nameof(AmmunitionLoading)}.{nameof(LoadingEndPatches)}");
        _harmony.CreateClassProcessor(typeof(LoadingEndPatches), true).Patch();
        L.Info($"Enabled patch {nameof(LoadingEndPatches)}");
    }

    public static void Disable()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
    }

    private static IEnumerable<MethodBase> TargetMethods()
    {
        var bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var controllerType = typeof(Player.PlayerInventoryController);
        var processTypes = new[]
        {
            controllerType.GetNestedType("LoadMagazineProcess", BindingFlags.Public | BindingFlags.NonPublic),
            controllerType.GetNestedType("UnloadMagazineProcess", BindingFlags.Public | BindingFlags.NonPublic),
        };

        foreach (var processType in processTypes)
        {
            var startMethod = processType?.GetMethod(nameof(IMagazineLoadingProcess.Start), bindingFlags);
            if (startMethod is null)
            {
                throw new MissingMethodException(processType?.FullName ?? controllerType.FullName, nameof(IMagazineLoadingProcess.Start));
            }

            yield return startMethod;
        }
    }

    public static void Postfix(Il2CppSystem.Threading.Tasks.Task<IResult> __result)
    {
        __result.ContinueWith(
            new Action<Il2CppSystem.Threading.Tasks.Task<IResult>>(
                _ => MainThread.Post(() => OnLoadingEnd?.Invoke())
            )
        );
    }
}
