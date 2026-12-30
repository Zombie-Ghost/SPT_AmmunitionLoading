using System.Reflection;
using AmmunitionLoading.Components;
using AmmunitionLoading.Controllers;
using AmmunitionLoading.Utils;
using Comfort.Common;
using EFT;
using SPTushonka.Reflection.Patching;

namespace AmmunitionLoading.Patches;

public class RegisterPlayerPatch : ModulePatch
{
    private static LoadAmmoController _loadAmmoController;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(GameWorld).GetMethod(nameof(GameWorld.RegisterPlayer));
    }

    [PatchPostfix]
    public static void Postfix(GameWorld __instance, IPlayer iPlayer)
    {
        if (__instance is HideoutGameWorld)
        {
            return;
        }
        if (!iPlayer.IsYourPlayer)
        {
            return;
        }

        if (iPlayer is Player player)
        {
            DisposeLoadAmmoController();
            _loadAmmoController = new LoadAmmoController(player);
            _loadAmmoController.OnDispose += OnDispose;
            QuickAmmoSelector.Create(CommonUtils.EftBattleUIScreenTransform, _loadAmmoController);
            var loadAmmoUI = new LoadAmmoUI();
            loadAmmoUI.Initialize(CommonUtils.EftBattleUIScreenTransform, _loadAmmoController);

            L.Info($"Added LoadAmmoComponent to player: {player.Profile.Nickname}");
            return;
        }
        L.Error($"Unable to add LoadAmmoComponent to player: {iPlayer.Profile.Nickname}");
    }

    public static void DisposeLoadAmmoController()
    {
        _loadAmmoController?.Dispose();
    }

    public static void RefreshCurrentPlayer()
    {
        if (Singleton<GameWorld>.Instance is { MainPlayer: { } player } gameWorld)
        {
            Postfix(gameWorld, player);
        }
    }

    public static void UpdateLoadingSpeedLimit()
    {
        _loadAmmoController?.UpdateLoadingSpeedLimit();
    }

    private static void OnDispose()
    {
        _loadAmmoController.OnDispose -= OnDispose;
        _loadAmmoController = null;
    }
}
