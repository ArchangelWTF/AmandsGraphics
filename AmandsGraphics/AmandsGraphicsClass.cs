using AmandsGraphics.Enums;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using EFT.UI;
using Il2CppInterop.Runtime.Attributes;
using RenderStackStructure.Core;
using RenderStackStructure.HbaoStructure;
using RenderStackStructure.ImageEffects.ChromaticAberrationStructure;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Bloom = RenderStackStructure.ImageEffects.BloomStructure.Bloom;
using ChromaticAberrationRs = RenderStackStructure.ImageEffects.ChromaticAberrationStructure.ChromaticAberration;
using FastBlurRs = RenderStackStructure.ImageEffects.FastBlurStructure.FastBlur;
using NightVision = RenderStackStructure.ImageEffects.NightVisionStructure.NightVision;

namespace AmandsGraphics;

public sealed class AmandsGraphicsClass : MonoBehaviour
{
    // The game finishes the setup of its camera shortly after it appears
    private const float ActivationDelay = 0.1f;

    public static Player Player { get; private set; }
    public static bool NVG { get; private set; }

    /// <summary>
    /// True while a menu is open that blurs the picture behind it.
    /// </summary>
    public static bool CameraClassBlur { get; set; }

    public static float ChromaticAberrationAnimation { get; set; }
    public static float ChromaticAberrationIntensity { get; set; }

    public bool GraphicsMode { get; private set; }

    private CameraRenderer _renderer;
    private float _rendererTime;
    private bool _activationPending;
    private bool _activated;
    private MapSettings _map;
    private AmandsDepthOfField _depthOfField;
    private AmandsHitEffectClass _hitEffect;

    // Effects the mod adds to the main camera
    private MotionBlur _motionBlur;
    private ChromaticAberrationRs _chromaticAberration;

    // Effects of the game and the values they had before the mod changed them
    private Tonemapping _tonemapping;
    private TonemapType _defaultTonemapType;
    private Vector3 _defaultToneValues;
    private Vector3 _defaultSecondaryToneValues;
    private Bloom _bloom;
    private float _defaultBloomIntensity;
    private IImageEffect _vintage;
    private bool _defaultVintage;
    private IImageEffect _lut;
    private bool _defaultLut;
    private IImageEffect _colorCorrectionCurves;
    private bool _defaultColorCorrectionCurves;
    private ColorCorrection _colorCorrection;
    private bool _defaultColorCorrection;
    private Desaturate _desaturate;
    private Vector3 _defaultRampOffset;
    private NightVision _nightVision;
    private float _defaultNoiseIntensity;
    private float _appliedNoiseIntensity;
    private HbaoFeature _hbao;
    private float _defaultHBAOIntensity;
    private HbaoRenderer _hbaoRenderer;
    private ColorBleedingSettings _defaultColorBleeding;

    private PbrSky _sky;
    private AnimationCurve _ambientContrast;
    private AnimationCurve _defaultAmbientContrast;
    private GradientColorKey[] _defaultSunColorKeys;
    private float _defaultScatteringBrightness;
    private float _defaultNightLightIntensity;
    private float _defaultSunMeshBrightness;
    private float _defaultMoonMeshBrightness;
    private float _defaultMoonMeshContrast;

    private LevelSettings _levelSettings;
    private float _defaultZeroLevel;
    private Color _defaultSkyColor;
    private Color _defaultEquatorColor;
    private Color _defaultGroundColor;
    private Color _defaultNightVisionSkyColor;
    private Color _defaultNightVisionEquatorColor;
    private Color _defaultNightVisionGroundColor;

    private bool _defaultLightsUseLinearIntensity;

    private GameObject _toggleTextContainer;
    private AmandsToggleText _toggleText;

    public AmandsGraphicsClass(IntPtr pointer) : base(pointer)
    {
    }

    public void Update()
    {
        UpdateRenderer();

        if (!_activated)
        {
            return;
        }

        Player = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;

        UpdateNightVision();

        if (Input.GetKeyDown(AmandsGraphicsPlugin.GraphicsToggle.Value.MainKey))
        {
            if (!Input.GetKey(KeyCode.LeftShift))
            {
                ToggleGraphics();
            }
            else if (GraphicsMode)
            {
                ToggleDebugFeature();
            }
        }
    }

