using System;
using System.Reflection;
using AmmunitionLoading.Utils;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace AmmunitionLoading.Patches;

public class InventoryScreenClosePatch : ModulePatch
{
    public static event Action OnInventoryClose;
    public static bool IsClosingInventory { get; private set; }

    protected override MethodBase GetTargetMethod()
    {
        return typeof(InventoryScreen).GetMethod(nameof(InventoryScreen.Close));
    }

    /// <summary>
    /// UI, Patch to NOT stop loading ammo on close
    /// </summary>
    [PatchPrefix]
    protected static void Prefix(InventoryScreen __instance)
    {
        if (!CommonUtils.InRaid) return;

        IsClosingInventory = true;
        if (__instance._inventoryController is Player.PlayerInventoryController playerInventoryController)
        {
            playerInventoryController.SetNextProcessLocked(false);
        }

        __instance._inventoryController = null;
        OnInventoryClose?.Invoke();
    }

    [PatchPostfix]
    protected static void Postfix()
    {
        IsClosingInventory = false;
    }
}
