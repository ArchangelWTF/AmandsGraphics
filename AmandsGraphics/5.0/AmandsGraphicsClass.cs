using AmandsGraphics.Enums;
using EFT;
using EFT.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.HbaoStructure;
using RenderStackStructure.ImageEffects.BloomStructure;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using RenderStackStructure.ImageEffects.VintageStructure;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace AmandsGraphics;

using VolumetricLight = RenderStackStructure.VolumetricsStructure.VolumetricLight;

public partial class AmandsGraphicsClass(IntPtr pointer) : MonoBehaviour(pointer)
{
    public static Player Player;
    public static string scene;
    public static bool NVG;
    public static readonly Dictionary<Light, float> registeredLights = [];
    public static readonly Dictionary<VolumetricLight, float> registeredVolumetricLights = [];

    private static MapSettings _map;
    private static LevelSettings _levelSettings;
    private static Tonemapping _tonemapping;
    private static Bloom _bloom;
    private static Vintage _vintage;
    private static Desaturate _desaturate;
    private static ColorCorrection _colorCorrection;
    private static MotionBlur _motionBlur;
    private static HbaoFeature _hbao;
    private static HbaoRenderer _hbaoRenderer;
    private static PbrSky _sky;
    private static PbrSkyProfile _skyProfile;

    private static TonemapType _defaultTonemapType;
    private static Vector3 _defaultToneValues;
    private static Vector3 _defaultSecondaryToneValues;
    private static float _defaultBloomIntensity;
    private static bool _defaultVintage;
    private static bool _defaultColorCorrection;
    private static DesaturateSettings _defaultDesaturate;
    private static float _defaultHbaoIntensity;
    private static ColorBleedingSettings _defaultColorBleeding;
    private static bool _defaultLightsUseLinearIntensity;
    private static float _defaultZeroLevel;
    private static Color _defaultSkyColor;
    private static Color _defaultEquatorColor;
    private static Color _defaultGroundColor;
    private static Color _defaultNightVisionSkyColor;
    private static Color _defaultNightVisionEquatorColor;
    private static Color _defaultNightVisionGroundColor;
    private static AnimationCurve _defaultAmbientContrast;
    private static Gradient _defaultLightColor;
    private static float _defaultScatteringBrightness;
    private static float _defaultNightLightIntensity;
    private static float _defaultSunMeshBrightness;
    private static float _defaultMoonMeshBrightness;
    private static float _defaultMoonMeshContrast;

    private static AnimationCurve _ambientContrast;
    private static Gradient _lightColor;

    private static GameObject _toggleTextParent;
    private static AmandsToggleText _toggleText;

    private static float? _frameDeltaTime;

    public bool GraphicsMode { get; private set; } = true;

    // Share one Unity time read across Update and LateUpdate, skipping idle frames.
    private static float FrameDeltaTime
    {
        get { return _frameDeltaTime ??= Time.deltaTime; }
    }

    public void Update()
    {
        _frameDeltaTime = null;
        RefreshCamera();
        if (!IsCameraReady)
        {
            return;
        }

        RefreshOpticState();

        if (Input.GetKeyDown(AmandsGraphicsPlugin.GraphicsToggle.Value.MainKey))
        {
            if (!Input.GetKey(KeyCode.LeftShift))
            {
                SetGraphicsMode(!GraphicsMode);
            }
            else if (GraphicsMode)
            {
                ToggleDebugFeature();
            }
        }

        UpdateDepthOfField();
        UpdateHitEffect();
    }

    public void LateUpdate()
    {
        if (!IsCameraReady)
        {
            return;
        }

        RefreshNightVision();
        ApplyWeaponDepthOfField();
        DetectHit();
    }

    public void SetGraphicsMode(bool enabled)
    {
        GraphicsMode = enabled;
        if (enabled)
        {
            UpdateAmandsGraphics();
        }
        else
        {
            ResetGraphics();
            ResetDepthOfField();
            StopHitEffect();
        }

        ShowToggleText();
    }

    public void SettingsUpdated()
    {
        UpdateAmandsGraphics();
    }