    public void LateUpdate()
    {
        if (_activated)
        {
            _depthOfField.Update(Player, GraphicsMode);
        }
    }

    public void SettingsUpdated()
    {
        if (GraphicsMode)
        {
            UpdateAmandsGraphics();
        }
    }

    public void AmandsGraphicsHitEffect(float power)
    {
        ChromaticAberrationAnimation = 1f;
        ChromaticAberrationIntensity = power / AmandsGraphicsPlugin.HitCAPower.Value * AmandsGraphicsPlugin.HitCAIntensity.Value;
        SetChromaticAberration(ChromaticAberrationIntensity);
    }

    public void SetChromaticAberration(float intensity)
    {
        if (_chromaticAberration == null)
        {
            return;
        }

        var settings = _chromaticAberration.VolumeValue.Baseline;
        settings.Enabled = intensity > 0f;
        settings.Shift = intensity * 0.05f;
        _chromaticAberration.VolumeValue.Baseline = settings;
    }

    /// <summary>
    /// Activates the mod for every new camera, the game creates one per raid and one for the hideout.
    /// </summary>
    private void UpdateRenderer()
    {
        var renderer = RenderStackHelper.FindMainRenderer();

        if (renderer?.Pointer != _renderer?.Pointer)
        {
            Deactivate();
            _renderer = renderer;
            _rendererTime = Time.time;
            _activationPending = renderer != null;
        }

        if (!_activationPending || !Singleton<GameWorld>.Instantiated || Time.time - _rendererTime < ActivationDelay)
        {
            return;
        }

        _activationPending = false;

        try
        {
            Activate();
        }
        catch (Exception exception)
        {
            AmandsGraphicsPlugin.Logger.LogError($"Could not change the graphics of this map: {exception}");
        }
    }

    private void Activate()
    {
        _map = Singleton<GameWorld>.Instance.TryCast<HideoutGameWorld>() != null
            ? MapSettings.Hideout()
            : MapSettings.ForScene(SceneManager.GetActiveScene().name);
        _depthOfField = new AmandsDepthOfField(_renderer, CameraManager.Instance.Cast<CameraManagerRs>());
        _defaultLightsUseLinearIntensity = GraphicsSettings.lightsUseLinearIntensity;

        FindEffects();
        FindSky();
        FindLevelSettings();

        _activated = true;
        GraphicsMode = true;
        UpdateAmandsGraphics();

        AmandsGraphicsPlugin.Logger.LogInfo($"Using the settings of {_map.Name}");
    }

    private void FindEffects()
    {
        _tonemapping = RenderStackHelper.FindEffect<Tonemapping>(_renderer);

        if (_tonemapping != null)
        {
            _defaultTonemapType = _tonemapping._profile._tonemapType;
            _defaultToneValues = _tonemapping.Values;
            _defaultSecondaryToneValues = _tonemapping._profile._secondaryToneValues;
        }

        _bloom = RenderStackHelper.FindEffect<Bloom>(_renderer);
        _defaultBloomIntensity = _bloom?.VolumeValue.Baseline.Intensity ?? 0f;

        _vintage = RenderStackHelper.FindEffect(_renderer, "Vintage");
        _defaultVintage = _vintage?.IsEnabled ?? false;

        _lut = RenderStackHelper.FindEffect(_renderer, "ColorCorrectionLut");
        _defaultLut = _lut?.IsEnabled ?? false;

        _colorCorrectionCurves = RenderStackHelper.FindEffect(_renderer, "ColorCorrectionCurves");
        _defaultColorCorrectionCurves = _colorCorrectionCurves?.IsEnabled ?? false;

        _colorCorrection = RenderStackHelper.FindEffect<ColorCorrection>(_renderer);
        _defaultColorCorrection = _colorCorrection?.IsEnabled ?? false;

        _desaturate = RenderStackHelper.FindEffect<Desaturate>(_renderer);

        if (_desaturate != null)
        {
            var settings = _desaturate.VolumeValue.Baseline;
            _defaultRampOffset = new Vector3(settings.RampOffsetR, settings.RampOffsetG, settings.RampOffsetB);
        }

        _nightVision = RenderStackHelper.FindEffect<NightVision>(_renderer);

        if (_nightVision != null)
        {
            NVG = _nightVision.IsEnabled;
            _defaultNoiseIntensity = _nightVision.NoiseIntensity;
            _appliedNoiseIntensity = _defaultNoiseIntensity;
        }

        _hbao = RenderStackHelper.FindFeature<HbaoFeature>();
        _defaultHBAOIntensity = _hbao?.VolumeValue.Baseline.Intensity ?? 0f;

        _hbaoRenderer = RenderStackHelper.FindFeatureRenderer<HbaoRenderer>(_renderer);
        _defaultColorBleeding = _hbaoRenderer?.colorBleedingSettings ?? default;
    }

