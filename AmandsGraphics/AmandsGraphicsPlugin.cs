using AmandsGraphics.Enums;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
#if SPT_4_1
using System.Collections;
using SPT.Reflection.Patching;
using UnityEngine.Rendering.PostProcessing;
using EBlurSampleCount = UnityStandardAssets.ImageEffects.DepthOfField.BlurSampleCount;
#else
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using Il2CppInterop.Runtime.Injection;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using SPTushonka.Reflection.Patching;
#endif

namespace AmandsGraphics;

[BepInPlugin(AmandsGraphicsCompileConstants.PLUGIN_GUID, AmandsGraphicsCompileConstants.PLUGIN_NAME, AmandsGraphicsCompileConstants.PLUGIN_VERSION)]
#if SPT_4_1
public class AmandsGraphicsPlugin : BaseUnityPlugin
#else
[BepInDependency("com.sptushonka.core")]
public class AmandsGraphicsPlugin : BasePlugin
#endif
{
    public static AmandsGraphicsClass AmandsGraphicsClass { get; private set; }
    public static ConfigEntry<KeyboardShortcut> GraphicsToggle { get; set; }
    public static ConfigEntry<EDebugMode> DebugMode { get; set; }

    public static ConfigEntry<EEnabledFeature> MotionBlur { get; set; }
    public static ConfigEntry<float> MotionBlurShutterAngle { get; set; }

    public static ConfigEntry<EEnabledFeature> HBAO { get; set; }
    public static ConfigEntry<float> HBAOIntensity { get; set; }
    public static ConfigEntry<float> HBAOSaturation { get; set; }
    public static ConfigEntry<float> HBAOAlbedoMultiplier { get; set; }
    public static ConfigEntry<float> LabsHBAOIntensity { get; set; }
    public static ConfigEntry<float> LabsHBAOSaturation { get; set; }
    public static ConfigEntry<float> LabsHBAOAlbedoMultiplier { get; set; }

    public static ConfigEntry<EDepthOfField> SurroundDepthOfField { get; set; }
    public static ConfigEntry<float> SurroundDOFOpticZoom { get; set; }
    public static ConfigEntry<float> SurroundDOFAperture { get; set; }
    public static ConfigEntry<float> SurroundDOFSpeed { get; set; }
    public static ConfigEntry<float> SurroundDOFFocalLength { get; set; }
    public static ConfigEntry<float> SurroundDOFFocalLengthOff { get; set; }
    public static ConfigEntry<KernelSize> DOFKernelSize { get; set; }

    public static ConfigEntry<EUIDepthOfField> UIDepthOfField { get; set; }
    public static ConfigEntry<float> UIDOFAperture { get; set; }
    public static ConfigEntry<float> UIDOFDistance { get; set; }
    public static ConfigEntry<float> UIDOFSpeed { get; set; }
    public static ConfigEntry<float> UIDOFFocalLength { get; set; }

    public static ConfigEntry<EWeaponDepthOfField> WeaponDepthOfField { get; set; }
    public static ConfigEntry<float> WeaponDOFSpeed { get; set; }
    public static ConfigEntry<float> WeaponDOFWeaponMaxBlurSize { get; set; }
    public static ConfigEntry<float> WeaponDOFIronSightMaxBlurSize { get; set; }
    public static ConfigEntry<float> WeaponDOFSightMaxBlurSize { get; set; }
    public static ConfigEntry<float> WeaponDOFNVGMaxBlurSize { get; set; }
    public static ConfigEntry<float> WeaponDOFWeaponFocalLength { get; set; }
    public static ConfigEntry<float> WeaponDOFIronSightFocalLength { get; set; }
    public static ConfigEntry<float> WeaponDOFSightFocalLength { get; set; }
    public static ConfigEntry<float> WeaponDOFNVGFocalLength { get; set; }
    public static ConfigEntry<float> WeaponDOFAperture { get; set; }
    public static ConfigEntry<EBlurSampleCount> WeaponDOFBlurSampleCount { get; set; }

    public static ConfigEntry<EDepthOfField> OpticDepthOfField { get; set; }
    public static ConfigEntry<float> OpticDOFOpticZoom { get; set; }
    public static ConfigEntry<float> OpticDOFAperture1x { get; set; }
    public static ConfigEntry<float> OpticDOFAperture2x { get; set; }
    public static ConfigEntry<float> OpticDOFAperture4x { get; set; }
    public static ConfigEntry<float> OpticDOFAperture6x { get; set; }
    public static ConfigEntry<float> OpticDOFSpeed { get; set; }
    public static ConfigEntry<EOpticDOFFocalLengthMode> OpticDOFFocalLengthMode { get; set; }
    public static ConfigEntry<float> OpticDOFFocalLength { get; set; }
    public static ConfigEntry<KernelSize> OpticDOFKernelSize { get; set; }
    public static ConfigEntry<ERaycastQuality> OpticDOFRaycastQuality { get; set; }
    public static ConfigEntry<float> OpticDOFDistanceSpeed { get; set; }
    public static ConfigEntry<float> OpticDOFRaycastDistance { get; set; }
    public static ConfigEntry<float> OpticDOFTargetDistance { get; set; }

    public static ConfigEntry<EEnabledFeature> Flashlight { get; set; }
    public static ConfigEntry<float> FlashlightRange { get; set; }
    public static ConfigEntry<float> FlashlightExtinctionCoef { get; set; }

    public static ConfigEntry<EEnabledFeature> NVG { get; set; }
    public static ConfigEntry<ETonemap> NVGTonemap { get; set; }
    public static ConfigEntry<float> NVGAmbientContrast { get; set; }
    public static ConfigEntry<float> InterchangeNVGAmbientContrast { get; set; }
    public static ConfigEntry<float> NVGNoiseIntensity { get; set; }
    public static ConfigEntry<float> InterchangeNVGNoiseIntensity { get; set; }
    public static ConfigEntry<bool> NVGOriginalColor { get; set; }
    public static ConfigEntry<float> NVGOriginalSkyColor { get; set; }
    public static ConfigEntry<float> InterchangeNVGOriginalSkyColor { get; set; }
    public static ConfigEntry<float> NVGMoonLightIntensity { get; set; }

    public static ConfigEntry<EEnabledFeature> NightAmbientLight { get; set; }
    public static ConfigEntry<float> NightAmbientContrast { get; set; }
    public static ConfigEntry<float> InterchangeNightAmbientContrast { get; set; }

    public static ConfigEntry<EEnabledFeature> MysticalGlow { get; set; }
    public static ConfigEntry<float> MysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> GroundZeroMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> StreetsMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> CustomsMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> LighthouseMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> InterchangeMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> WoodsMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> ReserveMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> ShorelineMysticalGlowIntensity { get; set; }

    public static ConfigEntry<EEnabledFeature> HealthEffectHit { get; set; }
    public static ConfigEntry<float> HitCAIntensity { get; set; }
    public static ConfigEntry<float> HitCASpeed { get; set; }
    public static ConfigEntry<float> HitCAPower { get; set; }

    public static ConfigEntry<EEnabledFeature> HealthEffectPainkiller { get; set; }
    public static ConfigEntry<float> PainkillerSaturation { get; set; }
    public static ConfigEntry<EEnabledFeature> HealthEffectPain { get; set; }
    public static ConfigEntry<float> SunMeshBrightness { get; set; }
    public static ConfigEntry<float> SkyBrightness { get; set; }

    public static ConfigEntry<float> Brightness { get; set; }
    public static ConfigEntry<EGlobalTonemap> Tonemap { get; set; }
    public static ConfigEntry<float> BloomIntensity { get; set; }
    public static ConfigEntry<bool> UseBSGCC_Vintage { get; set; }
    public static ConfigEntry<bool> UseBSGCC_Sharpen { get; set; }
    public static ConfigEntry<bool> UseBSGGlobalFog { get; set; }
    public static ConfigEntry<bool> UseBSGColorCorrectionCurves { get; set; }
    public static ConfigEntry<bool> LightsUseLinearIntensity { get; set; }
    public static ConfigEntry<bool> SunColor { get; set; }
    public static ConfigEntry<bool> SkyColor { get; set; }

    public static ConfigEntry<float> GroundZeroFogLevel { get; set; }
    public static ConfigEntry<float> StreetsFogLevel { get; set; }
    public static ConfigEntry<float> CustomsFogLevel { get; set; }
    public static ConfigEntry<float> LighthouseFogLevel { get; set; }
    public static ConfigEntry<float> InterchangeFogLevel { get; set; }
    public static ConfigEntry<float> WoodsFogLevel { get; set; }
    public static ConfigEntry<float> ReserveFogLevel { get; set; }
    public static ConfigEntry<float> ShorelineFogLevel { get; set; }

    public static ConfigEntry<ETonemap> GroundZeroTonemap { get; set; }
    public static ConfigEntry<ETonemap> StreetsTonemap { get; set; }
    public static ConfigEntry<ETonemap> LabsTonemap { get; set; }
    public static ConfigEntry<ETonemap> CustomsTonemap { get; set; }
    public static ConfigEntry<ETonemap> FactoryTonemap { get; set; }
    public static ConfigEntry<ETonemap> FactoryNightTonemap { get; set; }
    public static ConfigEntry<ETonemap> LighthouseTonemap { get; set; }
    public static ConfigEntry<ETonemap> InterchangeTonemap { get; set; }
    public static ConfigEntry<ETonemap> WoodsTonemap { get; set; }
    public static ConfigEntry<ETonemap> ReserveTonemap { get; set; }
    public static ConfigEntry<ETonemap> ShorelineTonemap { get; set; }
    public static ConfigEntry<ETonemap> LabyrinthTonemap { get; set; }
    public static ConfigEntry<Vector3> LabyrinthACES { get; set; }
    public static ConfigEntry<Vector3> LabyrinthACESS { get; set; }
    public static ConfigEntry<Vector3> LabyrinthFilmic { get; set; }
    public static ConfigEntry<Vector3> LabyrinthFilmicS { get; set; }
    public static ConfigEntry<float> LabyrinthFogLevel { get; set; }
    public static ConfigEntry<float> LabyrinthHBAOIntensity { get; set; }
    public static ConfigEntry<float> LabyrinthHBAOSaturation { get; set; }
    public static ConfigEntry<float> LabyrinthHBAOAlbedoMultiplier { get; set; }
    public static ConfigEntry<ETonemap> HideoutTonemap { get; set; }

    public static ConfigEntry<Vector3> GroundZeroACES { get; set; }
    public static ConfigEntry<Vector3> GroundZeroACESS { get; set; }
    public static ConfigEntry<Vector3> StreetsACES { get; set; }
    public static ConfigEntry<Vector3> StreetsACESS { get; set; }
    public static ConfigEntry<Vector3> LabsACES { get; set; }
    public static ConfigEntry<Vector3> LabsACESS { get; set; }
    public static ConfigEntry<Vector3> CustomsACES { get; set; }
    public static ConfigEntry<Vector3> CustomsACESS { get; set; }
    public static ConfigEntry<Vector3> FactoryACES { get; set; }
    public static ConfigEntry<Vector3> FactoryACESS { get; set; }
    public static ConfigEntry<Vector3> FactoryNightACES { get; set; }
    public static ConfigEntry<Vector3> FactoryNightACESS { get; set; }
    public static ConfigEntry<Vector3> LighthouseACES { get; set; }
    public static ConfigEntry<Vector3> LighthouseACESS { get; set; }
    public static ConfigEntry<Vector3> InterchangeACES { get; set; }
    public static ConfigEntry<Vector3> InterchangeACESS { get; set; }
    public static ConfigEntry<Vector3> WoodsACES { get; set; }
    public static ConfigEntry<Vector3> WoodsACESS { get; set; }
    public static ConfigEntry<Vector3> ReserveACES { get; set; }
    public static ConfigEntry<Vector3> ReserveACESS { get; set; }
    public static ConfigEntry<Vector3> ShorelineACES { get; set; }
    public static ConfigEntry<Vector3> ShorelineACESS { get; set; }
    public static ConfigEntry<Vector3> HideoutACES { get; set; }
    public static ConfigEntry<Vector3> HideoutACESS { get; set; }

    public static ConfigEntry<Vector3> GroundZeroFilmic { get; set; }
    public static ConfigEntry<Vector3> GroundZeroFilmicS { get; set; }
    public static ConfigEntry<Vector3> StreetsFilmic { get; set; }
    public static ConfigEntry<Vector3> StreetsFilmicS { get; set; }
    public static ConfigEntry<Vector3> LabsFilmic { get; set; }
    public static ConfigEntry<Vector3> LabsFilmicS { get; set; }
    public static ConfigEntry<Vector3> CustomsFilmic { get; set; }
    public static ConfigEntry<Vector3> CustomsFilmicS { get; set; }
    public static ConfigEntry<Vector3> FactoryFilmic { get; set; }
    public static ConfigEntry<Vector3> FactoryFilmicS { get; set; }
    public static ConfigEntry<Vector3> FactoryNightFilmic { get; set; }
    public static ConfigEntry<Vector3> FactoryNightFilmicS { get; set; }
    public static ConfigEntry<Vector3> LighthouseFilmic { get; set; }
    public static ConfigEntry<Vector3> LighthouseFilmicS { get; set; }
    public static ConfigEntry<Vector3> InterchangeFilmic { get; set; }
    public static ConfigEntry<Vector3> InterchangeFilmicS { get; set; }
    public static ConfigEntry<Vector3> WoodsFilmic { get; set; }
    public static ConfigEntry<Vector3> WoodsFilmicS { get; set; }
    public static ConfigEntry<Vector3> ReserveFilmic { get; set; }
    public static ConfigEntry<Vector3> ReserveFilmicS { get; set; }
    public static ConfigEntry<Vector3> ShorelineFilmic { get; set; }
    public static ConfigEntry<Vector3> ShorelineFilmicS { get; set; }
    public static ConfigEntry<Vector3> HideoutFilmic { get; set; }
    public static ConfigEntry<Vector3> HideoutFilmicS { get; set; }

    public static ConfigEntry<Vector4> HideoutSkyColor { get; set; }

    public static ConfigEntry<Vector4> LightColorIndex0 { get; set; }
    public static ConfigEntry<Vector4> LightColorIndex1 { get; set; }
    public static ConfigEntry<Vector4> LightColorIndex2 { get; set; }
    public static ConfigEntry<Vector4> LightColorIndex3 { get; set; }
    public static ConfigEntry<Vector4> LightColorIndex4 { get; set; }
    public static ConfigEntry<Vector4> LightColorIndex5 { get; set; }

#if SPT_4_1
    public static ConfigEntry<int> MotionBlurSampleCount { get; set; }
    public static ConfigEntry<bool> UseBSGLUT { get; set; }

    private const string DepthOfFieldDescription = "High-Quality Color needs to be Enabled on Graphics Settings";

    private PatchManager _patchManager;

    public void Awake()
    {
        _patchManager = new(this, true);
        _patchManager.EnablePatches();

        StartCoroutine(CreateGraphicsHookAfterInit());
    }

    private IEnumerator CreateGraphicsHookAfterInit()
    {
        yield return null;

        CreateGraphicsHook();
    }

    private static void CreateGraphicsHook()
    {
        var graphics = new GameObject("AmandsGraphics");
        graphics.transform.SetParent(null);
        DontDestroyOnLoad(graphics);
        AmandsGraphicsClass = graphics.AddComponent<AmandsGraphicsClass>();
    }

    public void Start()
    {
        BindSettings();
    }
#else
    public static ConfigEntry<float> LabsDarkHBAOIntensity { get; set; }
    public static ConfigEntry<float> LabsDarkHBAOSaturation { get; set; }
    public static ConfigEntry<float> LabsDarkHBAOAlbedoMultiplier { get; set; }
    public static ConfigEntry<float> TerminalMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> IcebreakerMysticalGlowIntensity { get; set; }
    public static ConfigEntry<float> TerminalFogLevel { get; set; }
    public static ConfigEntry<float> IcebreakerFogLevel { get; set; }
    public static ConfigEntry<float> IcebreakerNightLight { get; set; }
    public static ConfigEntry<ETonemap> LabsDarkTonemap { get; set; }
    public static ConfigEntry<ETonemap> TerminalTonemap { get; set; }
    public static ConfigEntry<ETonemap> IcebreakerTonemap { get; set; }
    public static ConfigEntry<Vector3> LabsDarkACES { get; set; }
    public static ConfigEntry<Vector3> LabsDarkACESS { get; set; }
    public static ConfigEntry<Vector3> TerminalACES { get; set; }
    public static ConfigEntry<Vector3> TerminalACESS { get; set; }
    public static ConfigEntry<Vector3> IcebreakerACES { get; set; }
    public static ConfigEntry<Vector3> IcebreakerACESS { get; set; }
    public static ConfigEntry<Vector3> LabsDarkFilmic { get; set; }
    public static ConfigEntry<Vector3> LabsDarkFilmicS { get; set; }
    public static ConfigEntry<Vector3> TerminalFilmic { get; set; }
    public static ConfigEntry<Vector3> TerminalFilmicS { get; set; }
    public static ConfigEntry<Vector3> IcebreakerFilmic { get; set; }
    public static ConfigEntry<Vector3> IcebreakerFilmicS { get; set; }

    private const string DepthOfFieldDescription = "";

    internal static ManualLogSource Logger { get; private set; }

    public override void Load()
    {
        Logger = Log;
        BindSettings();
        MapSettings.Load();

        ClassInjector.RegisterTypeInIl2Cpp<AmandsToggleText>();
        AmandsGraphicsClass = AddComponent<AmandsGraphicsClass>();
        Config.SettingChanged += (_, _) => AmandsGraphicsClass.SettingsUpdated();

        new PatchManager(this, true).EnablePatches();
    }
#endif

    private void BindSettings()
    {
        string AmandsCinematic = "AmandsGraphics Cinematic";
        string AmandsExperimental = "AmandsGraphics Experimental";
        string AmandsFeatures = "AmandsGraphics Features";

        GraphicsToggle = Config.Bind(AmandsFeatures, "GraphicsToggle", new KeyboardShortcut(KeyCode.Insert), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 610 }));
        DebugMode = Config.Bind(AmandsFeatures, "DebugMode", EDebugMode.HBAO, new ConfigDescription("Shift + Insert will toggle only the selected DebugMode feature", null, new ConfigurationManagerAttributes { Order = 600 }));

        MotionBlur = Config.Bind(AmandsCinematic, "MotionBlur", EEnabledFeature.Off, new ConfigDescription("Motion Blur needs anti-aliasing set to TAA to work as intended", null, new ConfigurationManagerAttributes { Order = 670 }));
