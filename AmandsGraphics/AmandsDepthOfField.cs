using AmandsGraphics.Enums;
using EFT;
using EFT.Animations;
using EFT.CameraControl;
using EFT.InventoryLogic;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.DepthOfFieldStructure;
using UnityEngine;
using DepthOfField = RenderStackStructure.ImageEffects.DepthOfFieldStructure.DepthOfField;

namespace AmandsGraphics;

/// <summary>
/// The depth of field around the player's own weapon, around and inside of scopes and behind menus.
/// It belongs to one camera and gets created again together with it.
/// </summary>
internal sealed class AmandsDepthOfField
{
    // The bokeh depth of field of the PostProcessing stack assumed this film height at a resolution of 1080 lines
    private const float FilmHeight = 0.024f;
    private const float MaxCircleOfConfusion = 0.05f;

    private readonly CameraRenderer _mainRenderer;
    private readonly CameraManagerRs _cameraManager;

    // The game's own effect, it is used for the weapon
    private readonly DepthOfField _weapon;
    private readonly DepthOfFieldSettings _defaultWeapon;
    private readonly EBlurSampleCount _defaultWeaponSampleCount;
    private EWeaponDepthOfFieldState _weaponState;
    private float _weaponFocalLength;
    private float _weaponMaxBlurSize;

    // Second effect on the main camera, for everything around a scope and behind menus
    private DepthOfField _surround;
    private bool _surroundActive;
    private float _surroundAnimation;
    private float _menuAnimation;

    // Effect on the camera that draws the picture inside of scopes
    private DepthOfField _optic;
    private CameraRenderer _opticRenderer;
    private float _opticAnimation;
    private float _opticFocusDistance;
    private float _opticFocusDistanceAnimation;
    private Transform _target;
    private Vector3 _targetPoint;
    private AnimationCurve _opticApertureByZoom;
    private float _opticAperture;

    private OpticSight _opticSight;
    private Transform _backLens;
    private SightComponent _sight;

    private readonly int _hitColliderLayer = LayerMask.NameToLayer("HitCollider");
    private readonly int _foliageLayer = LayerMask.NameToLayer("Foliage");
    private readonly int _lowMask = LayerMask.GetMask("Terrain", "LowPolyCollider", "HitCollider");
    private readonly int _highMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider");
    private readonly int _foliageMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider", "Foliage");

    public AmandsDepthOfField(CameraRenderer mainRenderer, CameraManagerRs cameraManager)
    {
        _mainRenderer = mainRenderer;
        _cameraManager = cameraManager;
        _weapon = RenderStackHelper.FindEffect<DepthOfField>(mainRenderer);

        if (_weapon != null)
        {
            _defaultWeapon = _weapon.VolumeValue.Baseline;
            _defaultWeaponSampleCount = _weapon.BlurSampleCount;
        }
    }

    /// <summary>
    /// Creates the effects that are enabled in the settings and applies the values that don't change while playing.
    /// </summary>
    public void ApplySettings()
    {
        if (_surround == null && (AmandsGraphicsPlugin.SurroundDepthOfField.Value != EDepthOfField.Off
            || AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off))
        {
            _surround = Create(_mainRenderer, _weapon);
        }

        _opticApertureByZoom = new AnimationCurve(new Keyframe[]
        {
            new(1f, AmandsGraphicsPlugin.OpticDOFAperture1x.Value),
            new(2f, AmandsGraphicsPlugin.OpticDOFAperture2x.Value),
            new(4f, AmandsGraphicsPlugin.OpticDOFAperture4x.Value),
            new(6f, AmandsGraphicsPlugin.OpticDOFAperture6x.Value)
        });
    }

    /// <summary>
    /// Has to run every frame, after the game has moved the weapon and the camera.
    /// </summary>
    public void Update(Player player, bool graphicsMode)
    {
        UpdateOpticSight();
        UpdateSurround(player);
        UpdateOptic(player);

        if (graphicsMode)
        {
            UpdateWeapon(player);
        }
    }

    /// <summary>
    /// Returns the weapon to the depth of field of the game.
    /// </summary>
    public void ResetWeapon()
    {
        if (_weapon == null)
        {
            return;
        }

        _weapon.VolumeValue.Baseline = _defaultWeapon;
        _weapon.BlurSampleCount = _defaultWeaponSampleCount;

        // The game uses other values with night vision, let it pick the ones that fit right now
        _cameraManager._effectController?._depthOfFieldController?.Apply(AmandsGraphicsClass.NVG);
    }

