using System.Reflection;
using AmandsGraphics.Enums;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;

namespace AmandsGraphics.Patches.Effects;

public sealed class AmandsPainTogglePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EmptyRadialBlurAccumulator).GetMethod(nameof(EmptyRadialBlurAccumulator.Toggle));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref bool value)
    {
        if (AmandsGraphicsPlugin.HealthEffectPain.Value == EEnabledFeature.On)
        {
            value = false;
        }
    }
}
