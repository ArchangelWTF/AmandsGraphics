namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    private static float? appliedNightVisionNoise;

    internal static void CaptureOriginalNightVisionNoise()
    {
        if (FPSCameraNightVision == null) return;
        // Equipment can change the noise before StartSwitch, so keep that as the new default.
        // Never save the value this mod applied as the default.
        if (!appliedNightVisionNoise.HasValue || FPSCameraNightVision.NoiseIntensity != appliedNightVisionNoise.Value)
            defaultNightVisionNoiseIntensity = FPSCameraNightVision.NoiseIntensity;
        RestoreNightVisionNoise();
    }

    internal static void ApplyNightVisionNoise()
    {
        if (FPSCameraNightVision == null) return;
        float multiplier = scene == "Shopping_Mall_Scripts"
            ? AmandsGraphicsPlugin.InterchangeNVGNoiseIntensity.Value
            : AmandsGraphicsPlugin.NVGNoiseIntensity.Value;
        FPSCameraNightVision.NoiseIntensity = defaultNightVisionNoiseIntensity * multiplier;
        appliedNightVisionNoise = FPSCameraNightVision.NoiseIntensity;
        FPSCameraNightVision.ApplySettings();
    }

    internal static void RestoreNightVisionNoise()
    {
        if (FPSCameraNightVision != null)
        {
            FPSCameraNightVision.NoiseIntensity = defaultNightVisionNoiseIntensity;
            FPSCameraNightVision.ApplySettings();
        }
        appliedNightVisionNoise = null;
    }
}