    private static DepthOfField Create(CameraRenderer renderer, DepthOfField existing)
    {
        var effect = new DepthOfField(renderer._imageEffects.Context, RenderStackHelper.FindEffectProfile<DepthOfFieldProfile>())
        {
            IsEnabled = false,
            BlurSampleCount = EBlurSampleCount.High
        };

        RenderStackHelper.InsertEffect(renderer, effect, existing);

        return effect;
    }

    /// <summary>
    /// Finds the lens and the sight component of the scope the player looks through.
    /// </summary>
    private void UpdateOpticSight()
    {
        var opticSight = _cameraManager._opticCameraManager?.CurrentOpticSight;

        if (opticSight == null || (_opticSight != null && _opticSight.Pointer == opticSight.Pointer))
        {
            return;
        }

        _opticSight = opticSight;
        _backLens = null;

        for (var i = 0; i < opticSight.transform.childCount; i++)
        {
            var child = opticSight.transform.GetChild(i);

            if (child.name.Contains("backLens"))
            {
                _backLens = child;
            }
        }

        if (_backLens == null && opticSight.LensRenderer != null)
        {
            _backLens = opticSight.LensRenderer.transform;
        }

        var visualControllers = opticSight.GetComponentInParent<SightModVisualControllers>();
        _sight = visualControllers != null ? visualControllers.SightMod : null;
    }

    private void UpdateSurround(Player player)
    {
        var surround = AmandsGraphicsPlugin.SurroundDepthOfField.Value;
        var menu = AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off;

        _surroundActive = surround != EDepthOfField.Off && IsLookingThroughScope(player)
            && (surround != EDepthOfField.HoldingBreathOnly || player.Physical.HoldingBreath);

        if (_surround == null)
        {
            return;
        }

        Animate(ref _menuAnimation, menu && AmandsGraphicsClass.CameraClassBlur ? 1f : 0f, AmandsGraphicsPlugin.UIDOFSpeed.Value);
        Animate(ref _surroundAnimation, _surroundActive ? 1f : 0f, AmandsGraphicsPlugin.SurroundDOFSpeed.Value);

        if (_surroundAnimation <= 0.01f && _menuAnimation <= 0.01f)
        {
            _surround.IsEnabled = false;
            return;
        }

        var focusDistance = surround != EDepthOfField.Off && _backLens != null
            ? Mathf.Clamp(Vector3.Distance(_mainRenderer.Camera.transform.position, _backLens.position), 0.001f, 1f)
            : 0.1f;

        SetLens(
            _mainRenderer,
            _surround,
            AnimateSurround(focusDistance, AmandsGraphicsPlugin.UIDOFDistance.Value, focusDistance),
            AnimateSurround(
                AmandsGraphicsPlugin.SurroundDOFAperture.Value,
                AmandsGraphicsPlugin.UIDOFAperture.Value,
                AmandsGraphicsPlugin.SurroundDOFAperture.Value),
            AnimateSurround(
                AmandsGraphicsPlugin.SurroundDOFFocalLengthOff.Value,
                AmandsGraphicsPlugin.UIDOFFocalLength.Value,
                AmandsGraphicsPlugin.SurroundDOFFocalLength.Value),
            AmandsGraphicsPlugin.DOFKernelSize.Value);
    }

    private float AnimateSurround(float off, float menu, float surround)
    {
        return Mathf.Lerp(Mathf.Lerp(off, menu, _menuAnimation), surround, _surroundAnimation);
    }

    private bool IsLookingThroughScope(Player player)
    {
        if (player == null || player.IsLooking || player.ProceduralWeaponAnimation == null || !player.ProceduralWeaponAnimation.IsAiming)
        {
            return false;
        }

        var opticCamera = _cameraManager._opticCameraManager?.Camera;
        var aimingMod = player.ProceduralWeaponAnimation.CurrentAimingMod;

        return opticCamera != null && opticCamera.gameObject.activeSelf
            && aimingMod != null && _sight != null && aimingMod.Pointer == _sight.Pointer
            && aimingMod.SelectedScopeIndex == 0
            && aimingMod.GetCurrentOpticZoom() > AmandsGraphicsPlugin.SurroundDOFOpticZoom.Value - 0.1f;
    }