    public void UpdateAmandsGraphics()
    {
        if (!IsCameraReady || !GraphicsMode)
        {
            return;
        }

        RemoveDestroyedLights();
        if (AmandsGraphicsPlugin.HealthEffectHit.Value == EEnabledFeature.Off)
        {
            StopHitEffect();
        }

        UpdateDepthOfFieldSettings();
        if (NVG && AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.Off)
        {
            ResetGraphics();
            return;
        }

        UpdateFlashlights();
        GraphicsSettings.lightsUseLinearIntensity = AmandsGraphicsPlugin.LightsUseLinearIntensity.Value;
        SetMotionBlur(AmandsGraphicsPlugin.MotionBlur.Value == EEnabledFeature.On);
        UpdateSky();
        UpdateLevelColors();
        UpdateHBAO();
        UpdateTonemap();
        UpdateColorEffects();
        if (NVG)
        {
            ApplyNightVisionNoise();
        }
    }

    private static void UpdateFlashlights()
    {
        var enabled = AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On;
        foreach (var (light, range) in registeredLights)
        {
            light.range = enabled ? range * AmandsGraphicsPlugin.FlashlightRange.Value : range;
        }

        foreach (var (light, extinction) in registeredVolumetricLights)
        {
            light._extinctionCoef = enabled ? AmandsGraphicsPlugin.FlashlightExtinctionCoef.Value : extinction;
            light.Refresh();
        }
    }

    private static void SetMotionBlur(bool enabled)
    {
        if (_motionBlur == null)
        {
            return;
        }

        var settings = _motionBlur.VolumeValue.Baseline;
        settings.Enabled = enabled;
        settings.Amount = AmandsGraphicsPlugin.MotionBlurShutterAngle.Value / 360f;
        _motionBlur.VolumeValue.Baseline = settings;
    }

