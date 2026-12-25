using System.Reflection;
using SPT.Reflection.Patching;
using UnityEngine.Rendering.PostProcessing;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsFastBlurPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(FastBlur).GetMethod(nameof(FastBlur.Start));
    }

    [PatchPostfix]
    private static void PatchPostFix(ref FastBlur __instance)
    {
        if (__instance.gameObject.name == "FPS Camera")
        {
            AmandsGraphicsClass.fastBlur = __instance;
            PostProcessLayer FPSCameraPostProcessLayer = __instance.gameObject.GetComponent<PostProcessLayer>();
            if (FPSCameraPostProcessLayer != null)
            {
                AmandsGraphicsClass.FPSCameraChromaticAberration = AmandsGraphicsClass.GetCameraEffect<UnityEngine.Rendering.PostProcessing.ChromaticAberration>(FPSCameraPostProcessLayer);
                if (AmandsGraphicsClass.FPSCameraChromaticAberration != null)
                    AmandsGraphicsClass.FPSCameraChromaticAberration.enabled.value = false;
            }
        }
    }
}
