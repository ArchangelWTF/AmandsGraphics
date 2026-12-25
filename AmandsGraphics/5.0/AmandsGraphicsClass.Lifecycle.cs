using Comfort.Common;
using EFT;
using EFT.CameraControl;
using RenderStackStructure.Core;
using RenderStackStructure.HbaoStructure;
using RenderStackStructure.ImageEffects.AutoexposureStructure;
using RenderStackStructure.ImageEffects.BloomStructure;
using RenderStackStructure.ImageEffects.ChromaticAberrationStructure;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using RenderStackStructure.ImageEffects.NightVisionStructure;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using RenderStackStructure.ImageEffects.VintageStructure;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AmandsGraphics;

using FastBlur = RenderStackStructure.ImageEffects.FastBlurStructure.FastBlur;

public partial class AmandsGraphicsClass
{
    private const float ActivationDelay = 0.1f;

    private static bool _cameraInitialized;
    private static RenderStack _stack;
    private static CameraRenderer _mainRenderer;
    private static Camera _mainCamera;
    private static GameWorld _gameWorld;
    private static CameraRenderer _pendingRenderer;
    private static float _pendingSince;

    public bool IsCameraReady
    {
        get { return _cameraInitialized && _mainCamera != null && _mainCamera.gameObject.activeInHierarchy; }
    }

    private void RefreshCamera()
    {
        var stack = RenderStackInstance.IsInitialized ? RenderStackInstance.Instance : null;
        var renderer = stack == null ? null : stack.FindRenderer(RenderStackDataContainer.Instance.FpsCamera);
        var settings = Singleton<LevelSettings>.Instantiated ? Singleton<LevelSettings>.Instance : null;
        var world = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;

        if (IsCameraReady && _mainRenderer.IsSame(renderer) && _levelSettings == settings && _gameWorld == world)
        {
            Player = world == null ? null : world.MainPlayer;
            return;
        }

        if (_cameraInitialized)
        {
            ReleaseCamera(_stack.IsSame(stack));
        }

        if (renderer == null || settings == null || renderer.Camera == null || !renderer.Camera.gameObject.activeInHierarchy)
        {
            _pendingRenderer = null;
            return;
        }

        // Other scripts set the camera and its effects up in the first frames
        if (!_pendingRenderer.IsSame(renderer))
        {
            _pendingRenderer = renderer;
            _pendingSince = Time.unscaledTime;
            return;
        }

        if (Time.unscaledTime - _pendingSince < ActivationDelay)
        {
            return;
        }

        _pendingRenderer = null;
        InitializeCamera(stack, renderer, settings, world);
    }

    private void InitializeCamera(RenderStack stack, CameraRenderer renderer, LevelSettings settings, GameWorld world)
    {
        _stack = stack;
        _mainRenderer = renderer;
        _mainCamera = renderer.Camera;
        _levelSettings = settings;
        _gameWorld = world;
        Player = world == null ? null : world.MainPlayer;
        scene = ResolveScene(settings, world);
        _map = MapSettings.Find(scene);

        FindEffects();
        AddOwnEffects();
        CaptureDefaults();
        _cameraInitialized = true;

        if (scene == MapProfiles.Unknown)
        {
            AmandsGraphicsPlugin.Logger.LogWarning("Unrecognized map; keeping its original tonemapping and ambient colours.");
        }

        UpdateAmandsGraphics();
    }

    private static string ResolveScene(LevelSettings settings, GameWorld world)
    {
        List<string> loadedScenes = [];
        for (var i = 0; i < SceneManager.sceneCount; i++)
        {
            loadedScenes.Add(SceneManager.GetSceneAt(i).name);
        }

        return MapProfiles.Resolve(
            world == null ? null : world.LocationId,
            world != null && world.TryCast<HideoutGameWorld>() != null,
            settings.gameObject.scene.name,
            SceneManager.GetActiveScene().name,
            loadedScenes);
    }

    private static void FindEffects()
    {
        _tonemapping = _mainRenderer.FindEffect<Tonemapping>();
        _bloom = _mainRenderer.FindEffect<Bloom>();
        _vintage = _mainRenderer.FindEffect<Vintage>();
        _desaturate = _mainRenderer.FindEffect<Desaturate>();
        _colorCorrection = _mainRenderer.FindEffect<ColorCorrection>();
        _nightVision = _mainRenderer.FindEffect<NightVision>();
        _fastBlur = _mainRenderer.FindEffect<FastBlur>();
        _weaponDepthOfField = _mainRenderer.FindEffect<DepthOfField>();
        _hbao = _stack.FindFeature<HbaoFeature>();
        _hbaoRenderer = _mainRenderer.FindFeatureRenderer<HbaoRenderer>();
        _sky = _stack.FindFeature<PbrSky>();
        _skyProfile = _sky == null ? null : _sky.Profile;
    }