#if SPT_4_1
        MotionBlurSampleCount = Config.Bind(AmandsCinematic, "MotionBlur SampleCount", 10, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 660, IsAdvanced = true }));
#endif
        MotionBlurShutterAngle = Config.Bind(AmandsCinematic, "MotionBlur ShutterAngle", 270f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 650, IsAdvanced = true }));

        HBAO = Config.Bind(AmandsCinematic, "HBAO", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 640 }));
        HBAOIntensity = Config.Bind(AmandsCinematic, "HBAO Intensity", 1.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 630, IsAdvanced = true }));
        HBAOSaturation = Config.Bind(AmandsCinematic, "HBAO Saturation", 1.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 620, IsAdvanced = true }));
        HBAOAlbedoMultiplier = Config.Bind(AmandsCinematic, "HBAO Albedo Multiplier", 2f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 610, IsAdvanced = true }));

        SurroundDepthOfField = Config.Bind(AmandsCinematic, "SurroundDepthOfField", EDepthOfField.Off, new ConfigDescription(DepthOfFieldDescription, null, new ConfigurationManagerAttributes { Order = 600 }));
        SurroundDOFOpticZoom = Config.Bind(AmandsCinematic, "SurroundDOF OpticZoom", 2f, new ConfigDescription("DepthOfField will be enabled if the zoom is greater than or equal to this value", new AcceptableValueRange<float>(1f, 25f), new ConfigurationManagerAttributes { Order = 590, IsAdvanced = true }));
        SurroundDOFAperture = Config.Bind(AmandsCinematic, "SurroundDOF Aperture", 5.6f, new ConfigDescription("The smaller the value is, the shallower the depth of field is", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 580, IsAdvanced = true }));
        SurroundDOFSpeed = Config.Bind(AmandsCinematic, "SurroundDOF Speed", 16f, new ConfigDescription("Animation speed", new AcceptableValueRange<float>(0.1f, 32f), new ConfigurationManagerAttributes { Order = 570, IsAdvanced = true }));
        SurroundDOFFocalLength = Config.Bind(AmandsCinematic, "SurroundDOF FocalLength", 25f, new ConfigDescription("The larger the value is, the shallower the depth of field is", new AcceptableValueRange<float>(0f, 100f), new ConfigurationManagerAttributes { Order = 560, IsAdvanced = true }));
        SurroundDOFFocalLengthOff = Config.Bind(AmandsCinematic, "SurroundDOF FocalLength Off", 4f, new ConfigDescription("The larger the value is, the shallower the depth of field is. Used by animation to determinate what's considered off", new AcceptableValueRange<float>(0f, 100f), new ConfigurationManagerAttributes { Order = 550, IsAdvanced = true }));
        DOFKernelSize = Config.Bind(AmandsCinematic, "DOF KernelSize", KernelSize.Medium, new ConfigDescription("This setting determines the maximum radius of bokeh", null, new ConfigurationManagerAttributes { Order = 540, IsAdvanced = true }));

        UIDepthOfField = Config.Bind(AmandsCinematic, "UIDepthOfField", EUIDepthOfField.Off, new ConfigDescription(DepthOfFieldDescription, null, new ConfigurationManagerAttributes { Order = 390 }));
        UIDOFDistance = Config.Bind(AmandsCinematic, "UIDOF Distance", 0.2f, new ConfigDescription("Focus point distance", new AcceptableValueRange<float>(0.01f, 1f), new ConfigurationManagerAttributes { Order = 380, IsAdvanced = true }));
        UIDOFAperture = Config.Bind(AmandsCinematic, "UIDOF Aperture", 5.6f, new ConfigDescription("The smaller the value is, the shallower the depth of field is", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 370, IsAdvanced = true }));
        UIDOFSpeed = Config.Bind(AmandsCinematic, "UIDOF Speed", 4f, new ConfigDescription("Animation speed", new AcceptableValueRange<float>(0.1f, 32f), new ConfigurationManagerAttributes { Order = 360, IsAdvanced = true }));
        UIDOFFocalLength = Config.Bind(AmandsCinematic, "UIDOF FocalLength", 25f, new ConfigDescription("The larger the value is, the shallower the depth of field is", new AcceptableValueRange<float>(0f, 100f), new ConfigurationManagerAttributes { Order = 350, IsAdvanced = true }));

        WeaponDepthOfField = Config.Bind(AmandsCinematic, "WeaponDepthOfField", EWeaponDepthOfField.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 340 }));
        WeaponDOFSpeed = Config.Bind(AmandsCinematic, "WeaponDOF Speed", 6.0f, new ConfigDescription("Animation speed", new AcceptableValueRange<float>(0.1f, 32f), new ConfigurationManagerAttributes { Order = 330, IsAdvanced = true }));
        WeaponDOFWeaponMaxBlurSize = Config.Bind(AmandsCinematic, "WeaponDOF Weapon Blur", 2f, new ConfigDescription("Max Blur Size", new AcceptableValueRange<float>(0.01f, 10f), new ConfigurationManagerAttributes { Order = 320, IsAdvanced = true }));
        WeaponDOFIronSightMaxBlurSize = Config.Bind(AmandsCinematic, "WeaponDOF IronSight Blur", 3f, new ConfigDescription("Max Blur Size when aiming with iron sights", new AcceptableValueRange<float>(0.01f, 10f), new ConfigurationManagerAttributes { Order = 310, IsAdvanced = true }));
        WeaponDOFSightMaxBlurSize = Config.Bind(AmandsCinematic, "WeaponDOF Sight Blur", 4f, new ConfigDescription("Max Blur Size when aiming with sights", new AcceptableValueRange<float>(0.01f, 10f), new ConfigurationManagerAttributes { Order = 300, IsAdvanced = true }));
        WeaponDOFNVGMaxBlurSize = Config.Bind(AmandsCinematic, "WeaponDOF NVG Blur", 4f, new ConfigDescription("Max Blur Size when aiming with sights", new AcceptableValueRange<float>(0.01f, 10f), new ConfigurationManagerAttributes { Order = 298, IsAdvanced = true }));
        WeaponDOFWeaponFocalLength = Config.Bind(AmandsCinematic, "WeaponDOF Weapon FocalLength", 25f, new ConfigDescription("", new AcceptableValueRange<float>(0.01f, 100f), new ConfigurationManagerAttributes { Order = 290, IsAdvanced = true }));
        WeaponDOFIronSightFocalLength = Config.Bind(AmandsCinematic, "WeaponDOF IronSight FocalLength", 30f, new ConfigDescription("", new AcceptableValueRange<float>(0.01f, 100f), new ConfigurationManagerAttributes { Order = 280, IsAdvanced = true }));
        WeaponDOFSightFocalLength = Config.Bind(AmandsCinematic, "WeaponDOF Sight FocalLength", 90f, new ConfigDescription("", new AcceptableValueRange<float>(0.01f, 100f), new ConfigurationManagerAttributes { Order = 270, IsAdvanced = true }));
        WeaponDOFNVGFocalLength = Config.Bind(AmandsCinematic, "WeaponDOF NVG FocalLength", 100f, new ConfigDescription("", new AcceptableValueRange<float>(0.01f, 100f), new ConfigurationManagerAttributes { Order = 268, IsAdvanced = true }));
        WeaponDOFAperture = Config.Bind(AmandsCinematic, "WeaponDOF Aperture", 0.25f, new ConfigDescription("", new AcceptableValueRange<float>(0.01f, 2f), new ConfigurationManagerAttributes { Order = 260, IsAdvanced = true }));
        WeaponDOFBlurSampleCount = Config.Bind(AmandsCinematic, "WeaponDOF BlurSampleCount", EBlurSampleCount.High, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 250, IsAdvanced = true }));

        OpticDepthOfField = Config.Bind(AmandsCinematic, "OpticDepthOfField", EDepthOfField.Off, new ConfigDescription(DepthOfFieldDescription, null, new ConfigurationManagerAttributes { Order = 240 }));
        OpticDOFOpticZoom = Config.Bind(AmandsCinematic, "OpticDOF OpticZoom", 2f, new ConfigDescription("OpticDepthOfField will be enabled if the zoom is greater than or equal to this value", new AcceptableValueRange<float>(1f, 25f), new ConfigurationManagerAttributes { Order = 230, IsAdvanced = true }));
        OpticDOFAperture1x = Config.Bind(AmandsCinematic, "OpticDOF Aperture 1x", 64f, new ConfigDescription("The smaller the value is, the shallower the depth of field is at 1x zoom", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 220, IsAdvanced = true }));
        OpticDOFAperture2x = Config.Bind(AmandsCinematic, "OpticDOF Aperture 2x", 32f, new ConfigDescription("The smaller the value is, the shallower the depth of field is at 2x zoom", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 210, IsAdvanced = true }));
        OpticDOFAperture4x = Config.Bind(AmandsCinematic, "OpticDOF Aperture 4x", 8f, new ConfigDescription("The smaller the value is, the shallower the depth of field is at 4x zoom", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 200, IsAdvanced = true }));
        OpticDOFAperture6x = Config.Bind(AmandsCinematic, "OpticDOF Aperture 6x", 5.6f, new ConfigDescription("The smaller the value is, the shallower the depth of field is at 6x zoom and above", new AcceptableValueRange<float>(0.01f, 128f), new ConfigurationManagerAttributes { Order = 190, IsAdvanced = true }));
        OpticDOFSpeed = Config.Bind(AmandsCinematic, "OpticDOF Speed", 4f, new ConfigDescription("Animation speed", new AcceptableValueRange<float>(0.1f, 32f), new ConfigurationManagerAttributes { Order = 180, IsAdvanced = true }));
        OpticDOFFocalLengthMode = Config.Bind(AmandsCinematic, "OpticDOF FocalLength Mode", EOpticDOFFocalLengthMode.Math, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 170, IsAdvanced = true }));
        OpticDOFFocalLength = Config.Bind(AmandsCinematic, "OpticDOF FocalLength", 100f, new ConfigDescription("", new AcceptableValueRange<float>(1f, 500f), new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true }));
        OpticDOFKernelSize = Config.Bind(AmandsCinematic, "OpticDOF KernelSize", KernelSize.Medium, new ConfigDescription("This setting determines the maximum radius of bokeh", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        OpticDOFRaycastQuality = Config.Bind(AmandsCinematic, "OpticDOF Raycast Quality", ERaycastQuality.High, new ConfigDescription("Low: Simple LowPoly Raycast\n High: HighPoly Raycast and Target Detection\n Foliage: 2 Raycasts Targets have priority behind foliage", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        OpticDOFDistanceSpeed = Config.Bind(AmandsCinematic, "OpticDOF Distance Speed", 15f, new ConfigDescription("Distance animation speed", new AcceptableValueRange<float>(0.1f, 25f), new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        OpticDOFRaycastDistance = Config.Bind(AmandsCinematic, "OpticDOF Raycast Distance", 1000f, new ConfigDescription("The max distance the ray should check for collisions", new AcceptableValueRange<float>(10f, 10000f), new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        OpticDOFTargetDistance = Config.Bind(AmandsCinematic, "OpticDOF Target Distance", 50.0f, new ConfigDescription("Aiming distance window on spotted target in cm", new AcceptableValueRange<float>(0.0f, 200f), new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));

        Flashlight = Config.Bind(AmandsExperimental, "Flashlight", EEnabledFeature.On, new ConfigDescription("EXPERIMENTAL", null, new ConfigurationManagerAttributes { Order = 170 }));
        FlashlightRange = Config.Bind(AmandsExperimental, "Flashlight Range", 2f, new ConfigDescription("Flashlights range multiplier", new AcceptableValueRange<float>(0.5f, 4f), new ConfigurationManagerAttributes { Order = 160 }));
        FlashlightExtinctionCoef = Config.Bind(AmandsExperimental, "Flashlight ExtinctionCoef", 0.2f, new ConfigDescription("Volumetric extinction coefficient", new AcceptableValueRange<float>(0.001f, 1f), new ConfigurationManagerAttributes { Order = 150 }));

        NVG = Config.Bind(AmandsExperimental, "NVG", EEnabledFeature.On, new ConfigDescription("EXPERIMENTAL", null, new ConfigurationManagerAttributes { Order = 150 }));
        NVGTonemap = Config.Bind(AmandsExperimental, "NVG Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 142, IsAdvanced = true }));
        NVGAmbientContrast = Config.Bind(AmandsExperimental, "NVG AmbientContrast", 1f, new ConfigDescription("", new AcceptableValueRange<float>(1f, 1.5f), new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        NVGNoiseIntensity = Config.Bind(AmandsExperimental, "NVG Noise Intensity", 0.8f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { Order = 130 }));
        NVGOriginalColor = Config.Bind(AmandsExperimental, "NVG Original Color", false, new ConfigDescription("Enables back all default color filters", null, new ConfigurationManagerAttributes { Order = 120 }));
        NVGOriginalSkyColor = Config.Bind(AmandsExperimental, "NVG Original Sky Color", 0.1f, new ConfigDescription("Enables back the default sky color for NVG", new AcceptableValueRange<float>(0.001f, 1f), new ConfigurationManagerAttributes { Order = 110 }));
        NVGMoonLightIntensity = Config.Bind(AmandsExperimental, "NVG Moon LightIntensity", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0.5f, 2f), new ConfigurationManagerAttributes { Order = 90 }));

        NightAmbientLight = Config.Bind(AmandsExperimental, "Night AmbientLight", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 80 }));
        NightAmbientContrast = Config.Bind(AmandsExperimental, "Night AmbientAmbientContrast", 1.1f, new ConfigDescription("", new AcceptableValueRange<float>(1.1f, 1.15f), new ConfigurationManagerAttributes { Order = 70, IsAdvanced = true }));
        MysticalGlow = Config.Bind(AmandsExperimental, "MysticalGlow", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 60 }));
        MysticalGlowIntensity = Config.Bind(AmandsExperimental, "MysticalGlow Intensity", 0.05f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 0.1f), new ConfigurationManagerAttributes { Order = 50, IsAdvanced = true }));

        HealthEffectHit = Config.Bind(AmandsExperimental, "HealthEffect Hit", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 40 }));
        HitCAIntensity = Config.Bind(AmandsExperimental, "ChromaticAberration", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 30 }));
        HitCASpeed = Config.Bind(AmandsExperimental, "ChromaticAberration Speed", 1.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 20, IsAdvanced = true }));
        HitCAPower = Config.Bind(AmandsExperimental, "ChromaticAberration Power", 100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 10, IsAdvanced = true }));

        HealthEffectPainkiller = Config.Bind(AmandsExperimental, "HealthEffect Painkiller", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 8 }));
        PainkillerSaturation = Config.Bind(AmandsExperimental, "Painkiller Saturation", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 6 }));
        HealthEffectPain = Config.Bind(AmandsExperimental, "HealthEffect Pain", EEnabledFeature.Off, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 4 }));
        SunMeshBrightness = Config.Bind(AmandsExperimental, "SunMeshBrightness", 2.0f, new ConfigDescription("", new AcceptableValueRange<float>(0.25f, 3.0f), new ConfigurationManagerAttributes { Order = 2 }));
        SkyBrightness = Config.Bind(AmandsExperimental, "SkyBrightness", 1.0f, new ConfigDescription("", new AcceptableValueRange<float>(0.1f, 2.0f), new ConfigurationManagerAttributes { Order = 1 }));

        Brightness = Config.Bind(AmandsFeatures, "Brightness", 0.5f, new ConfigDescription("EXPERIMENTAL", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = 340 }));
        Tonemap = Config.Bind(AmandsFeatures, "Tonemap", EGlobalTonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 330 }));