    private void UpdateOptic(Player player)
    {
        var mode = AmandsGraphicsPlugin.OpticDepthOfField.Value;

        if (mode == EDepthOfField.Off)
        {
            if (_optic != null)
            {
                _optic.IsEnabled = false;
            }

            return;
        }

        if (_optic == null)
        {
            _opticRenderer = RenderStackHelper.FindOpticRenderer();

            if (_opticRenderer == null)
            {
                return;
            }

            // First of all effects, the others distort the picture or draw the reticle
            _optic = Create(_opticRenderer, null);
        }

        var opticCamera = _cameraManager._opticCameraManager;
        var aimingMod = player != null && player.ProceduralWeaponAnimation != null
            ? player.ProceduralWeaponAnimation.CurrentAimingMod
            : null;
        var zoom = aimingMod?.GetCurrentOpticZoom() ?? 0f;
        var active = zoom > AmandsGraphicsPlugin.OpticDOFOpticZoom.Value - 0.1f
            && opticCamera?._thermalVisionController?.On != true
            && (mode != EDepthOfField.HoldingBreathOnly || player.Physical.HoldingBreath);

        if (active)
        {
            UpdateOpticFocusDistance(_opticRenderer.Camera.transform);
            _opticAperture = _opticApertureByZoom.Evaluate(zoom);
        }

        Animate(ref _opticAnimation, active ? 1f : 0f, AmandsGraphicsPlugin.OpticDOFSpeed.Value);
        Animate(ref _opticFocusDistanceAnimation, _opticFocusDistance, AmandsGraphicsPlugin.OpticDOFDistanceSpeed.Value);

        if (_opticAnimation <= 0.01f)
        {
            _optic.IsEnabled = false;
            return;
        }

        var focalLength = AmandsGraphicsPlugin.OpticDOFFocalLength.Value;

        if (AmandsGraphicsPlugin.OpticDOFFocalLengthMode.Value == EOpticDOFFocalLengthMode.Math)
        {
            focalLength = Mathf.Lerp(0f, Mathf.Sqrt(_opticFocusDistance + 10f) * focalLength, _opticAnimation);
        }

        SetLens(
            _opticRenderer,
            _optic,
            _opticFocusDistanceAnimation,
            _opticAperture,
            focalLength,
            AmandsGraphicsPlugin.OpticDOFKernelSize.Value);
    }

    /// <summary>
    /// Focuses on whatever is in the middle of the scope and stays on a person until the scope is moved away from them.
    /// </summary>
    private void UpdateOpticFocusDistance(Transform camera)
    {
        var quality = AmandsGraphicsPlugin.OpticDOFRaycastQuality.Value;
        var maxDistance = AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value;
        var position = camera.position;
        var forward = camera.forward;
        var mask = quality switch
        {
            ERaycastQuality.Low => _lowMask,
            ERaycastQuality.Foliage => _foliageMask,
            _ => _highMask
        };
        var triggers = quality == ERaycastQuality.Foliage ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore;

        if (Physics.Raycast(position, forward, out var hit, maxDistance, mask, triggers))
        {
            _opticFocusDistance = hit.distance;

            if (quality != ERaycastQuality.Low && hit.distance > 2f)
            {
                var layer = hit.collider.gameObject.layer;

                if (layer == _hitColliderLayer)
                {
                    SetTarget(hit);
                }
                else if (layer == _foliageLayer
                    && Physics.Raycast(
                        hit.point, forward, out var behind, maxDistance - hit.distance, _highMask, QueryTriggerInteraction.Ignore)
                    && behind.collider.gameObject.layer == _hitColliderLayer)
                {
                    SetTarget(behind);
                }
            }
        }

        if (quality == ERaycastQuality.Low || _target == null)
        {
            return;
        }

        var toTarget = _target.TransformPoint(_targetPoint) - position;
        var targetDistance = toTarget.magnitude;
        var offset = Mathf.Abs(Mathf.Tan(Vector3.Angle(toTarget, forward) * Mathf.Deg2Rad) * targetDistance);

        _opticFocusDistance = targetDistance;

        if (offset > AmandsGraphicsPlugin.OpticDOFTargetDistance.Value / 100f || targetDistance < 1f)
        {
            _target = null;
        }
    }

    private void SetTarget(RaycastHit hit)
    {
        _target = hit.collider.transform;
        _targetPoint = _target.InverseTransformPoint(hit.point);
    }

