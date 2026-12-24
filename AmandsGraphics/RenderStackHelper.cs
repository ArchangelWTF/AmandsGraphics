using Il2CppInterop.Runtime.InteropTypes;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

namespace AmandsGraphics;

/// <summary>
/// Access to RenderStack, the renderer that replaced the camera components and the PostProcessing stack of EFT.
/// Every camera has its own list of image effects, which are drawn in the order of that list.
/// </summary>
internal static class RenderStackHelper
{
    /// <summary>
    /// The renderer of the player camera, null while there is no raid or hideout.
    /// </summary>
    public static CameraRenderer FindMainRenderer()
    {
        return RenderStackInstance.IsInitialized
            ? RenderStackInstance.FindRenderer(RenderStackDataContainer.Instance.FpsCamera)
            : null;
    }

    /// <summary>
    /// The renderer of the camera that draws the picture inside of magnified scopes.
    /// </summary>
    public static CameraRenderer FindOpticRenderer()
    {
        return RenderStackInstance.IsInitialized
            ? RenderStackInstance.FindRenderer(RenderStackDataContainer.Instance.OpticCamera)
            : null;
    }

    public static T FindFeature<T>() where T : Il2CppObjectBase
    {
        return Find<IFeature, T>(RenderStackInstance.Instance._features._features);
    }

    public static T FindFeatureRenderer<T>(CameraRenderer renderer) where T : Il2CppObjectBase
    {
        return Find<IFeatureRenderer, T>(renderer._renderers);
    }

    public static T FindEffect<T>(CameraRenderer renderer) where T : Il2CppObjectBase
    {
        return Find<IImageEffect, T>(renderer._imageEffects._imageEffects);
    }

    /// <summary>
    /// Finds an effect by the name of its class, for classes C# can't refer to because the game has a type called ImageEffects as well.
    /// </summary>
    public static IImageEffect FindEffect(CameraRenderer renderer, string className)
    {
        var effects = renderer._imageEffects._imageEffects;

        for (var i = 0; i < effects.Count; i++)
        {
            if (effects[i].Cast<Il2CppSystem.Object>().GetIl2CppType().Name == className)
            {
                return effects[i];
            }
        }

        return null;
    }

    /// <summary>
    /// The asset the game creates its own instances of an effect from, it holds the shaders of the effect.
    /// </summary>
    public static T FindEffectProfile<T>() where T : Il2CppObjectBase
    {
        return Find<ImageEffectProfileBase, T>(RenderStackInstance.Instance._profile._imageEffects);
    }

    /// <summary>
    /// Adds an effect of the mod to a camera, which also disposes it together with its own effects.
    /// </summary>
    /// <param name="renderer">Camera to add the effect to</param>
    /// <param name="effect">Effect to add</param>
    /// <param name="existing">Effect to draw the new one after, null to draw it first</param>
    public static void InsertEffect(CameraRenderer renderer, Il2CppObjectBase effect, Il2CppObjectBase existing)
    {
        var effects = renderer._imageEffects._imageEffects;
        var index = 0;

        for (var i = 0; existing != null && i < effects.Count; i++)
        {
            if (effects[i].Pointer == existing.Pointer)
            {
                index = i + 1;
                break;
            }
        }

        effects.Insert(index, effect.Cast<IImageEffect>());
    }

    private static TResult Find<TItem, TResult>(Il2CppSystem.Collections.Generic.List<TItem> items)
        where TItem : IIl2CppObjectBase
        where TResult : Il2CppObjectBase
    {
        for (var i = 0; i < items.Count; i++)
        {
            var result = items[i]?.TryCast<TResult>();

            if (result != null)
            {
                return result;
            }
        }

        return null;
    }
}
