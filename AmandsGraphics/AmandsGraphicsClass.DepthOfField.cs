using AmandsGraphics.Enums;
using EFT.CameraControl;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace AmandsGraphics;

public partial class AmandsGraphicsClass
{
    private bool opticRendering;
    private OpticSight activeOpticSight;

    private void RefreshOpticState()
    {
        var optics = CameraManager.Instance?.OpticCameraManager;
        opticRendering = optics != null && optics.IsAnyOpticCameraRendering;
        if (optics?.Camera != null)
            ActivateAmandsOpticDepthOfField(optics.Camera.gameObject);

        // Read the optic the game is aiming with. The last optic camera to enable can belong to another weapon.
        var sight = optics?.CurrentOpticSight;
        if (sight != activeOpticSight)
        {
            activeOpticSight = sight;
            TargetCollider = null;
            OpticDOFAnimation = 0f;
            OpticDOFFocusDistance = AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value;
            OpticDOFFocusDistanceAnimation = OpticDOFFocusDistance;
        }
        backLens = sight == null ? null : sight.LensRenderer != null ? sight.LensRenderer.transform : sight.ScopeTransform;
        SurroundDepthOfFieldFocusDistance = FPSCameraCamera != null && backLens != null
            ? Mathf.Clamp(Vector3.Distance(FPSCameraCamera.transform.position, backLens.position), 0.001f, 1f)
            : 0.1f;

        var weapon = Player != null ? Player.ProceduralWeaponAnimation : null;
        var scope = weapon != null && weapon.ScopeAimTransforms.Count > 0 ? weapon.CurrentScope : null;
        aimingMode = scope != null && scope.ScopePrefabCache != null && scope.Mod != null ? EAimingMode.Sight : EAimingMode.IronSight;
    }

    private bool IsOpticAiming(float minimumZoom, EDepthOfField mode)
    {
        return GraphicsMode && opticRendering && OpticCamera != null && OpticCamera.activeInHierarchy
            && Player != null && !Player.IsLooking && Player.ProceduralWeaponAnimation != null
            && Player.ProceduralWeaponAnimation.IsAiming && Player.ProceduralWeaponAnimation.CurrentAimingMod != null
            && Player.ProceduralWeaponAnimation.CurrentAimingMod.GetCurrentOpticZoom() > minimumZoom - 0.1f
            && (mode != EDepthOfField.HoldingBreathOnly || HoldingBreath);
    }

    internal void MaintainWeaponDepthOfField()
    {
        if (IsCameraReady && GraphicsMode && AmandsGraphicsPlugin.WeaponDepthOfField.Value != EWeaponDepthOfField.Off && FPSCameraWeaponDepthOfField != null)
            FPSCameraWeaponDepthOfField.enabled = weaponDepthOfFieldState != EWeaponDepthOfFieldState.Off;
    }

    private void UpdateTrackedFocus()
    {
        if (TargetCollider == null || OpticCamera == null) return;
        Vector3 offset = TargetCollider.TransformPoint(TargetLocal) - OpticCamera.transform.position;
        float forwardDistance = Vector3.Dot(offset, OpticCamera.transform.forward);
        float distanceFromRay = (offset - OpticCamera.transform.forward * forwardDistance).magnitude;
        if (forwardDistance < 1f || distanceFromRay > AmandsGraphicsPlugin.OpticDOFTargetDistance.Value / 100f)
            TargetCollider = null;
        else
            OpticDOFFocusDistance = offset.magnitude;
    }
}