    private void UpdateWeapon(Player player)
    {
        if (_weapon == null)
        {
            return;
        }

        if (AmandsGraphicsPlugin.WeaponDepthOfField.Value == EWeaponDepthOfField.Off)
        {
            _weapon.IsEnabled = false;
            return;
        }

        _weaponState = GetWeaponState(player);

        var speed = AmandsGraphicsPlugin.WeaponDOFSpeed.Value;

        switch (_weaponState)
        {
            case EWeaponDepthOfFieldState.Off:
                AnimateWeapon(0.01f, 0.01f, speed * 2f);
                break;
            case EWeaponDepthOfFieldState.Weapon:
                AnimateWeapon(
                    AmandsGraphicsPlugin.WeaponDOFWeaponFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFWeaponMaxBlurSize.Value, speed);
                break;
            case EWeaponDepthOfFieldState.IronSight:
                AnimateWeapon(
                    AmandsGraphicsPlugin.WeaponDOFIronSightFocalLength.Value,
                    AmandsGraphicsPlugin.WeaponDOFIronSightMaxBlurSize.Value,
                    speed);
                break;
            case EWeaponDepthOfFieldState.Sight:
                AnimateWeapon(
                    AmandsGraphicsPlugin.WeaponDOFSightFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFSightMaxBlurSize.Value, speed);
                break;
            case EWeaponDepthOfFieldState.NVG:
                AnimateWeapon(
                    AmandsGraphicsPlugin.WeaponDOFNVGFocalLength.Value, AmandsGraphicsPlugin.WeaponDOFNVGMaxBlurSize.Value, speed);
                break;
        }

        // The game changes its depth of field whenever the field of view or the night vision changes, so all values are written again
        var settings = _weapon.VolumeValue.Baseline;
        settings.Enabled = true;
        settings.FocusDistance = _weaponFocalLength;
        settings.FocusRange = 2f;
        settings.Aperture = AmandsGraphicsPlugin.WeaponDOFAperture.Value;
        settings.MaxBlur = _weaponMaxBlurSize;
        _weapon.VolumeValue.Baseline = settings;
        _weapon.BlurSampleCount = AmandsGraphicsPlugin.WeaponDOFBlurSampleCount.Value;
    }

    private EWeaponDepthOfFieldState GetWeaponState(Player player)
    {
        if (_surroundActive || (AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off && AmandsGraphicsClass.CameraClassBlur))
        {
            return EWeaponDepthOfFieldState.Off;
        }

        if (AmandsGraphicsClass.NVG)
        {
            return EWeaponDepthOfFieldState.NVG;
        }

        if (player == null || player.ProceduralWeaponAnimation == null || !player.ProceduralWeaponAnimation.IsAiming)
        {
            return EWeaponDepthOfFieldState.Weapon;
        }

        return GetAimingMode(player.ProceduralWeaponAnimation) == EAimingMode.Sight
            ? EWeaponDepthOfFieldState.Sight
            : EWeaponDepthOfFieldState.IronSight;
    }

    private static EAimingMode GetAimingMode(ProceduralWeaponAnimation animation)
    {
        var scope = animation.CurrentScope;

        return scope != null && scope.ScopePrefabCache != null && scope.Mod != null && scope.Mod.SelectedScopeIndex == 0
            ? EAimingMode.Sight
            : EAimingMode.IronSight;
    }

    private void AnimateWeapon(float focalLength, float maxBlurSize, float speed)
    {
        Animate(ref _weaponFocalLength, focalLength, speed);
        Animate(ref _weaponMaxBlurSize, maxBlurSize, speed);
    }

    private static void Animate(ref float value, float target, float speed)
    {
        value = Mathf.Lerp(value, target, Time.deltaTime * speed);
    }

    /// <summary>
    /// Converts the camera lens the settings describe to the depth of field of the game, which only knows a blur strength and a blur size.
    /// </summary>
    /// <param name="renderer">Camera of the effect</param>
    /// <param name="effect">Effect to change</param>
    /// <param name="focusDistance">Distance of the sharp picture in meters</param>
    /// <param name="aperture">F-number of the lens</param>
    /// <param name="focalLength">Focal length of the lens in millimeters</param>
    /// <param name="kernelSize">Limits the size of the blur</param>
    private static void SetLens(
        CameraRenderer renderer, DepthOfField effect, float focusDistance, float aperture, float focalLength, EKernelSize kernelSize)
    {
        var height = renderer._imageEffects.Context.GetTargetSize().y;
        var maxRadius = Mathf.Min(MaxCircleOfConfusion, ((int) kernelSize * 4f + 6f) / height);
        var length = focalLength / 1000f;
        var distance = Mathf.Max(focusDistance, length);
        var filmHeight = FilmHeight * (height / 1080f);
        var radius = length * length / (aperture * Mathf.Max(distance - length, 0.00001f) * filmHeight * 2f);

        var settings = effect.VolumeValue.Baseline;
        settings.Enabled = true;
        settings.FocusDistance = distance;
        settings.FocusRange = 0f;
        settings.Aperture = 10f * radius / maxRadius;
        settings.MaxBlur = maxRadius * height / 2f; // the game counts in pixels of half the resolution
        settings.NearBlur = true;
        effect.VolumeValue.Baseline = settings;
    }
}