    private void FindSky()
    {
        _sky = RenderStackHelper.FindFeature<PbrSky>();

        if (_sky == null)
        {
            return;
        }

        _defaultAmbientContrast = _sky.Profile._harmonicsParameters.AmbientContrast;
        _defaultSunColorKeys = _sky.Profile._harmonicsParameters.LightColor.colorKeys;
        _defaultScatteringBrightness = _sky.Lighting.Baseline.ScatteringBrightness;
        _defaultNightLightIntensity = _sky.Lighting.Baseline.NightLightIntensity;
        _defaultSunMeshBrightness = _sky.Profile._sun._meshBrightness;
        _defaultMoonMeshBrightness = _sky.Profile._moon._meshBrightness;
        _defaultMoonMeshContrast = _sky.Profile._moon._meshContrast;
    }

    private void FindLevelSettings()
    {
        _levelSettings = Singleton<LevelSettings>.Instantiated ? Singleton<LevelSettings>.Instance : null;

        if (_levelSettings == null)
        {
            return;
        }

        _defaultZeroLevel = _levelSettings.ZeroLevel;
        _defaultSkyColor = _levelSettings.SkyColor;
        _defaultEquatorColor = _levelSettings.EquatorColor;
        _defaultGroundColor = _levelSettings.GroundColor;
        _defaultNightVisionSkyColor = _levelSettings.NightVisionSkyColor;
        _defaultNightVisionEquatorColor = _levelSettings.NightVisionEquatorColor;
        _defaultNightVisionGroundColor = _levelSettings.NightVisionGroundColor;
    }

    /// <summary>
    /// The camera disposes its effects, but the profiles of the renderer are assets that stay loaded for the next raid.
    /// </summary>
    private void Deactivate()
    {
        if (!_activated)
        {
            return;
        }

        _activated = false;
        GraphicsMode = false;
        NVG = false;
        Player = null;
        ChromaticAberrationAnimation = 0f;
        _motionBlur = null;
        _chromaticAberration = null;

        ResetTonemap();
        ResetSkyProfile();
        GraphicsSettings.lightsUseLinearIntensity = _defaultLightsUseLinearIntensity;
    }

    private void UpdateNightVision()
    {
        if (_nightVision == null)
        {
            return;
        }

        var changed = NVG != _nightVision.IsEnabled;
        NVG = _nightVision.IsEnabled;

        // Every night vision device brings its own noise
        if (_nightVision.NoiseIntensity != _appliedNoiseIntensity)
        {
            _defaultNoiseIntensity = _nightVision.NoiseIntensity;
            _appliedNoiseIntensity = _defaultNoiseIntensity;
            changed = true;
        }

        if (changed && GraphicsMode)
        {
            UpdateAmandsGraphics();
        }
    }

