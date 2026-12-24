using UnityEngine;
using VolumetricLightRs = RenderStackStructure.VolumetricsStructure.VolumetricLight;

namespace AmandsGraphics;

/// <summary>
/// The flashlights on the player's own weapon together with the values the game gave them.
/// </summary>
internal static class AmandsFlashlights
{
    private static readonly List<Flashlight> _flashlights = [];

    public static void Register(Light light)
    {
        if (_flashlights.Exists(x => x.Light.Pointer == light.Pointer))
        {
            return;
        }

        var volumetricLight = light.GetComponent<VolumetricLightRs>();

        _flashlights.Add(new Flashlight
        {
            Light = light,
            Range = light.range,
            VolumetricLight = volumetricLight,
            ExtinctionCoef = volumetricLight != null ? volumetricLight._extinctionCoef : 0f
        });
    }

    public static void Apply(bool enabled)
    {
        // Lights are gone as soon as their weapon is
        _flashlights.RemoveAll(x => x.Light == null);

        foreach (var flashlight in _flashlights)
        {
            flashlight.Light.range = enabled
                ? flashlight.Range * AmandsGraphicsPlugin.FlashlightRange.Value
                : flashlight.Range;

            if (flashlight.VolumetricLight != null)
            {
                flashlight.VolumetricLight._extinctionCoef = enabled
                    ? AmandsGraphicsPlugin.FlashlightExtinctionCoef.Value
                    : flashlight.ExtinctionCoef;
                flashlight.VolumetricLight.Refresh();
            }
        }
    }

    private sealed class Flashlight
    {
        public Light Light { get; init; }
        public float Range { get; init; }
        public VolumetricLightRs VolumetricLight { get; init; }
        public float ExtinctionCoef { get; init; }
    }
}
