using System.Reflection;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;

namespace AmandsGraphics.Patches.Effects;

public sealed class AmandsPainkillerAddEffectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EmptyDesaturateMaskAccumulator).GetMethod(nameof(EmptyDesaturateMaskAccumulator.AddEffect));
    }

    [PatchPostfix]
    public static void PatchPostfix(EmptyDesaturateMaskAccumulator __instance)
    {
        PainkillerSaturation.Apply(__instance);
    }
}
