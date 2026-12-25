using System.Reflection;
using SPT.Reflection.Patching;
using BSG.CameraEffects;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsNVGPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(NightVision).GetMethod(nameof(NightVision.Switch));
    }

    [PatchPostfix]
    public static void PatchPostFix(ref NightVision __instance, bool on)
    {
        var graphics = AmandsGraphicsPlugin.AmandsGraphicsClass;
        if (graphics == null || !graphics.IsCameraReady || __instance != AmandsGraphicsClass.FPSCameraNightVision)
            return;

        if (graphics.GraphicsMode && AmandsGraphicsClass.NVG != on)
        {
            AmandsGraphicsClass.NVG = on;
            AmandsGraphicsPlugin.AmandsGraphicsClass.UpdateAmandsGraphics();
        }
        AmandsGraphicsClass.NVG = on;
    }
}
