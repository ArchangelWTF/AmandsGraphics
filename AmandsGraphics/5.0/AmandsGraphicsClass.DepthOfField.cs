using AmandsGraphics.Enums;
using EFT.CameraControl;
using Il2CppInterop.Runtime.InteropTypes;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using UnityEngine;

namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    public static bool CameraClassBlur;

    private static readonly int _lowLayerMask = LayerMask.GetMask("Terrain", "LowPolyCollider", "HitCollider");
    private static readonly int _highLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider");
    private static readonly int _foliageLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider", "Foliage");
    private static readonly int _hitColliderLayer = LayerMask.NameToLayer("HitCollider");
    private static readonly int _foliageLayer = LayerMask.NameToLayer("Foliage");

    private static PhysicalDepthOfField _surroundDepthOfField;
    private static bool _surroundEnabled;
    private static float _surroundAnimation;
    private static float _surroundFocusDistance;
    private static float _uiAnimation;

    private static OpticCameraManagerRs _opticManager;
    private static CameraRenderer _opticRenderer;
    private static Camera _opticCamera;
    private static PhysicalDepthOfField _opticDepthOfField;
    private static OpticSight _opticSight;
    private static bool _opticRendering;
    private static float _opticAnimation;
    private static float _opticFocusDistance;
    private static float _opticFocusDistanceAnimation;
    private static AnimationCurve _opticApertures;
    private static Transform _targetCollider;
    private static Vector3 _targetLocal;

    private static DepthOfField _weaponDepthOfField;
    private static DepthOfFieldSettings _defaultWeaponDepthOfField;
    private static EBlurSampleCount _defaultWeaponBlurSampleCount;
    private static EWeaponDepthOfFieldState _weaponState;
    private static float _weaponFocalLength;
    private static float _weaponMaxBlurSize;

    public bool CanReplaceMenuBlur
    {
        get { return IsCameraReady && SceneBlurAllowed && _surroundDepthOfField != null && UIBlurEnabled; }
    }

    private bool SceneBlurAllowed
    {
        get { return GraphicsMode && (!NVG || AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.On); }
    }

    private static bool UIBlurEnabled
    {
        get { return AmandsGraphicsPlugin.UIDepthOfField.Value == EUIDepthOfField.On; }
    }

    private static bool WeaponBlurEnabled
    {
        get { return AmandsGraphicsPlugin.WeaponDepthOfField.Value == EWeaponDepthOfField.On; }
    }

    private void RefreshOpticState()
    {
        if (!GraphicsMode || (AmandsGraphicsPlugin.SurroundDepthOfField.Value == EDepthOfField.Off && AmandsGraphicsPlugin.OpticDepthOfField.Value == EDepthOfField.Off))
        {
            _opticRendering = false;
            return;
        }

        var manager = ((Il2CppObjectBase)(object)CameraManager.Instance.OpticCameraManager)?.TryCast<OpticCameraManagerRs>();
        _opticManager = manager;
        _opticRendering = manager != null && manager.IsAnyOpticCameraRendering;
        _opticCamera = manager == null ? null : manager.Camera;
        RefreshOpticRenderer();

        // Read the optic the game is aiming with. The last optic camera to enable can belong to another weapon.
        var sight = manager == null ? null : manager.CurrentOpticSight;
        if (sight != _opticSight)
        {
            _opticSight = sight;
            ResetOpticFocus();
        }

        Transform lens = null;
        if (sight != null)
        {
            lens = sight.LensRenderer != null ? sight.LensRenderer.transform : sight.ScopeTransform;
        }

        _surroundFocusDistance = lens == null ? 0.1f : Mathf.Clamp(Vector3.Distance(_mainCamera.transform.position, lens.position), 0.001f, 1f);
    }

    private static void RefreshOpticRenderer()
    {
        var renderer = _stack.FindRenderer(RenderStackDataContainer.Instance.OpticCamera);
        if (_opticRenderer.IsSame(renderer))
        {
            return;
        }

        _opticRenderer = renderer;
        _opticDepthOfField = null;
        ResetOpticFocus();
        var profile = renderer == null ? null : _stack.FindEffectProfile<DepthOfFieldProfile>();
        if (profile != null)
        {
            var effect = profile.CreateInternal(renderer._imageEffects.Context);
            renderer.InsertEffect(0, effect.Cast<IImageEffect>());
            _opticDepthOfField = new PhysicalDepthOfField(effect) { KernelSize = AmandsGraphicsPlugin.OpticDOFKernelSize.Value };
        }
    }

    private static void ResetOpticFocus()
    {
        _targetCollider = null;
        _opticAnimation = 0f;
        _opticFocusDistance = AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value;
        _opticFocusDistanceAnimation = _opticFocusDistance;
    }

    private static void ReleaseOptic()
    {
        _opticManager = null;
        _opticRenderer = null;
        _opticCamera = null;
        _opticDepthOfField = null;
        _opticSight = null;
        _opticRendering = false;
        _targetCollider = null;
    }

    private static void UpdateDepthOfFieldSettings()
    {
        _opticApertures = CreateCurve(
            new Keyframe(1f, AmandsGraphicsPlugin.OpticDOFAperture1x.Value),
            new Keyframe(2f, AmandsGraphicsPlugin.OpticDOFAperture2x.Value),
            new Keyframe(4f, AmandsGraphicsPlugin.OpticDOFAperture4x.Value),
            new Keyframe(6f, AmandsGraphicsPlugin.OpticDOFAperture6x.Value));

        if (_surroundDepthOfField != null)
        {
            _surroundDepthOfField.KernelSize = AmandsGraphicsPlugin.DOFKernelSize.Value;
        }

        if (_opticDepthOfField != null)
        {
            _opticDepthOfField.KernelSize = AmandsGraphicsPlugin.OpticDOFKernelSize.Value;
        }

        if (!WeaponBlurEnabled)
        {
            RestoreWeaponDepthOfField();
        }
    }

    private void UpdateDepthOfField()
    {
        if (_surroundDepthOfField != null)
        {
            UpdateSurroundDepthOfField();
        }

        if (_opticDepthOfField != null)
        {
            UpdateOpticDepthOfField();
        }
    }

    private void UpdateSurroundDepthOfField()
    {
        _surroundEnabled = SceneBlurAllowed && IsOpticAiming(AmandsGraphicsPlugin.SurroundDOFOpticZoom.Value, AmandsGraphicsPlugin.SurroundDepthOfField.Value);
        var uiEnabled = SceneBlurAllowed && UIBlurEnabled && CameraClassBlur;
        if (!_surroundEnabled && !uiEnabled && !_surroundDepthOfField.Enabled)
        {
            _uiAnimation = 0f;
            _surroundAnimation = 0f;
            return;
        }

        _uiAnimation = PhysicalDepthOfField.Smooth(_uiAnimation, uiEnabled ? 1f : 0f, AmandsGraphicsPlugin.UIDOFSpeed.Value, Time.deltaTime);
        _surroundAnimation = PhysicalDepthOfField.Smooth(_surroundAnimation, _surroundEnabled ? 1f : 0f, AmandsGraphicsPlugin.SurroundDOFSpeed.Value, Time.deltaTime);

        var surroundAperture = AmandsGraphicsPlugin.SurroundDOFAperture.Value;
        _surroundDepthOfField.Aperture = Mathf.Lerp(Mathf.Lerp(surroundAperture, AmandsGraphicsPlugin.UIDOFAperture.Value, _uiAnimation), surroundAperture, _surroundAnimation);
        _surroundDepthOfField.FocusDistance = Mathf.Lerp(Mathf.Lerp(_surroundFocusDistance, AmandsGraphicsPlugin.UIDOFDistance.Value, _uiAnimation), _surroundFocusDistance, _surroundAnimation);
        _surroundDepthOfField.FocalLength = Mathf.Lerp(Mathf.Lerp(AmandsGraphicsPlugin.SurroundDOFFocalLengthOff.Value, AmandsGraphicsPlugin.UIDOFFocalLength.Value, _uiAnimation), AmandsGraphicsPlugin.SurroundDOFFocalLength.Value, _surroundAnimation);
        _surroundDepthOfField.Enabled = _surroundAnimation > 0.01f || _uiAnimation > 0.01f;
        _surroundDepthOfField.Apply();
    }

    private void UpdateOpticDepthOfField()
    {
        var enabled = SceneBlurAllowed && IsOpticAiming(AmandsGraphicsPlugin.OpticDOFOpticZoom.Value, AmandsGraphicsPlugin.OpticDepthOfField.Value)
            && !IsOpticThermal();
        if (!enabled && !_opticDepthOfField.Enabled)
        {
            _opticAnimation = 0f;
            _opticFocusDistanceAnimation = _opticFocusDistance;
            return;
        }

        if (enabled)
        {
            UpdateOpticFocusDistance();
            _opticDepthOfField.Aperture = _opticApertures.Evaluate(Player.ProceduralWeaponAnimation.CurrentAimingMod.GetRealOpticZoom());
        }

        _opticAnimation = PhysicalDepthOfField.Smooth(_opticAnimation, enabled ? 1f : 0f, AmandsGraphicsPlugin.OpticDOFSpeed.Value, Time.deltaTime);
        _opticFocusDistanceAnimation = PhysicalDepthOfField.Smooth(_opticFocusDistanceAnimation, _opticFocusDistance, AmandsGraphicsPlugin.OpticDOFDistanceSpeed.Value, Time.deltaTime);

        _opticDepthOfField.FocusDistance = _opticFocusDistanceAnimation;
        _opticDepthOfField.FocalLength = AmandsGraphicsPlugin.OpticDOFFocalLengthMode.Value == EOpticDOFFocalLengthMode.Math
            ? Mathf.Lerp(0f, Mathf.Sqrt(_opticFocusDistance + 10f) * AmandsGraphicsPlugin.OpticDOFFocalLength.Value, _opticAnimation)
            : AmandsGraphicsPlugin.OpticDOFFocalLength.Value;
        _opticDepthOfField.Enabled = _opticAnimation > 0.01f;
        _opticDepthOfField.Apply();
    }

    private static bool IsOpticThermal()
    {
        var thermal = _opticManager.ThermalVision;
        return thermal != null && thermal.On;
    }

    private static void UpdateOpticFocusDistance()
    {
        // When the raycast hits nothing, focus on the far plane instead of the last object it hit
        var maxDistance = AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value;
        _opticFocusDistance = maxDistance;

        var position = _opticCamera.transform.position;
        var forward = _opticCamera.transform.forward;
        switch (AmandsGraphicsPlugin.OpticDOFRaycastQuality.Value)
        {
            case ERaycastQuality.Low:
                _targetCollider = null;
                if (Physics.Raycast(position, forward, out var lowHit, maxDistance, _lowLayerMask, QueryTriggerInteraction.Ignore))
                {
                    _opticFocusDistance = lowHit.distance;
                }

                break;
            case ERaycastQuality.High:
                if (Physics.Raycast(position, forward, out var highHit, maxDistance, _highLayerMask, QueryTriggerInteraction.Ignore))
                {
                    _opticFocusDistance = highHit.distance;
                    if (highHit.distance > 2f)
                    {
                        TrackTarget(highHit);
                    }
                }

                UpdateTrackedFocus(position, forward);
                break;
            case ERaycastQuality.Foliage:
                if (Physics.Raycast(position, forward, out var hit, maxDistance, _foliageLayerMask, QueryTriggerInteraction.Collide))
                {
                    _opticFocusDistance = hit.distance;
                    if (hit.distance > 2f && !TrackTarget(hit) && hit.collider.gameObject.layer == _foliageLayer
                        && Physics.Raycast(hit.point, forward, out var foliageHit, maxDistance - hit.distance, _highLayerMask, QueryTriggerInteraction.Ignore))
                    {
                        TrackTarget(foliageHit);
                    }
                }

                UpdateTrackedFocus(position, forward);
                break;
        }
    }

    private static bool TrackTarget(RaycastHit hit)
    {
        if (hit.collider.gameObject.layer != _hitColliderLayer)
        {
            return false;
        }

        _targetCollider = hit.collider.transform;
        _targetLocal = _targetCollider.InverseTransformPoint(hit.point);
        return true;
    }

    private static void UpdateTrackedFocus(Vector3 position, Vector3 forward)
    {
        if (_targetCollider == null)
        {
            return;
        }

        var offset = _targetCollider.TransformPoint(_targetLocal) - position;
        var forwardDistance = Vector3.Dot(offset, forward);
        var distanceFromRay = (offset - forward * forwardDistance).magnitude;
        if (forwardDistance < 1f || distanceFromRay > AmandsGraphicsPlugin.OpticDOFTargetDistance.Value / 100f)
        {
            _targetCollider = null;
        }
        else
        {
            _opticFocusDistance = offset.magnitude;
        }
    }

    private static bool IsOpticAiming(float minimumZoom, EDepthOfField mode)
    {
        if (mode == EDepthOfField.Off || !_opticRendering || _opticCamera == null || !_opticCamera.gameObject.activeInHierarchy || Player == null || Player.IsLooking)
        {
            return false;
        }

        var weapon = Player.ProceduralWeaponAnimation;
        return weapon != null && weapon.IsAiming && weapon.CurrentAimingMod != null
            && weapon.CurrentAimingMod.GetRealOpticZoom() > minimumZoom - 0.1f
            && (mode != EDepthOfField.HoldingBreathOnly || Player.Physical.HoldingBreath);
    }

    private void ApplyWeaponDepthOfField()
    {
        if (!GraphicsMode || !WeaponBlurEnabled || _weaponDepthOfField == null)
        {
            return;
        }

        _weaponState = GetWeaponState();
        var speed = AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
        switch (_weaponState)
        {
            case EWeaponDepthOfFieldState.Off:
                SmoothWeaponBlur(0.01f, 0.01f, speed * 2f);
                break;
            case EWeaponDepthOfFieldState.Weapon:
                SmoothWeaponBlur(AmandsGraphicsPlugin.WeaponDOFWeaponFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFWeaponMaxBlurSize.Value, speed);
                break;
            case EWeaponDepthOfFieldState.IronSight:
                SmoothWeaponBlur(AmandsGraphicsPlugin.WeaponDOFIronSightFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFIronSightMaxBlurSize.Value, speed);
                break;
            case EWeaponDepthOfFieldState.Sight:
                SmoothWeaponBlur(AmandsGraphicsPlugin.WeaponDOFSightFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFSightMaxBlurSize.Value, speed);
                break;
            case EWeaponDepthOfFieldState.NVG:
                SmoothWeaponBlur(AmandsGraphicsPlugin.WeaponDOFNVGFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFNVGMaxBlurSize.Value, speed);
                break;
        }

        // The game writes its own values when the player aims, so these are applied every frame
        var settings = _weaponDepthOfField.VolumeValue.Baseline;
        settings.Enabled = _weaponState != EWeaponDepthOfFieldState.Off;
        settings.FocusDistance = _weaponFocalLength;
        settings.FocusRange = Mathf.Clamp(_defaultWeaponDepthOfField.FocusRange, 0f, 2f);
        settings.Aperture = AmandsGraphicsPlugin.WeaponDOFAperture.Value;
        settings.MaxBlur = _weaponMaxBlurSize;
        _weaponDepthOfField.VolumeValue.Baseline = settings;
        _weaponDepthOfField.BlurSampleCount = AmandsGraphicsPlugin.WeaponDOFBlurSampleCount.Value;
    }

    private static void SmoothWeaponBlur(float focalLength, float maxBlurSize, float speed)
    {
        _weaponFocalLength = PhysicalDepthOfField.Smooth(_weaponFocalLength, focalLength, speed, Time.deltaTime);
        _weaponMaxBlurSize = PhysicalDepthOfField.Smooth(_weaponMaxBlurSize, maxBlurSize, speed, Time.deltaTime);
    }

    private static EWeaponDepthOfFieldState GetWeaponState()
    {
        if (_surroundEnabled || (UIBlurEnabled && CameraClassBlur))
        {
            return EWeaponDepthOfFieldState.Off;
        }

        if (NVG)
        {
            return EWeaponDepthOfFieldState.NVG;
        }

        var weapon = Player == null ? null : Player.ProceduralWeaponAnimation;
        if (weapon == null || !weapon.IsAiming)
        {
            return EWeaponDepthOfFieldState.Weapon;
        }

        var scope = weapon.CurrentScope;
        return scope != null && scope.ScopePrefabCache != null && scope.Mod != null ? EWeaponDepthOfFieldState.Sight : EWeaponDepthOfFieldState.IronSight;
    }

    private static void RestoreWeaponDepthOfField()
    {
        if (_weaponDepthOfField == null)
        {
            return;
        }

        _weaponDepthOfField.VolumeValue.Baseline = _defaultWeaponDepthOfField;
        _weaponDepthOfField.BlurSampleCount = _defaultWeaponBlurSampleCount;
    }

    private static void ResetDepthOfField()
    {
        _surroundEnabled = false;
        _surroundAnimation = 0f;
        _uiAnimation = 0f;
        _opticAnimation = 0f;
        DisableBlur(_surroundDepthOfField);
        DisableBlur(_opticDepthOfField);
        RestoreWeaponDepthOfField();
    }

    private static void DisableBlur(PhysicalDepthOfField depthOfField)
    {
        if (depthOfField == null)
        {
            return;
        }

        depthOfField.Enabled = false;
        depthOfField.Apply();
    }
}