#if SPT_4_1
        UseBSGLUT = Config.Bind(AmandsFeatures, "Use BSG LUT", false, new ConfigDescription("Enabling this will revert the mod changes", null, new ConfigurationManagerAttributes { Order = 320, IsAdvanced = true }));
#endif
        BloomIntensity = Config.Bind(AmandsFeatures, "Bloom Intensity", 0.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 310 }));
        UseBSGCC_Vintage = Config.Bind(AmandsFeatures, "Use BSG CC_Vintage", false, new ConfigDescription("Enabling this will revert the mod changes", null, new ConfigurationManagerAttributes { Order = 300, IsAdvanced = true }));
        UseBSGCC_Sharpen = Config.Bind(AmandsFeatures, "Use BSG CC_Sharpen", false, new ConfigDescription("Enabling this will revert the mod changes", null, new ConfigurationManagerAttributes { Order = 290, IsAdvanced = true }));
        UseBSGGlobalFog = Config.Bind(AmandsFeatures, "Use BSG GlobalFog", false, new ConfigDescription("Enabling this will revert the mod changes", null, new ConfigurationManagerAttributes { Order = 260, IsAdvanced = true }));
        UseBSGColorCorrectionCurves = Config.Bind(AmandsFeatures, "Use BSG ColorCorrection", false, new ConfigDescription("Enabling this will revert the mod changes", null, new ConfigurationManagerAttributes { Order = 250, IsAdvanced = true }));
        LightsUseLinearIntensity = Config.Bind(AmandsFeatures, "LightsUseLinearIntensity", false, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 240 }));
        SunColor = Config.Bind(AmandsFeatures, "SunColor", true, new ConfigDescription("Use the mod's sunlight color gradient. Off restores the game's gradient; tonemapping and other lighting settings remain independent.", null, new ConfigurationManagerAttributes { Order = 230 }));
        SkyColor = Config.Bind(AmandsFeatures, "SkyColor", true, new ConfigDescription("Use the hideout ambient color and outdoor MysticalGlow color. Outdoor changes require MysticalGlow to be On. Off restores the game's ambient colors; it does not disable tonemapping or fog changes.", null, new ConfigurationManagerAttributes { Order = 220 }));

        GroundZeroFogLevel = Config.Bind("GroundZero", "Fog Level", -250.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 210 }));
        GroundZeroTonemap = Config.Bind("GroundZero", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 209 }));
        GroundZeroACES = Config.Bind("GroundZero", "ACES", new Vector3(25, 0.2f, 25), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 208, IsAdvanced = true }));
        GroundZeroACESS = Config.Bind("GroundZero", "ACESS", new Vector3(0, 1.1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 200, IsAdvanced = true }));
        GroundZeroFilmic = Config.Bind("GroundZero", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 190, IsAdvanced = true }));
        GroundZeroFilmicS = Config.Bind("GroundZero", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 180, IsAdvanced = true }));
        GroundZeroMysticalGlowIntensity = Config.Bind("GroundZero", "MysticalGlow Intensity", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 170, IsAdvanced = true }));

        StreetsFogLevel = Config.Bind("Streets", "Fog Level", -250.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        StreetsTonemap = Config.Bind("Streets", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        StreetsACES = Config.Bind("Streets", "ACES", new Vector3(25, 0.2f, 25), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        StreetsACESS = Config.Bind("Streets", "ACESS", new Vector3(0, 1.1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        StreetsFilmic = Config.Bind("Streets", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        StreetsFilmicS = Config.Bind("Streets", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        StreetsMysticalGlowIntensity = Config.Bind("Streets", "MysticalGlow Intensity", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        LabsTonemap = Config.Bind("Labs", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        LabsACES = Config.Bind("Labs", "ACES", new Vector3(20, 0.4f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        LabsACESS = Config.Bind("Labs", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        LabsFilmic = Config.Bind("Labs", "Filmic", new Vector3(8f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        LabsFilmicS = Config.Bind("Labs", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        LabsHBAOIntensity = Config.Bind("Labs", "HBAO Intensity", 0.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));
        LabsHBAOSaturation = Config.Bind("Labs", "HBAO Saturation", 1.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 90, IsAdvanced = true }));
        LabsHBAOAlbedoMultiplier = Config.Bind("Labs", "HBAO Albedo Multiplier", 2f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 80, IsAdvanced = true }));

#if SPT_5_0
        LabsDarkTonemap = Config.Bind("LabsDark", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        LabsDarkACES = Config.Bind("LabsDark", "ACES", new Vector3(60, 6f, 60), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        LabsDarkACESS = Config.Bind("LabsDark", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        LabsDarkFilmic = Config.Bind("LabsDark", "Filmic", new Vector3(8f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        LabsDarkFilmicS = Config.Bind("LabsDark", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        LabsDarkHBAOIntensity = Config.Bind("LabsDark", "HBAO Intensity", 0.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));
        LabsDarkHBAOSaturation = Config.Bind("LabsDark", "HBAO Saturation", 1.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 90, IsAdvanced = true }));
        LabsDarkHBAOAlbedoMultiplier = Config.Bind("LabsDark", "HBAO Albedo Multiplier", 2f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 80, IsAdvanced = true }));
#endif

        CustomsFogLevel = Config.Bind("Customs", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        CustomsTonemap = Config.Bind("Customs", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        CustomsACES = Config.Bind("Customs", "ACES", new Vector3(20, 0.2f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        CustomsACESS = Config.Bind("Customs", "ACESS", new Vector3(0, 1, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        CustomsFilmic = Config.Bind("Customs", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        CustomsFilmicS = Config.Bind("Customs", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        CustomsMysticalGlowIntensity = Config.Bind("Customs", "MysticalGlow Intensity", 1.0f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        FactoryTonemap = Config.Bind("Factory", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 170 }));
        FactoryACES = Config.Bind("Factory", "ACES", new Vector3(25f, 0.6f, 25f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true }));
        FactoryACESS = Config.Bind("Factory", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        FactoryFilmic = Config.Bind("Factory", "Filmic", new Vector3(5f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        FactoryFilmicS = Config.Bind("Factory", "FilmicS", new Vector3(0, 0.3f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));

        FactoryNightTonemap = Config.Bind("FactoryNight", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 170 }));
        FactoryNightACES = Config.Bind("FactoryNight", "ACES", new Vector3(25f, 0.6f, 25f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true }));
        FactoryNightACESS = Config.Bind("FactoryNight", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        FactoryNightFilmic = Config.Bind("FactoryNight", "Filmic", new Vector3(5f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        FactoryNightFilmicS = Config.Bind("FactoryNight", "FilmicS", new Vector3(0, 0.26f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));

        LighthouseFogLevel = Config.Bind("Lighthouse", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        LighthouseTonemap = Config.Bind("Lighthouse", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        LighthouseACES = Config.Bind("Lighthouse", "ACES", new Vector3(20, 0.2f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        LighthouseACESS = Config.Bind("Lighthouse", "ACESS", new Vector3(0, 1, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        LighthouseFilmic = Config.Bind("Lighthouse", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        LighthouseFilmicS = Config.Bind("Lighthouse", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        LighthouseMysticalGlowIntensity = Config.Bind("Lighthouse", "MysticalGlow Intensity", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        InterchangeNightAmbientContrast = Config.Bind("Interchange", "Night AmbientAmbientContrast", 1.14f, new ConfigDescription("", new AcceptableValueRange<float>(1.1f, 1.15f), new ConfigurationManagerAttributes { Order = 170 }));
        InterchangeFogLevel = Config.Bind("Interchange", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        InterchangeNVGNoiseIntensity = Config.Bind("Interchange", "NVG Noise Intensity", 0.25f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = 158 }));
        InterchangeNVGAmbientContrast = Config.Bind("Interchange", "NVG AmbientContrast", 1.1f, new ConfigDescription("", new AcceptableValueRange<float>(1f, 1.5f), new ConfigurationManagerAttributes { Order = 156 }));
        InterchangeNVGOriginalSkyColor = Config.Bind("Interchange", "NVG Original Sky Color", 0.7f, new ConfigDescription("Enables back the default sky color for NVG", new AcceptableValueRange<float>(0.001f, 1f), new ConfigurationManagerAttributes { Order = 154, IsAdvanced = true }));
        InterchangeTonemap = Config.Bind("Interchange", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        InterchangeACES = Config.Bind("Interchange", "ACES", new Vector3(20, 0.2f, 18), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        InterchangeACESS = Config.Bind("Interchange", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        InterchangeFilmic = Config.Bind("Interchange", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        InterchangeFilmicS = Config.Bind("Interchange", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        InterchangeMysticalGlowIntensity = Config.Bind("Interchange", "MysticalGlow Intensity", 0.45f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        WoodsFogLevel = Config.Bind("Woods", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        WoodsTonemap = Config.Bind("Woods", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        WoodsACES = Config.Bind("Woods", "ACES", new Vector3(20, 0.2f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        WoodsACESS = Config.Bind("Woods", "ACESS", new Vector3(0, 1, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        WoodsFilmic = Config.Bind("Woods", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        WoodsFilmicS = Config.Bind("Woods", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        WoodsMysticalGlowIntensity = Config.Bind("Woods", "MysticalGlow Intensity", 1.25f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        ReserveFogLevel = Config.Bind("Reserve", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        ReserveTonemap = Config.Bind("Reserve", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        ReserveACES = Config.Bind("Reserve", "ACES", new Vector3(20, 0.2f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        ReserveACESS = Config.Bind("Reserve", "ACESS", new Vector3(0, 0.85f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        ReserveFilmic = Config.Bind("Reserve", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        ReserveFilmicS = Config.Bind("Reserve", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        ReserveMysticalGlowIntensity = Config.Bind("Reserve", "MysticalGlow Intensity", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        ShorelineFogLevel = Config.Bind("Shoreline", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        ShorelineTonemap = Config.Bind("Shoreline", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        ShorelineACES = Config.Bind("Shoreline", "ACES", new Vector3(20, 0.2f, 20), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        ShorelineACESS = Config.Bind("Shoreline", "ACESS", new Vector3(0, 1, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        ShorelineFilmic = Config.Bind("Shoreline", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        ShorelineFilmicS = Config.Bind("Shoreline", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        ShorelineMysticalGlowIntensity = Config.Bind("Shoreline", "MysticalGlow Intensity", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        LabyrinthTonemap = Config.Bind("Labyrinth", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        LabyrinthACES = Config.Bind("Labyrinth", "ACES", new Vector3(35, 2f, 35), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        LabyrinthACESS = Config.Bind("Labyrinth", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        LabyrinthFilmic = Config.Bind("Labyrinth", "Filmic", new Vector3(8f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        LabyrinthFilmicS = Config.Bind("Labyrinth", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        LabyrinthFogLevel = Config.Bind("Labyrinth", "Fog Level", 0f, new ConfigDescription("Offset from Labyrinth's original fog height. Zero preserves the original fog.", null, new ConfigurationManagerAttributes { Order = 110 }));
        LabyrinthHBAOIntensity = Config.Bind("Labyrinth", "HBAO Intensity", 0.5f, new ConfigDescription("Used when the HBAO feature is On.", null, new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));
        LabyrinthHBAOSaturation = Config.Bind("Labyrinth", "HBAO Saturation", 1.5f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 90, IsAdvanced = true }));
        LabyrinthHBAOAlbedoMultiplier = Config.Bind("Labyrinth", "HBAO Albedo Multiplier", 2f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 80, IsAdvanced = true }));

#if SPT_5_0
        TerminalFogLevel = Config.Bind("Terminal", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        TerminalTonemap = Config.Bind("Terminal", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        TerminalACES = Config.Bind("Terminal", "ACES", new Vector3(25, 1f, 25), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        TerminalACESS = Config.Bind("Terminal", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        TerminalFilmic = Config.Bind("Terminal", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        TerminalFilmicS = Config.Bind("Terminal", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        TerminalMysticalGlowIntensity = Config.Bind("Terminal", "MysticalGlow Intensity", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));

        IcebreakerFogLevel = Config.Bind("Icebreaker", "Fog Level", -100.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        IcebreakerNightLight = Config.Bind("Icebreaker", "Night Light", 0.3f, new ConfigDescription("Strength of the light from the night sky, which also lights the fog", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { Order = 155 }));
        IcebreakerTonemap = Config.Bind("Icebreaker", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150 }));
        IcebreakerACES = Config.Bind("Icebreaker", "ACES", new Vector3(35, 2f, 35), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        IcebreakerACESS = Config.Bind("Icebreaker", "ACESS", new Vector3(0, 1f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        IcebreakerFilmic = Config.Bind("Icebreaker", "Filmic", new Vector3(10f, 2f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        IcebreakerFilmicS = Config.Bind("Icebreaker", "FilmicS", new Vector3(0, 0.4f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
        IcebreakerMysticalGlowIntensity = Config.Bind("Icebreaker", "MysticalGlow Intensity", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0.0f, 2.0f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true }));
#endif

        HideoutTonemap = Config.Bind("Hideout", "Tonemap", ETonemap.ACES, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160 }));
        HideoutACES = Config.Bind("Hideout", "ACES", new Vector3(8, -0.1f, 8), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        HideoutACESS = Config.Bind("Hideout", "ACESS", new Vector3(0, 0.85f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
        HideoutFilmic = Config.Bind("Hideout", "Filmic", new Vector3(4f, 2.1f, 1.75f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        HideoutFilmicS = Config.Bind("Hideout", "FilmicS", new Vector3(0, 0.65f, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        HideoutSkyColor = Config.Bind("Hideout", "SkyColor", new Vector4(0.6f, 0.6f, 0.6f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));

#if SPT_4_1
        LightColorIndex0 = Config.Bind("AmandsGraphics LightColor", "Index0", new Vector4(232.0f, 240.0f, 255.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true }));
        LightColorIndex1 = Config.Bind("AmandsGraphics LightColor", "Index1", new Vector4(0, 0, 0), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        LightColorIndex2 = Config.Bind("AmandsGraphics LightColor", "Index2", new Vector4(1.0f, 0.457f, 0.322f, 1.0f), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
#else
        LightColorIndex0 = Config.Bind("AmandsGraphics LightColor", "Index0", new Vector4(55.0f, 57.0f, 64.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true }));
        LightColorIndex1 = Config.Bind("AmandsGraphics LightColor", "Index1", new Vector4(13.0f, 13.0f, 13.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true }));
        LightColorIndex2 = Config.Bind("AmandsGraphics LightColor", "Index2", new Vector4(70.0f, 33.0f, 21.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true }));
#endif
        LightColorIndex3 = Config.Bind("AmandsGraphics LightColor", "Index3", new Vector4(219.0f, 191.0f, 160.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true }));
        LightColorIndex4 = Config.Bind("AmandsGraphics LightColor", "Index4", new Vector4(255.0f, 238.0f, 196.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true }));
        LightColorIndex5 = Config.Bind("AmandsGraphics LightColor", "Index5", new Vector4(150.0f, 143.0f, 122.0f) / 255.0f, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true }));
    }
}
