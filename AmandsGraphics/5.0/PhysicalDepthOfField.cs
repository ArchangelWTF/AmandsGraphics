using AmandsGraphics.Enums;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using UnityEngine;

namespace AmandsGraphics;

internal sealed class PhysicalDepthOfField
{
    private const float FilmHeight = 0.024f;
    private const float ReferenceHeight = 1080f;

    private readonly DepthOfField _effect;

    public DepthOfField Effect
    {
        get { return _effect; }
    }

    public bool Enabled { get; set; }
    public float Aperture { get; set; } = 5.6f;
    public float FocusDistance { get; set; } = 10f;
    public float FocalLength { get; set; } = 50f;
    public KernelSize KernelSize { get; set; } = KernelSize.Medium;

    public PhysicalDepthOfField(DepthOfField effect)
    {
        _effect = effect;
        _effect.BlurType = EBlurType.DiscBlur;
        _effect.BlurSampleCount = EBlurSampleCount.High;
        _effect.HighResolution = false;
        Apply();
    }

    public void Apply()
    {
        var settings = _effect.VolumeValue.Baseline;
        if (!Enabled && !settings.Enabled)
        {
            return;
        }

        var aperture = Mathf.Max(Aperture, 0.05f);
        var focalLength = Mathf.Max(FocalLength, 1f) / 1000f;
        // The blur size divides by the focus distance minus the focal length, so keep that above zero
        var focusDistance = Mathf.Max(FocusDistance, focalLength + 0.001f);
        var maxRadius = (int)KernelSize * 4f + 6f;
        var radius = focalLength * focalLength * ReferenceHeight / (aperture * (focusDistance - focalLength) * FilmHeight * 2f);

        settings.Enabled = Enabled;
        settings.FocusDistance = focusDistance;
        settings.FocusRange = 0f;
        // The effect divides the aperture by 10 and blurs at half resolution
        settings.Aperture = radius / maxRadius * 10f;
        settings.MaxBlur = maxRadius / 2f;
        settings.NearBlur = true;
        _effect.VolumeValue.Baseline = settings;
    }

    public static float Smooth(float current, float target, float speed, float deltaTime)
    {
        var weight = 1f - Mathf.Exp(-Mathf.Max(0f, speed) * Mathf.Max(0f, deltaTime));
        return current + (target - current) * weight;
    }
}
