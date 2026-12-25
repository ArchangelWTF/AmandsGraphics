using AmandsGraphics.Enums;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    public bool CanReplaceMenuBlur => IsCameraReady && GraphicsMode && FPSCameraPostProcessLayer != null
        && FPSCameraPostProcessLayer.isActiveAndEnabled && FPSCameraDepthOfField != null
        && SystemInfo.graphicsShaderLevel >= 35 && AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off;

    internal void ApplyDepthOfField(PostProcessLayer layer, Camera camera)
    {
        if (!IsCameraReady || !GraphicsMode) return;
        DepthOfFieldState state = null;
        if (layer == FPSCameraPostProcessLayer && (SurroundDepthOfField || UIDepthOfField))
            state = FPSCameraDepthOfField;
        else if (layer == OpticCameraPostProcessLayer && AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off)
            state = OpticCameraDepthOfField;

        if (state == null) return;
        var target = GetCameraEffect<UnityEngine.Rendering.PostProcessing.DepthOfField>(layer);
        if (target == null) return;
        state.ApplyTo(target);
        if (state.Enabled && camera != null) camera.depthTextureMode |= DepthTextureMode.Depth;
    }

}
