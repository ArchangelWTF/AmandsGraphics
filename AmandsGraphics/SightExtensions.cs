using EFT.InventoryLogic;
using UnityEngine;

namespace AmandsGraphics;

internal static class SightExtensions
{
    extension(SightComponent sight)
    {
        // GetCurrentOpticZoom stays at the first listed zoom on scopes with variable zoom
        public float GetRealOpticZoom()
        {
            var optic = sight.AdjustableOpticData;
            var minimumZoom = sight.GetMinOpticZoom();
            var maximumZoom = sight.GetMaxOpticZoom();
            if (!optic.IsAdjustableOptic || maximumZoom <= minimumZoom)
            {
                return sight.GetCurrentOpticZoom();
            }

            // ScopeZoomValue is a field of view and stays 0 until the scope is used for the first time
            var fieldOfView = sight.ScopeZoomValue;
            if (fieldOfView <= 0f)
            {
                return minimumZoom;
            }

            var range = optic.MinMaxFov;
            return Mathf.Lerp(minimumZoom, maximumZoom, Mathf.InverseLerp(1f / range.x, 1f / range.y, 1f / fieldOfView));
        }
    }
}
