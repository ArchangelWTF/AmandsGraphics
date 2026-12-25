using System.Reflection;
using SPT.Reflection.Patching;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsPostProcessPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PostProcessLayer).GetMethod(nameof(PostProcessLayer.UpdateVolumeSystem));
    }

    [PatchPostfix]
    public static void PatchPostfix(PostProcessLayer __instance, Camera cam)
    {
        // Volume blending resets the bundle settings every frame, so apply ours right after it
        AmandsGraphicsPlugin.AmandsGraphicsClass?.ApplyDepthOfField(__instance, cam);
    }
}
