using RenderStackStructure.ImageEffects.NightVisionStructure;

namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    private static NightVision _nightVision;
    private static float _defaultNightVisionNoise;
    private static float? _appliedNightVisionNoise;

    private void RefreshNightVision()
    {
        if (_nightVision == null)
        {
            return;
        }

        // Each device brings its own noise, so a value this mod did not set is the new default
        var noise = _nightVision.NoiseIntensity;
        var noiseChanged = noise != (_appliedNightVisionNoise ?? _defaultNightVisionNoise);
        if (noiseChanged)
        {
            _defaultNightVisionNoise = noise;
            _appliedNightVisionNoise = null;
        }

        var enabled = _nightVision.IsEnabled;
        if (enabled == NVG && (!noiseChanged || !enabled))
        {
            return;
        }

        NVG = enabled;
        if (!enabled)
        {
            RestoreNightVisionNoise();
        }

        UpdateAmandsGraphics();
    }

    private static void ApplyNightVisionNoise()
    {
        if (_nightVision == null)
        {
            return;
        }

        var noise = _defaultNightVisionNoise * _map.NVGNoiseIntensity.Value;
        _nightVision.NoiseIntensity = noise;
        _appliedNightVisionNoise = noise;
        _nightVision.ApplySettings();
    }

    private static void RestoreNightVisionNoise()
    {
        if (_nightVision == null || !_appliedNightVisionNoise.HasValue)
        {
            return;
        }

        _nightVision.NoiseIntensity = _defaultNightVisionNoise;
        _appliedNightVisionNoise = null;
        _nightVision.ApplySettings();
    }
}
