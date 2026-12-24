using System.Reflection;
using AmandsGraphics.Enums;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsTacticalComboVisualControllerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0002 // The copy of this method only runs for the weapons of other players
        return typeof(TacticalComboVisualController).GetMethod(nameof(TacticalComboVisualController.UpdateBeams));
#pragma warning restore SPT0002
    }

    [PatchPostfix]
    public static void PatchPostfix(TacticalComboVisualController __instance)
    {
        var player = AmandsGraphicsClass.Player;

        if (player == null || player.HandsController == null || __instance._lights == null
            || Vector3.Distance(__instance.transform.position, player.Position) >= 5f
            || !__instance.transform.IsChildOf(player.HandsController.WeaponRoot))
        {
            return;
        }

        foreach (var light in __instance._lights)
        {
            AmandsFlashlights.Register(light);
        }

        if (AmandsGraphicsPlugin.AmandsGraphicsClass.GraphicsMode && AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On)
        {
            AmandsFlashlights.Apply(true);
        }
    }
}
