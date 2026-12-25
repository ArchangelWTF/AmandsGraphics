using System.Reflection;
using EFT.CameraControl;
using SPT.Reflection.Patching;
using UnityEngine;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsSetCameraPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(CameraManager).GetMethod(nameof(CameraManager.SetCamera));
    }

    // The game names a new camera after enabling it, so the OnEnable patch does not recognise it
    [PatchPostfix]
    private static void PatchPostfix(Camera camera)
    {
        if (camera.TryGetComponent<PrismEffects>(out var effects))
        {
            AmandsGraphicsPlugin.AmandsGraphicsClass?.QueueCameraActivation(effects);
        }
    }
}