    private static void AddOwnEffects()
    {
        var context = _mainRenderer._imageEffects.Context;
        // Blur the scene before the exposure and tone curve, so bright spots keep their strength in the blur
        var index = Math.Max(_mainRenderer.IndexOfEffect<Autoexposure>(), 0);

        var depthOfField = _stack.FindEffectProfile<DepthOfFieldProfile>();
        if (depthOfField != null)
        {
            var effect = depthOfField.CreateInternal(context);
            _mainRenderer.InsertEffect(index++, effect.Cast<IImageEffect>());
            _surroundDepthOfField = new PhysicalDepthOfField(effect);
        }

        var motionBlur = _stack.FindEffectProfile<MotionBlurProfile>();
        if (motionBlur != null)
        {
            _motionBlur = motionBlur.CreateInternal(context);
            _mainRenderer.InsertEffect(index++, _motionBlur.Cast<IImageEffect>());
            SetMotionBlur(false);
        }

        var aberration = _stack.FindEffectProfile<ChromaticAberrationProfile>();
        if (aberration != null)
        {
            _chromaticAberration = aberration.CreateInternal(context);
            _mainRenderer.InsertEffect(index, _chromaticAberration.Cast<IImageEffect>());
            StopHitEffect();
        }
    }

    private static void CaptureDefaults()
    {
        _defaultLightsUseLinearIntensity = GraphicsSettings.lightsUseLinearIntensity;
        _defaultZeroLevel = _levelSettings.ZeroLevel;
        _defaultSkyColor = _levelSettings.SkyColor;
        _defaultEquatorColor = _levelSettings.EquatorColor;
        _defaultGroundColor = _levelSettings.GroundColor;
        _defaultNightVisionSkyColor = _levelSettings.NightVisionSkyColor;
        _defaultNightVisionEquatorColor = _levelSettings.NightVisionEquatorColor;
        _defaultNightVisionGroundColor = _levelSettings.NightVisionGroundColor;

        if (_tonemapping != null)
        {
            _defaultTonemapType = _tonemapping._profile._tonemapType;
            _defaultToneValues = _tonemapping.Values;
            _defaultSecondaryToneValues = _tonemapping._profile._secondaryToneValues;
        }

        if (_bloom != null)
        {
            _defaultBloomIntensity = _bloom.VolumeValue.Baseline.Intensity;
        }

        if (_vintage != null)
        {
            _defaultVintage = _vintage.VolumeValue.Baseline.Enabled;
        }

        if (_colorCorrection != null)
        {
            _defaultColorCorrection = _colorCorrection.VolumeValue.Baseline.Enabled;
        }

        if (_desaturate != null)
        {
            _defaultDesaturate = _desaturate.VolumeValue.Baseline;
        }

        if (_hbao != null)
        {
            _defaultHbaoIntensity = _hbao.VolumeValue.Baseline.Intensity;
        }

        if (_hbaoRenderer != null)
        {
            _defaultColorBleeding = _hbaoRenderer.colorBleedingSettings;
        }

        if (_weaponDepthOfField != null)
        {
            _defaultWeaponDepthOfField = _weaponDepthOfField.VolumeValue.Baseline;
            _defaultWeaponBlurSampleCount = _weaponDepthOfField.BlurSampleCount;
        }

        if (_nightVision != null)
        {
            NVG = _nightVision.IsEnabled;
            _defaultNightVisionNoise = _nightVision.NoiseIntensity;
        }

        if (_sky != null)
        {
            var harmonics = _skyProfile._harmonicsParameters;
            _defaultAmbientContrast = harmonics.AmbientContrast;
            _defaultLightColor = harmonics.LightColor;
            var lighting = _sky.Lighting.Baseline;
            _defaultScatteringBrightness = lighting.ScatteringBrightness;
            _defaultNightLightIntensity = lighting.NightLightIntensity;
            _defaultSunMeshBrightness = _skyProfile._sun._meshBrightness;
            _defaultMoonMeshBrightness = _skyProfile._moon._meshBrightness;
            _defaultMoonMeshContrast = _skyProfile._moon._meshContrast;
        }
    }

    private void ReleaseCamera(bool stackAlive)
    {
        if (stackAlive)
        {
            ResetGraphics();
            ResetDepthOfField();
            RemoveOwnEffects();
        }
        else
        {
            // The effects of the old map are gone, but their profiles are shared with the next map
            RestoreLevelSettings();
            RestoreSkyProfile();
            GraphicsSettings.lightsUseLinearIntensity = _defaultLightsUseLinearIntensity;
            if (_tonemapping != null)
            {
                _tonemapping._profile._tonemapType = _defaultTonemapType;
                _tonemapping._profile._secondaryToneValues = _defaultSecondaryToneValues;
            }
        }

        _cameraInitialized = false;
        _stack = null;
        _mainRenderer = null;
        _mainCamera = null;
        _levelSettings = null;
        _gameWorld = null;
        Player = null;
        _tonemapping = null;
        _bloom = null;
        _vintage = null;
        _desaturate = null;
        _colorCorrection = null;
        _nightVision = null;
        _appliedNightVisionNoise = null;
        _fastBlur = null;
        _weaponDepthOfField = null;
        _surroundDepthOfField = null;
        _motionBlur = null;
        _chromaticAberration = null;
        _hbao = null;
        _hbaoRenderer = null;
        _sky = null;
        _skyProfile = null;
        ReleaseOptic();
        registeredLights.Clear();
        registeredVolumetricLights.Clear();
        CameraClassBlur = false;
        NVG = false;
    }

    private static void RemoveOwnEffects()
    {
        _mainRenderer.RemoveEffect(_motionBlur);
        _mainRenderer.RemoveEffect(_chromaticAberration);
        if (_surroundDepthOfField != null)
        {
            _mainRenderer.RemoveEffect(_surroundDepthOfField.Effect);
        }

        if (_opticRenderer != null && _opticDepthOfField != null)
        {
            _opticRenderer.RemoveEffect(_opticDepthOfField.Effect);
        }
    }
}
