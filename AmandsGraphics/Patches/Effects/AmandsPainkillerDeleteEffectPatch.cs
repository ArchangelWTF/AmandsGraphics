using System.Reflection;
using AmandsGraphics.Enums;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace AmandsGraphics.Patches.Effects;

public sealed class AmandsPainkillerDeleteEffectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EmptyDesaturateMaskAccumulator).GetMethod(nameof(EmptyDesaturateMaskAccumulator.DeleteEffect));
    }

    [PatchPostfix]
    public static void PatchPostfix(EmptyDesaturateMaskAccumulator __instance)
    {
        if (AmandsGraphicsPlugin.HealthEffectPainkiller.Value == EEnabledFeature.On)
        {
            if (__instance.ActiveEffects.Count == 0)
            {
                __instance.MaxEffectValue = 0f;
            }
            else
            {
                __instance.MaxEffectValue = Mathf.Min(1.0f * AmandsGraphicsPlugin.PainkillerSaturation.Value, 1f);
            }
        }
    }
}
