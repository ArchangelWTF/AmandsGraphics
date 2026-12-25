using System.Reflection;
using EFT.CameraControl;
using SPT.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsWeaponDepthOfFieldPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraManager).GetMethod(nameof(CameraManager.SetZBlur));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        AmandsGraphicsPlugin.AmandsGraphicsClass?.MaintainWeaponDepthOfField();
    }
}