    private static void UpdateSky()
    {
        if (_sky == null)
        {
            return;
        }

        AnimationCurve contrast = null;
        if (NVG)
        {
            contrast = CreateCurve(new Keyframe(0f, _map.NVGAmbientContrast.Value));
        }
        else if (AmandsGraphicsPlugin.NightAmbientLight.Value == EEnabledFeature.On)
        {
            contrast = CreateCurve(new Keyframe(-0.2522f, _map.NightAmbientContrast.Value), new Keyframe(-0.1261f, 1.15f));
        }

        Gradient lightColor = null;
        if (AmandsGraphicsPlugin.SunColor.Value)
        {
            var nightLight = NVG || _map.NightLight == null ? 1f : _map.NightLight.Value;
            lightColor = new Gradient();
            lightColor.SetKeys(
                new Il2CppStructArray<GradientColorKey>(
                [
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex0.Value * nightLight, 0.0f),
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex1.Value * nightLight, 0.339f),
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex2.Value, 0.5266652f),
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex3.Value, 0.5535668f),
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex4.Value, 0.6971694f),
                    new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex5.Value, 0.9992523f)
                ]),
                _defaultLightColor.alphaKeys);
        }

        SetSkyCurves(contrast, lightColor);

        var lighting = _sky.Lighting.Baseline;
        lighting.ScatteringBrightness = _defaultScatteringBrightness * AmandsGraphicsPlugin.SkyBrightness.Value;
        lighting.NightLightIntensity = NVG
            ? _defaultNightLightIntensity * AmandsGraphicsPlugin.NVGMoonLightIntensity.Value
            : _defaultNightLightIntensity;
        _sky.Lighting.Baseline = lighting;

        _skyProfile._sun._meshBrightness = AmandsGraphicsPlugin.SunMeshBrightness.Value;
        _skyProfile._moon._meshBrightness = 3f;
        _skyProfile._moon._meshContrast = 0.5f;
    }

    private static AnimationCurve CreateCurve(params Keyframe[] keys)
    {
        return new AnimationCurve(new Il2CppStructArray<Keyframe>(keys));
    }

    private static void SetSkyCurves(AnimationCurve contrast, Gradient lightColor)
    {
        _ambientContrast = contrast;
        _lightColor = lightColor;

        // The property returns a copy, so the changed parameters have to be written back
        var harmonics = _skyProfile._harmonicsParameters;
        harmonics.AmbientContrast = contrast ?? _defaultAmbientContrast;
        harmonics.LightColor = lightColor ?? _defaultLightColor;
        _skyProfile._harmonicsParameters = harmonics;
    }

    private static void UpdateLevelColors()
    {
        RestoreLevelSettings();
        if (_map.FogLevel != null && !AmandsGraphicsPlugin.UseBSGGlobalFog.Value)
        {
            _levelSettings.ZeroLevel = _defaultZeroLevel + _map.FogLevel.Value;
        }

        if (!AmandsGraphicsPlugin.SkyColor.Value)
        {
            return;
        }

        if (scene == MapProfiles.Hideout)
        {
            Color color = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
            _levelSettings.SkyColor = color;
            _levelSettings.EquatorColor = color;
            _levelSettings.GroundColor = color;
            _levelSettings.NightVisionSkyColor = color;
            _levelSettings.NightVisionEquatorColor = color;
            _levelSettings.NightVisionGroundColor = color;
            return;
        }

        if (NVG && scene != MapProfiles.Labyrinth)
        {
            var original = _map.NVGOriginalSkyColor.Value;
            _levelSettings.NightVisionSkyColor = Color.Lerp(Color.black, _defaultNightVisionSkyColor, original);
            _levelSettings.NightVisionEquatorColor = Color.Lerp(Color.black, _defaultNightVisionEquatorColor, original);
            _levelSettings.NightVisionGroundColor = Color.Lerp(Color.black, _defaultNightVisionGroundColor, original);
        }

        if (_map.MysticalGlowIntensity != null && AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
        {
            _levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * _map.MysticalGlowIntensity.Value;
        }
    }

    private static void UpdateHBAO()
    {
        if (AmandsGraphicsPlugin.HBAO.Value == EEnabledFeature.On)
        {
            SetHBAO(_map.HBAOIntensity.Value, _map.HBAOSaturation.Value, _map.HBAOAlbedoMultiplier.Value);
        }
        else
        {
            SetHBAO(_defaultHbaoIntensity, _defaultColorBleeding.saturation, _defaultColorBleeding.albedoMultiplier);
        }
    }

    private static void SetHBAO(float intensity, float saturation, float albedoMultiplier)
    {
        if (_hbao != null)
        {
            var settings = _hbao.VolumeValue.Baseline;
            settings.Intensity = intensity;
            _hbao.VolumeValue.Baseline = settings;
        }

        if (_hbaoRenderer != null)
        {
            var bleeding = _hbaoRenderer.colorBleedingSettings;
            bleeding.saturation = saturation;
            bleeding.albedoMultiplier = albedoMultiplier;
            _hbaoRenderer.colorBleedingSettings = bleeding;
        }
    }

    private static void UpdateTonemap()
    {
        if (NVG)
        {
            ApplyTonemap(AmandsGraphicsPlugin.NVGTonemap.Value);
        }
        else
        {
            ApplyTonemap(AmandsGraphicsPlugin.Tonemap.Value switch
            {
                EGlobalTonemap.ACES => ETonemap.ACES,
                EGlobalTonemap.Filmic => ETonemap.Filmic,
                EGlobalTonemap.PerMap when _map.Tonemap != null => _map.Tonemap.Value,
                _ => ETonemap.Default
            });
        }
    }

    private static void ApplyTonemap(ETonemap tonemap)
    {
        var brightness = AmandsGraphicsPlugin.Brightness.Value - 0.5f;
        if (tonemap == ETonemap.ACES && _map.ACES != null)
        {
            SetTonemap(TonemapType.ACES, _map.ACES.Value + new Vector3(0f, brightness * 4f, 0f), _map.ACESS.Value);
        }
        else if (tonemap == ETonemap.Filmic && _map.Filmic != null)
        {
            SetTonemap(TonemapType.Filmic, _map.Filmic.Value + new Vector3(0f, brightness, 0f), _map.FilmicS.Value);
        }
        else
        {
            SetTonemap(_defaultTonemapType, _defaultToneValues + new Vector3(0f, brightness, 0f), _defaultSecondaryToneValues);
        }
    }

    private static void SetTonemap(TonemapType type, Vector3 values, Vector3 secondaryValues)
    {
        if (_tonemapping == null)
        {
            return;
        }

        _tonemapping._profile._tonemapType = type;
        _tonemapping._profile._secondaryToneValues = secondaryValues;
        _tonemapping.Values = values;
        _tonemapping.ApplyMode();
    }

    private static void UpdateColorEffects()
    {
        SetBloomIntensity(_defaultBloomIntensity * AmandsGraphicsPlugin.BloomIntensity.Value);

        var original = NVG && AmandsGraphicsPlugin.NVGOriginalColor.Value;
        SetVintage(_defaultVintage && (original || AmandsGraphicsPlugin.UseBSGCC_Vintage.Value));
        SetColorCorrection(_defaultColorCorrection && (original || AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.Value));
        SetRampOffsets(original || AmandsGraphicsPlugin.UseBSGCC_Sharpen.Value);
    }

    private static void SetBloomIntensity(float intensity)
    {
        if (_bloom == null)
        {
            return;
        }

        var settings = _bloom.VolumeValue.Baseline;
        settings.Intensity = intensity;
        _bloom.VolumeValue.Baseline = settings;
    }

    private static void SetVintage(bool enabled)
    {
        if (_vintage == null)
        {
            return;
        }

        var settings = _vintage.VolumeValue.Baseline;
        settings.Enabled = enabled;
        _vintage.VolumeValue.Baseline = settings;
    }

    private static void SetColorCorrection(bool enabled)
    {
        if (_colorCorrection == null)
        {
            return;
        }

        var settings = _colorCorrection.VolumeValue.Baseline;
        settings.Enabled = enabled;
        _colorCorrection.VolumeValue.Baseline = settings;
    }

    private static void SetRampOffsets(bool original)
    {
        if (_desaturate == null)
        {
            return;
        }

        var settings = _desaturate.VolumeValue.Baseline;
        settings.RampOffsetR = original ? _defaultDesaturate.RampOffsetR : 0f;
        settings.RampOffsetG = original ? _defaultDesaturate.RampOffsetG : 0f;
        settings.RampOffsetB = original ? _defaultDesaturate.RampOffsetB : 0f;
        _desaturate.VolumeValue.Baseline = settings;
    }

    private static void RestoreLevelSettings()
    {
        if (_levelSettings == null)
        {
            return;
        }

        _levelSettings.ZeroLevel = _defaultZeroLevel;
        _levelSettings.SkyColor = _defaultSkyColor;
        _levelSettings.EquatorColor = _defaultEquatorColor;
        _levelSettings.GroundColor = _defaultGroundColor;
        _levelSettings.NightVisionSkyColor = _defaultNightVisionSkyColor;
        _levelSettings.NightVisionEquatorColor = _defaultNightVisionEquatorColor;
        _levelSettings.NightVisionGroundColor = _defaultNightVisionGroundColor;
    }

    private static void RestoreSkyProfile()
    {
        if (_skyProfile == null)
        {
            return;
        }

        SetSkyCurves(null, null);
        _skyProfile._sun._meshBrightness = _defaultSunMeshBrightness;
        _skyProfile._moon._meshBrightness = _defaultMoonMeshBrightness;
        _skyProfile._moon._meshContrast = _defaultMoonMeshContrast;
    }

    private static void ResetGraphics()
    {
        RemoveDestroyedLights();
        foreach (var (light, range) in registeredLights)
        {
            light.range = range;
        }

        foreach (var (light, extinction) in registeredVolumetricLights)
        {
            light._extinctionCoef = extinction;
            light.Refresh();
        }

        GraphicsSettings.lightsUseLinearIntensity = _defaultLightsUseLinearIntensity;
        SetMotionBlur(false);
        RestoreSkyProfile();
        if (_sky != null)
        {
            var lighting = _sky.Lighting.Baseline;
            lighting.ScatteringBrightness = _defaultScatteringBrightness;
            lighting.NightLightIntensity = _defaultNightLightIntensity;
            _sky.Lighting.Baseline = lighting;
        }

        RestoreLevelSettings();
        SetHBAO(_defaultHbaoIntensity, _defaultColorBleeding.saturation, _defaultColorBleeding.albedoMultiplier);
        SetTonemap(_defaultTonemapType, _defaultToneValues, _defaultSecondaryToneValues);
        SetBloomIntensity(_defaultBloomIntensity);
        SetVintage(_defaultVintage);
        SetColorCorrection(_defaultColorCorrection);
        SetRampOffsets(true);
        RestoreNightVisionNoise();
    }

    private static void RemoveDestroyedLights()
    {
        foreach (var light in registeredLights.Keys.ToArray())
        {
            if (light == null)
            {
                registeredLights.Remove(light);
            }
        }

        foreach (var light in registeredVolumetricLights.Keys.ToArray())
        {
            if (light == null)
            {
                registeredVolumetricLights.Remove(light);
            }
        }
    }

    private static void ToggleDebugFeature()
    {
        switch (AmandsGraphicsPlugin.DebugMode.Value)
        {
            case EDebugMode.Flashlight:
                Toggle(AmandsGraphicsPlugin.Flashlight);
                break;
            case EDebugMode.NVG:
                Toggle(AmandsGraphicsPlugin.NVG);
                break;
            case EDebugMode.NVGOriginalColor:
                Toggle(AmandsGraphicsPlugin.NVGOriginalColor);
                break;
            case EDebugMode.NightAmbientLight:
                Toggle(AmandsGraphicsPlugin.NightAmbientLight);
                break;
            case EDebugMode.HBAO:
                Toggle(AmandsGraphicsPlugin.HBAO);
                break;
            case EDebugMode.MysticalGlow:
                Toggle(AmandsGraphicsPlugin.MysticalGlow);
                break;
            case EDebugMode.DefaultToACES:
                ToggleTonemap(EGlobalTonemap.Default, EGlobalTonemap.ACES);
                break;
            case EDebugMode.DefaultToFilmic:
                ToggleTonemap(EGlobalTonemap.Default, EGlobalTonemap.Filmic);
                break;
            case EDebugMode.ACESToFilmic:
                ToggleTonemap(EGlobalTonemap.ACES, EGlobalTonemap.Filmic);
                break;
            case EDebugMode.CC_Vintage:
                Toggle(AmandsGraphicsPlugin.UseBSGCC_Vintage);
                break;
            case EDebugMode.CC_Sharpen:
                Toggle(AmandsGraphicsPlugin.UseBSGCC_Sharpen);
                break;
            case EDebugMode.GlobalFog:
                Toggle(AmandsGraphicsPlugin.UseBSGGlobalFog);
                break;
            case EDebugMode.ColorCorrectionCurves:
                Toggle(AmandsGraphicsPlugin.UseBSGColorCorrectionCurves);
                break;
            case EDebugMode.LightsUseLinearIntensity:
                Toggle(AmandsGraphicsPlugin.LightsUseLinearIntensity);
                break;
            case EDebugMode.SunColor:
                Toggle(AmandsGraphicsPlugin.SunColor);
                break;
            case EDebugMode.SkyColor:
                Toggle(AmandsGraphicsPlugin.SkyColor);
                break;
        }
    }

    private static void Toggle(BepInEx.Configuration.ConfigEntry<bool> entry)
    {
        entry.Value = !entry.Value;
    }

    private static void Toggle(BepInEx.Configuration.ConfigEntry<EEnabledFeature> entry)
    {
        entry.Value = entry.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
    }

    private static void ToggleTonemap(EGlobalTonemap first, EGlobalTonemap second)
    {
        var tonemap = AmandsGraphicsPlugin.Tonemap;
        if (tonemap.Value == first)
        {
            tonemap.Value = second;
        }
        else if (tonemap.Value == second)
        {
            tonemap.Value = first;
        }
    }

    private void ShowToggleText()
    {
        var text = "AMANDS " + (GraphicsMode ? "<b>ON</b>" : "<b>OFF</b>");
        if (_toggleText != null)
        {
            _toggleText.UpdateText(text);
            return;
        }

        if (_toggleTextParent == null)
        {
            var screen = FindFirstObjectByType<EftBattleUIScreen>();
            if (screen == null)
            {
                return;
            }

            _toggleTextParent = CreateToggleTextParent(screen.transform);
        }

        var textObject = new GameObject("AmandsToggleTextGameObject");
        textObject.transform.SetParent(_toggleTextParent.transform);
        _toggleText = textObject.AddComponent<AmandsToggleText>();
        _toggleText.text = text;
    }

    private static GameObject CreateToggleTextParent(Transform screen)
    {
        var parent = new GameObject("AmandsToggleText");
        var transform = parent.AddComponent<RectTransform>();
        transform.SetParent(screen);
        transform.anchorMin = Vector2.zero;
        transform.anchorMax = Vector2.zero;
        transform.sizeDelta = Vector2.zero;
        parent.AddComponent<VerticalLayoutGroup>().childControlHeight = false;
        var fitter = parent.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        transform.localPosition = new Vector2(Screen.width / 2f - 100f, -420.0f);
        transform.pivot = new Vector2(1f, 0f);
        return parent;
    }
}
