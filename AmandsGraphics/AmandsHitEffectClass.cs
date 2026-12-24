using UnityEngine;

namespace AmandsGraphics;

public sealed class AmandsHitEffectClass : MonoBehaviour
{
    public AmandsHitEffectClass(IntPtr pointer) : base(pointer)
    {
    }

    public void Update()
    {
        if (AmandsGraphicsClass.ChromaticAberrationAnimation > 0f)
        {
            AmandsGraphicsClass.ChromaticAberrationAnimation -= Time.deltaTime / AmandsGraphicsPlugin.HitCASpeed.Value;
            AmandsGraphicsPlugin.AmandsGraphicsClass.SetChromaticAberration(
                Mathf.Lerp(0f, AmandsGraphicsClass.ChromaticAberrationIntensity, AmandsGraphicsClass.ChromaticAberrationAnimation));
        }
    }
}
