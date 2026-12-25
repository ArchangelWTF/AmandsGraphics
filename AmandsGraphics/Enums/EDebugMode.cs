namespace AmandsGraphics.Enums;

public enum EDebugMode
{
    Flashlight,
    NVG,
    NVGOriginalColor,
    NightAmbientLight,
    HBAO,
    MysticalGlow,
    DefaultToACES,
    DefaultToFilmic,
    ACESToFilmic,
#if SPT_4_1
    useLut,
#endif
    CC_Vintage,
    CC_Sharpen,
    GlobalFog,
    ColorCorrectionCurves,
    LightsUseLinearIntensity,
    SunColor,
    SkyColor
}
