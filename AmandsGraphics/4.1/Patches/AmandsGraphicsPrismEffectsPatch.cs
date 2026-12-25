using System.Reflection;
using SPT.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsPrismEffectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrismEffects).GetMethod(nameof(PrismEffects.OnEnable));
    }

    [PatchPostfix]
    public static void PatchPostFix(ref PrismEffects __instance)
    {
        if (__instance.gameObject.name == "FPS Camera")
        {
            AmandsGraphicsPlugin.AmandsGraphicsClass?.QueueCameraActivation(__instance);
        }
    }
}
