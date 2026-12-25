using System.Reflection;
using SPT.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsPrismEffectsDisablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrismEffects).GetMethod(nameof(PrismEffects.OnDisable));
    }

    [PatchPrefix]
    public static void PatchPrefix(PrismEffects __instance)
    {
        AmandsGraphicsPlugin.AmandsGraphicsClass?.DeactivateCamera(__instance);
    }
}
