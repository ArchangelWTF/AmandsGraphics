using System.Reflection;
using AmandsGraphics.Enums;
using SPTushonka.Reflection.Patching;

namespace AmandsGraphics.Patches;

using VolumetricLight = RenderStackStructure.VolumetricsStructure.VolumetricLight;

public sealed class AmandsGraphicsTacticalComboVisualControllerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TacticalComboVisualController).GetMethod(nameof(TacticalComboVisualController.UpdateBeams));
    }

    [PatchPostfix]
    private static void PatchPostfix(TacticalComboVisualController __instance)
    {
        var graphics = AmandsGraphicsPlugin.AmandsGraphicsClass;
        if (graphics == null || !graphics.IsCameraReady || !IsHeldByPlayer(__instance) || __instance._lights == null)
        {
            return;
        }

        var enabled = graphics.GraphicsMode && AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On;
        foreach (var light in __instance._lights)
        {
            if (light == null)
            {
                continue;
            }

            AmandsGraphicsClass.registeredLights.TryAdd(light, light.range);
            if (enabled)
            {
                light.range = AmandsGraphicsClass.registeredLights[light] * AmandsGraphicsPlugin.FlashlightRange.Value;
            }

            var volumetricLight = light.GetComponent<VolumetricLight>();
            if (volumetricLight == null)
            {
                continue;
            }

            AmandsGraphicsClass.registeredVolumetricLights.TryAdd(volumetricLight, volumetricLight._extinctionCoef);
            if (enabled)
            {
                volumetricLight._extinctionCoef = AmandsGraphicsPlugin.FlashlightExtinctionCoef.Value;
                volumetricLight.Refresh();
            }
        }
    }

    private static bool IsHeldByPlayer(TacticalComboVisualController controller)
    {
        var player = AmandsGraphicsClass.Player;
        return player != null && player.HandsController != null && player.HandsController.WeaponRoot != null
            && controller.transform.IsChildOf(player.HandsController.WeaponRoot);
    }
}
