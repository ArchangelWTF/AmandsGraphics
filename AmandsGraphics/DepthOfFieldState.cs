using UnityEngine.Rendering.PostProcessing;

namespace AmandsGraphics;

// Volume blending rebuilds the effect settings every frame, so the animation state is kept here and copied over
internal sealed class DepthOfFieldState
{
    public bool Enabled;
    public float Aperture = 5.6f;
    public float FocusDistance = 10f;
    public float FocalLength = 50f;
    public KernelSize KernelSize = KernelSize.Medium;

    public void ApplyTo(UnityEngine.Rendering.PostProcessing.DepthOfField target)
    {
        target.enabled.value = Enabled;
        target.aperture.value = Math.Max(Aperture, 0.05f);
        target.focalLength.value = Math.Max(FocalLength, 1f);
        // The renderer divides by focusDistance minus focalLength / 1000, so keep that above zero
        target.focusDistance.value = Math.Max(FocusDistance, target.focalLength.value / 1000f + 0.001f);
        target.kernelSize.value = KernelSize;
    }

    public static float Smooth(float current, float target, float speed, float deltaTime)
    {
        float weight = 1f - (float)Math.Exp(-Math.Max(0f, speed) * Math.Max(0f, deltaTime));
        return current + (target - current) * weight;
    }
}
