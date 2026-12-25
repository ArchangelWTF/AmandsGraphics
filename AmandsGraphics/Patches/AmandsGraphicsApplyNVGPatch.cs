using System.Reflection;
using SPT.Reflection.Patching;
using BSG.CameraEffects;
using AmandsGraphics.Enums;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsApplyNVGPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(NightVision).GetMethod(nameof(NightVision.StartSwitch));
    }

    [PatchPrefix]
    public static void PatchPrefix(NightVision __instance)
    {
        // Put the game's noise back before the switch so the postfix does not multiply an already multiplied value
        if (IsCurrentCamera(__instance))
            AmandsGraphicsClass.CaptureOriginalNightVisionNoise();
    }

    [PatchPostfix]
    public static void PatchPostFix(NightVision __instance)
    {
        if (IsCurrentCamera(__instance))
        {
            AmandsGraphicsClass.CaptureOriginalNightVisionNoise();
            if (AmandsGraphicsPlugin.AmandsGraphicsClass.GraphicsMode && AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.On)
            {
                AmandsGraphicsClass.ApplyNightVisionNoise();
            }
        }
    }

    private static bool IsCurrentCamera(NightVision instance)
    {
        var graphics = AmandsGraphicsPlugin.AmandsGraphicsClass;
        return graphics != null && graphics.IsCameraReady && instance == AmandsGraphicsClass.FPSCameraNightVision;
    }
}
