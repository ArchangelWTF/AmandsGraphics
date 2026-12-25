using System.Collections;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using Comfort.Common;
using EFT;

namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    private Coroutine cameraActivation;
    private PrismEffects pendingCamera;
    private bool cameraInitialized;
    private bool started;

    public bool IsCameraReady => cameraInitialized && FPSCamera != null && FPSCamera.activeInHierarchy;

    public void QueueCameraActivation(PrismEffects effects)
    {
        CancelCameraActivation();
        pendingCamera = effects;
        cameraActivation = StartCoroutine(ActivateCameraWhenReady(effects));
    }

    private IEnumerator ActivateCameraWhenReady(PrismEffects effects)
    {
        // Wait for the camera's other OnEnable and Start callbacks. Real time keeps the wait running in menus.
        var delay = new WaitForSecondsRealtime(0.1f);
        for (int attempt = 0; attempt < 100; attempt++)
        {
            yield return delay;
            if (effects == null || !effects.isActiveAndEnabled || pendingCamera != effects)
                break;

            if (started && TryActivateCamera(effects))
            {
                cameraActivation = null;
                pendingCamera = null;
                yield break;
            }

            if (attempt == 99)
                Debug.LogWarning("[AmandsGraphics] Camera settings were not ready after 10 seconds. Re-enter the hideout/raid to retry.");
        }
        cameraActivation = null;
        pendingCamera = null;
    }

    private bool TryActivateCamera(PrismEffects effects)
    {
        // The game only renders with the registered LevelSettings singleton, so use that one instead of searching the scene
        var settings = Singleton<LevelSettings>.Instantiated ? Singleton<LevelSettings>.Instance : null;
        if (settings == null) return false;
        var world = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
        string sceneName = MapProfiles.Resolve(world?.LocationId, world is HideoutGameWorld,
            settings.gameObject.scene.name, SceneManager.GetActiveScene().name,
            Enumerable.Range(0, SceneManager.sceneCount).Select(index => SceneManager.GetSceneAt(index).name));

        if (cameraInitialized && FPSCameraPrismEffects == effects && levelSettings == settings && scene == sceneName)
        {
            if (GraphicsMode) UpdateAmandsGraphics();
            return true;
        }

        var layer = effects.GetComponent<PostProcessLayer>();
        if (layer != null && GetCameraEffect<UnityEngine.Rendering.PostProcessing.DepthOfField>(layer) == null)
            return false;

        // Restore the previous camera and map first so the new defaults are not read from values this mod changed
        ReleaseCamera();
        InitializeCamera(effects.gameObject, effects, settings, sceneName);
        if (sceneName == MapProfiles.Unknown)
            Debug.LogWarning("[AmandsGraphics] Unrecognized map; keeping its original tonemapping and ambient colours instead of applying the hideout preset.");
        return true;
    }

    public void DeactivateCamera(PrismEffects effects)
    {
        if (pendingCamera == effects) CancelCameraActivation();
        if (FPSCameraPrismEffects == effects) ReleaseCamera();
    }

    private void CancelCameraActivation()
    {
        if (cameraActivation != null) StopCoroutine(cameraActivation);
        cameraActivation = null;
        pendingCamera = null;
    }

    private void ReleaseCamera()
    {
        if (cameraInitialized) ResetGraphics();
        cameraInitialized = false;
        FPSCamera = null;
        FPSCameraCamera = null;
        FPSCameraPrismEffects = null;
        FPSCameraPostProcessVolume = null;
        FPSCameraPostProcessLayer = null;
        FPSCameraMotionBlur = null;
        FPSCameraDepthOfField = null;
        FPSCameraWeaponDepthOfField = null;
        FPSCameraCC_Sharpen = null;
        FPSCameraCC_Vintage = null;
        FPSCameraColorCorrectionCurves = null;
        FPSCameraNightVision = null;
        appliedNightVisionNoise = null;
        FPSCameraHBAO = null;
        FPSCameraChromaticAberration = null;
        fastBlur = null;
        mBOIT_Scattering = null;
        levelSettings = null;
        weatherController = null;
        toDController = null;
        tOD_Sky = null;
        registeredLights.Clear();
        registeredVolumetricLights.Clear();
        FPSCameraBloomAndFlares.Clear();
        CameraClassBlur = false;
        HoldingBreath = false;
        NVG = false;
        TargetCollider = null;
        ChromaticAberrationAnimation = 0f;
    }

    internal static T GetCameraEffect<T>(PostProcessLayer layer) where T : PostProcessEffectSettings
    {
        if (layer == null) return null;
        var bundles = Traverse.Create(layer).Field("m_Bundles").GetValue<Dictionary<Type, PostProcessBundle>>();
        return bundles != null && bundles.TryGetValue(typeof(T), out var bundle) && bundle != null ? bundle.settings as T : null;
    }

    private static void RemoveDestroyedLights()
    {
        foreach (var light in registeredLights.Keys.Where(light => light == null).ToArray())
            registeredLights.Remove(light);
        foreach (var light in registeredVolumetricLights.Keys.Where(light => light == null).ToArray())
            registeredVolumetricLights.Remove(light);
        foreach (var bloom in FPSCameraBloomAndFlares.Keys.Where(bloom => bloom == null).ToArray())
            FPSCameraBloomAndFlares.Remove(bloom);
    }
}
