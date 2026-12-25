using AmandsGraphics.Enums;
using UnityEngine;

namespace AmandsGraphics;

using ChromaticAberration = RenderStackStructure.ImageEffects.ChromaticAberrationStructure.ChromaticAberration;
using FastBlur = RenderStackStructure.ImageEffects.FastBlurStructure.FastBlur;

public partial class AmandsGraphicsClass
{
    private const float ShiftPerIntensity = 0.05f;

    private static FastBlur _fastBlur;
    private static ChromaticAberration _chromaticAberration;
    private static float _aberrationAnimation;
    private static float _aberrationIntensity;

    private void DetectHit()
    {
        if (!GraphicsMode || AmandsGraphicsPlugin.HealthEffectHit.Value == EEnabledFeature.Off || _fastBlur == null || !_fastBlur.IsEnabled || _fastBlur._isDead)
        {
            return;
        }

        _aberrationAnimation = 1f;
        _aberrationIntensity = _fastBlur._power / AmandsGraphicsPlugin.HitCAPower.Value * AmandsGraphicsPlugin.HitCAIntensity.Value;
        _fastBlur._IsEnabled_k__BackingField = false;
        SetAberration(_aberrationIntensity);
    }

    private static void UpdateHitEffect()
    {
        if (_aberrationAnimation <= 0f)
        {
            return;
        }

        _aberrationAnimation -= Time.deltaTime / AmandsGraphicsPlugin.HitCASpeed.Value;
        SetAberration(Mathf.Lerp(0f, _aberrationIntensity, _aberrationAnimation));
    }

    private static void StopHitEffect()
    {
        _aberrationAnimation = 0f;
        SetAberration(0f);
    }

    private static void SetAberration(float intensity)
    {
        if (_chromaticAberration == null)
        {
            return;
        }

        var settings = _chromaticAberration.VolumeValue.Baseline;
        settings.Enabled = intensity > 0f;
        settings.Shift = intensity * ShiftPerIntensity;
        _chromaticAberration.VolumeValue.Baseline = settings;
    }
}