    private void ToggleGraphics()
    {
        GraphicsMode = !GraphicsMode;

        if (GraphicsMode)
        {
            UpdateAmandsGraphics();
        }
        else
        {
            ResetGraphics();
        }

        ShowToggleText();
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
            case EDebugMode.useLut:
                Toggle(AmandsGraphicsPlugin.UseBSGLUT);
                break;
            case EDebugMode.CC_Vintage:
                Toggle(AmandsGraphicsPlugin.UseBSGCC_Vintage);
                break;
            case EDebugMode.CC_Sharpen:
                Toggle(AmandsGraphicsPlugin.UseBSGCC_Sharpen);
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

    private static void Toggle(ConfigEntry<EEnabledFeature> setting)
    {
        setting.Value = setting.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
    }

    private static void Toggle(ConfigEntry<bool> setting)
    {
        setting.Value = !setting.Value;
    }

    private static void ToggleTonemap(EGlobalTonemap first, EGlobalTonemap second)
    {
        if (AmandsGraphicsPlugin.Tonemap.Value == first)
        {
            AmandsGraphicsPlugin.Tonemap.Value = second;
        }
        else if (AmandsGraphicsPlugin.Tonemap.Value == second)
        {
            AmandsGraphicsPlugin.Tonemap.Value = first;
        }
    }

    public void UpdateAmandsGraphics()
    {
        UpdateHitEffect();
        UpdateMotionBlur();
        _depthOfField.ApplySettings();

        if (NVG && AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.Off)
        {
            ResetGraphics();
            return;
        }

        AmandsFlashlights.Apply(AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On);
        GraphicsSettings.lightsUseLinearIntensity = AmandsGraphicsPlugin.LightsUseLinearIntensity.Value;

        UpdateSky();
        UpdateLevelSettings();
        UpdateNoise();
        UpdateHBAO();
        UpdateTonemap();
        UpdateColors();
    }

    private void UpdateHitEffect()
    {
        if (AmandsGraphicsPlugin.HealthEffectHit.Value == EEnabledFeature.Off)
        {
            if (_hitEffect != null)
            {
                Destroy(_hitEffect);
                _hitEffect = null;
                ChromaticAberrationAnimation = 0f;
                SetChromaticAberration(0f);
            }

            return;
        }

        if (_hitEffect == null)
        {
            _hitEffect = gameObject.AddComponent<AmandsHitEffectClass>();
        }

        if (_chromaticAberration == null)
        {
            _chromaticAberration = new ChromaticAberrationRs(
                _renderer._imageEffects.Context, RenderStackHelper.FindEffectProfile<ChromaticAberrationProfile>());
            SetChromaticAberration(0f);

            // Takes the place of the blur the game shows for hits
            RenderStackHelper.InsertEffect(_renderer, _chromaticAberration, RenderStackHelper.FindEffect<FastBlurRs>(_renderer));
        }
    }

    private void UpdateMotionBlur()
    {
        var enabled = AmandsGraphicsPlugin.MotionBlur.Value == EEnabledFeature.On;

        if (_motionBlur == null)
        {
            if (!enabled)
            {
                return;
            }

            // The game switches its own motion blur on and off for contusions, so the mod adds a second one
            var existing = RenderStackHelper.FindEffect<MotionBlur>(_renderer);
            _motionBlur = new MotionBlur(_renderer._imageEffects.Context, RenderStackHelper.FindEffectProfile<MotionBlurProfile>());
            RenderStackHelper.InsertEffect(_renderer, _motionBlur, existing);
        }

        // This blur mixes a share of the last picture into the current one. An exposure of x frames makes the picture lag behind by the
        // same time as a share of x / (1 + x)
        var exposure = Mathf.Clamp(AmandsGraphicsPlugin.MotionBlurShutterAngle.Value, 0f, 360f) / 360f;

        var settings = _motionBlur.VolumeValue.Baseline;
        settings.Enabled = enabled;
        settings.Amount = exposure / (1f + exposure);
        _motionBlur.VolumeValue.Baseline = settings;
    }

    private void UpdateSky()
    {
        if (_sky == null)
        {
            return;
        }

        var ambientContrast = _defaultAmbientContrast;

        if (NVG)
        {
            if (_map.NVGAmbientContrast != null)
            {
                ambientContrast = new AnimationCurve(new Keyframe[] { new(0f, _map.NVGAmbientContrast.Value) });
            }
        }
        else if (AmandsGraphicsPlugin.NightAmbientLight.Value == EEnabledFeature.On)
        {
            ambientContrast = new AnimationCurve(new Keyframe[]
            {
                new(-0.2522f, _map.NightAmbientContrast.Value),
                new(-0.1261f, 1.15f)
            });
        }

        SetAmbientContrast(ambientContrast);

        SetSunColor(AmandsGraphicsPlugin.SunColor.Value ? GetSunColorKeys() : _defaultSunColorKeys);

        _sky.Profile._sun._meshBrightness = AmandsGraphicsPlugin.SunMeshBrightness.Value;
        _sky.Profile._moon._meshBrightness = 3f;
        _sky.Profile._moon._meshContrast = 0.5f;

        SetSkyLighting(AmandsGraphicsPlugin.SkyBrightness.Value, NVG ? AmandsGraphicsPlugin.NVGMoonLightIntensity.Value : 1f);
    }

    private static GradientColorKey[] GetSunColorKeys()
    {
        return
        [
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex0.Value, 0.0f),
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex1.Value, 0.5115129f),
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex2.Value, 0.5266652f),
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex3.Value, 0.5535668f),
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex4.Value, 0.6971694f),
            new GradientColorKey(AmandsGraphicsPlugin.LightColorIndex5.Value, 0.9992523f)
        ];
    }

    [HideFromIl2Cpp]
    private void SetSunColor(GradientColorKey[] keys)
    {
        _sky.Profile._harmonicsParameters.LightColor.colorKeys = keys;
    }

    private void SetAmbientContrast(AnimationCurve curve)
    {
        // The parameters are a struct of the game, so this is a copy that has to be written back. The garbage collector of the game
        // doesn't notice a curve that arrives this way, the field keeps it alive
        _ambientContrast = curve;
        var parameters = _sky.Profile._harmonicsParameters;
        parameters.AmbientContrast = _ambientContrast;
        _sky.Profile._harmonicsParameters = parameters;
    }

    private void SetSkyLighting(float skyMultiplier, float nightLightMultiplier)
    {
        var settings = _sky.Lighting.Baseline;
        settings.ScatteringBrightness = _defaultScatteringBrightness * skyMultiplier;
        settings.NightLightIntensity = _defaultNightLightIntensity * nightLightMultiplier;
        _sky.Lighting.Baseline = settings;
    }

    private void UpdateLevelSettings()
    {
        if (_levelSettings == null)
        {
            return;
        }

        ResetLevelSettings();

        if (_map.FogLevel != null)
        {
            _levelSettings.ZeroLevel = _defaultZeroLevel + _map.FogLevel.Value;
        }

        if (!AmandsGraphicsPlugin.SkyColor.Value)
        {
            return;
        }

        if (NVG)
        {
            // The game doesn't use the night vision colors of its maps anymore, but still knows how to
            var amount = _map.NVGOriginalSkyColor.Value;
            _levelSettings.AmbientType = AmbientType.NightVision;
            _levelSettings.NightVisionSkyColor = Color.Lerp(Color.black, _defaultNightVisionSkyColor, amount);
            _levelSettings.NightVisionEquatorColor = Color.Lerp(Color.black, _defaultNightVisionEquatorColor, amount);
            _levelSettings.NightVisionGroundColor = Color.Lerp(Color.black, _defaultNightVisionGroundColor, amount);
        }

        if (_map.IsHideout)
        {
            Color color = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10f;
            _levelSettings.SkyColor = color;
            _levelSettings.EquatorColor = color;
            _levelSettings.GroundColor = color;
            _levelSettings.NightVisionSkyColor = color;
            _levelSettings.NightVisionEquatorColor = color;
            _levelSettings.NightVisionGroundColor = color;
        }
        else if (_map.MysticalGlowIntensity != null && AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
        {
            _levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * _map.MysticalGlowIntensity.Value;
        }
    }

    private void UpdateNoise()
    {
        if (NVG)
        {
            SetNoise(_defaultNoiseIntensity * _map.NVGNoiseIntensity.Value);
        }
    }

    private void SetNoise(float intensity)
    {
        if (_nightVision == null)
        {
            return;
        }

        _appliedNoiseIntensity = intensity;
        _nightVision.NoiseIntensity = intensity;
        _nightVision.ApplySettings();
    }

    private void UpdateHBAO()
    {
        if (AmandsGraphicsPlugin.HBAO.Value == EEnabledFeature.Off)
        {
            SetHBAO(_defaultHBAOIntensity, _defaultColorBleeding);
            return;
        }

        var colorBleeding = _defaultColorBleeding;
        colorBleeding.saturation = _map.HBAOSaturation.Value;
        colorBleeding.albedoMultiplier = _map.HBAOAlbedoMultiplier.Value;

        SetHBAO(_map.HBAOIntensity.Value, colorBleeding);
    }

    private void SetHBAO(float intensity, ColorBleedingSettings colorBleeding)
    {
        if (_hbao != null)
        {
            var settings = _hbao.VolumeValue.Baseline;
            settings.Intensity = intensity;
            _hbao.VolumeValue.Baseline = settings;
        }

        if (_hbaoRenderer != null)
        {
            _hbaoRenderer.colorBleedingSettings = colorBleeding;
        }
    }

    private void UpdateTonemap()
    {
        var brightness = new Vector3(0f, AmandsGraphicsPlugin.Brightness.Value - 0.5f, 0f);
        var tonemap = NVG
            ? AmandsGraphicsPlugin.NVGTonemap.Value
            : AmandsGraphicsPlugin.Tonemap.Value switch
            {
                EGlobalTonemap.Default => ETonemap.Default,
                EGlobalTonemap.ACES => ETonemap.ACES,
                EGlobalTonemap.Filmic => ETonemap.Filmic,
                _ => _map.Tonemap.Value
            };

        switch (tonemap)
        {
            case ETonemap.Default:
                SetTonemap(_defaultTonemapType, _defaultToneValues + brightness, _defaultSecondaryToneValues);
                break;
            case ETonemap.ACES:
                SetTonemap(TonemapType.ACES, _map.ACES.Value + (brightness * 4f), _map.ACESS.Value);
                break;
            case ETonemap.Filmic:
                SetTonemap(TonemapType.Filmic, _map.Filmic.Value + brightness, _map.FilmicS.Value);
                break;
        }
    }

    private void SetTonemap(TonemapType type, Vector3 values, Vector3 secondaryValues)
    {
        if (_tonemapping == null)
        {
            return;
        }

        _tonemapping.Values = values;
        _tonemapping._profile._tonemapType = type;
        _tonemapping._profile._secondaryToneValues = secondaryValues;
    }

    private void UpdateColors()
    {
        // Night vision can have all color filters of the game back
        var original = NVG && AmandsGraphicsPlugin.NVGOriginalColor.Value;

        SetBloom(_defaultBloomIntensity * AmandsGraphicsPlugin.BloomIntensity.Value);
        SetColorFilters(
            original || AmandsGraphicsPlugin.UseBSGCC_Vintage.Value,
            original || AmandsGraphicsPlugin.UseBSGLUT.Value,
            original || AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.Value);
        SetRampOffset(original || AmandsGraphicsPlugin.UseBSGCC_Sharpen.Value ? _defaultRampOffset : Vector3.zero);
    }

    private void SetBloom(float intensity)
    {
        if (_bloom == null)
        {
            return;
        }

        var settings = _bloom.VolumeValue.Baseline;
        settings.Intensity = intensity;
        _bloom.VolumeValue.Baseline = settings;
    }

    private void SetColorFilters(bool vintage, bool lut, bool curves)
    {
        if (_vintage != null)
        {
            _vintage.IsEnabled = _defaultVintage && vintage;
        }

        if (_lut != null)
        {
            _lut.IsEnabled = _defaultLut && lut;
        }

        if (_colorCorrectionCurves != null)
        {
            _colorCorrectionCurves.IsEnabled = _defaultColorCorrectionCurves && curves;
        }

        if (_colorCorrection != null)
        {
            _colorCorrection.IsEnabled = _defaultColorCorrection && (_colorCorrection.Mode == ECorrectionMode.Lut2D ? lut : curves);
        }
    }

    private void SetRampOffset(Vector3 offset)
    {
        if (_desaturate == null)
        {
            return;
        }

        var settings = _desaturate.VolumeValue.Baseline;
        settings.RampOffsetR = offset.x;
        settings.RampOffsetG = offset.y;
        settings.RampOffsetB = offset.z;
        _desaturate.VolumeValue.Baseline = settings;
    }

    private void ResetGraphics()
    {
        AmandsFlashlights.Apply(false);
        GraphicsSettings.lightsUseLinearIntensity = _defaultLightsUseLinearIntensity;

        if (_sky != null)
        {
            ResetSkyProfile();
            SetSkyLighting(1f, 1f);
        }

        ResetLevelSettings();
        SetNoise(_defaultNoiseIntensity);
        SetHBAO(_defaultHBAOIntensity, _defaultColorBleeding);
        ResetTonemap();
        SetBloom(_defaultBloomIntensity);
        SetColorFilters(true, true, true);
        SetRampOffset(_defaultRampOffset);
        _depthOfField.ResetWeapon();
    }

    private void ResetTonemap()
    {
        SetTonemap(_defaultTonemapType, _defaultToneValues, _defaultSecondaryToneValues);
    }

    private void ResetSkyProfile()
    {
        if (_sky == null)
        {
            return;
        }

        SetAmbientContrast(_defaultAmbientContrast);
        SetSunColor(_defaultSunColorKeys);
        _sky.Profile._sun._meshBrightness = _defaultSunMeshBrightness;
        _sky.Profile._moon._meshBrightness = _defaultMoonMeshBrightness;
        _sky.Profile._moon._meshContrast = _defaultMoonMeshContrast;
    }

    private void ResetLevelSettings()
    {
        if (_levelSettings == null)
        {
            return;
        }

        _levelSettings.ZeroLevel = _defaultZeroLevel;
        _levelSettings.AmbientType = AmbientType.Default;
        _levelSettings.SkyColor = _defaultSkyColor;
        _levelSettings.EquatorColor = _defaultEquatorColor;
        _levelSettings.GroundColor = _defaultGroundColor;
        _levelSettings.NightVisionSkyColor = _defaultNightVisionSkyColor;
        _levelSettings.NightVisionEquatorColor = _defaultNightVisionEquatorColor;
        _levelSettings.NightVisionGroundColor = _defaultNightVisionGroundColor;
    }

    private void ShowToggleText()
    {
        if (_toggleTextContainer == null && !CreateToggleTextContainer())
        {
            return;
        }

        if (_toggleText == null)
        {
            var textObject = new GameObject("AmandsToggleTextGameObject");
            textObject.transform.SetParent(_toggleTextContainer.transform);
            _toggleText = textObject.AddComponent<AmandsToggleText>();
        }

        _toggleText.UpdateText("AMANDS " + (GraphicsMode ? "<b>ON</b>" : "<b>OFF</b>"));
    }

    /// <summary>
    /// The text is a part of the raid interface, there is none in the hideout.
    /// </summary>
    private bool CreateToggleTextContainer()
    {
        var battleScreen = FindAnyObjectByType<EftBattleUIScreen>();

        if (battleScreen == null)
        {
            return false;
        }

        _toggleTextContainer = new GameObject("AmandsToggleText");
        var rectTransform = _toggleTextContainer.AddComponent<RectTransform>();
        _toggleTextContainer.transform.SetParent(battleScreen.transform);
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.zero;
        rectTransform.sizeDelta = new Vector2(0f, 0f);
        var layoutGroup = _toggleTextContainer.AddComponent<VerticalLayoutGroup>();
        layoutGroup.childControlHeight = false;
        var contentSizeFitter = _toggleTextContainer.AddComponent<ContentSizeFitter>();
        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        rectTransform.localPosition = new Vector2((Screen.width / 2) - 100, -420.0f);
        rectTransform.pivot = new Vector2(1f, 0f);

        return true;
    }
}
