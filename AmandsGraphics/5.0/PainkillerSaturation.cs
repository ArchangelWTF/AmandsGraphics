using AmandsGraphics.Enums;
using EFT.CameraControl;

namespace AmandsGraphics;

internal static class PainkillerSaturation
{
    public static void Apply(EmptyDesaturateMaskAccumulator accumulator)
    {
        if (AmandsGraphicsPlugin.HealthEffectPainkiller.Value == EEnabledFeature.On)
        {
            accumulator.MaxEffectValue = accumulator.ActiveEffects.Count == 0 ? 0f : MathF.Min(AmandsGraphicsPlugin.PainkillerSaturation.Value, 1f);
        }
    }
}
