using System.Reflection;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsCameraManagerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraManagerRs).GetMethod(nameof(CameraManagerRs.Blur));
    }

    [PatchPrefix]
    public static bool PatchPrefix(CameraManagerRs __instance, bool isActive)
    {
        AmandsGraphicsClass.CameraClassBlur = isActive;

        var graphics = AmandsGraphicsPlugin.AmandsGraphicsClass;
        return graphics == null || !graphics.CanReplaceMenuBlur || (!isActive && __instance.IsActive);
    }
}
