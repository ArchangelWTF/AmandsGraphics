using System.Reflection;
using AmandsGraphics.Enums;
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

        if (!isActive && __instance.IsActive)
        {
            return true;
        }

        return AmandsGraphicsPlugin.UIDepthOfField.Value == EUIDepthOfField.Off;
    }
}
