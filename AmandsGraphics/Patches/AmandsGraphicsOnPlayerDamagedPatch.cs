using System.Reflection;
using AmandsGraphics.Enums;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsOnPlayerDamagedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EmptyEffectController).GetMethod(
            nameof(EmptyEffectController.OnPlayerDamaged),
            [typeof(float), typeof(EBodyPart), typeof(EDamageType), typeof(float), typeof(MaterialType)]);
    }

    /// <summary>
    /// Replaces the blur the game has just started for a hit. The blur of a dead player stays.
    /// </summary>
    [PatchPostfix]
    public static void PatchPostfix(EmptyEffectController __instance)
    {
        var fastBlur = __instance._fastBlur;

        if (AmandsGraphicsPlugin.HealthEffectHit.Value == EEnabledFeature.On && fastBlur != null && fastBlur.IsEnabled && !fastBlur._isDead)
        {
            AmandsGraphicsPlugin.AmandsGraphicsClass.AmandsGraphicsHitEffect(fastBlur._power);
            fastBlur.IsEnabled = false;
        }
    }
}
