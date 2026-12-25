using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

namespace AmandsGraphics;

internal static class RenderStackExtensions
{
    extension(CameraRenderer renderer)
    {
        public T FindEffect<T>() where T : Il2CppObjectBase
        {
            var effects = renderer._imageEffects._imageEffects;
            for (var i = 0; i < effects.Count; i++)
            {
                var effect = ((Il2CppObjectBase)(object)effects[i]).TryCast<T>();
                if (effect != null)
                {
                    return effect;
                }
            }

            return null;
        }

        public T FindFeatureRenderer<T>() where T : Il2CppObjectBase
        {
            var renderers = renderer._renderers;
            for (var i = 0; i < renderers.Count; i++)
            {
                var feature = ((Il2CppObjectBase)(object)renderers[i]).TryCast<T>();
                if (feature != null)
                {
                    return feature;
                }
            }

            return null;
        }

        public void InsertEffect(int index, IImageEffect effect)
        {
            var effects = renderer._imageEffects;
            // The game finds an effect by its type and remembers the result.
            // Looking it up first keeps the game on its own effect instead of the one added here.
            effects.Get(((Il2CppObjectBase)(object)effect).ObjectClassType());
            effects._imageEffects.Insert(index, effect);
        }

        public void RemoveEffect(Il2CppObjectBase effect)
        {
            var effects = renderer._imageEffects._imageEffects;
            for (var i = effects.Count - 1; i >= 0; i--)
            {
                if (((Il2CppObjectBase)(object)effects[i]).IsSame(effect))
                {
                    var removed = effects[i];
                    effects.RemoveAt(i);
                    removed.Dispose();
                }
            }
        }

        public int IndexOfEffect<T>() where T : Il2CppObjectBase
        {
            var effects = renderer._imageEffects._imageEffects;
            for (var i = 0; i < effects.Count; i++)
            {
                if (((Il2CppObjectBase)(object)effects[i]).TryCast<T>() != null)
                {
                    return i;
                }
            }

            return -1;
        }
    }

    extension(RenderStack stack)
    {
        public T FindFeature<T>() where T : Il2CppObjectBase
        {
            var features = stack._features._features;
            for (var i = 0; i < features.Count; i++)
            {
                var feature = ((Il2CppObjectBase)(object)features[i]).TryCast<T>();
                if (feature != null)
                {
                    return feature;
                }
            }

            return null;
        }

        public T FindEffectProfile<T>() where T : ImageEffectProfileBase
        {
            var profiles = stack.Profile._imageEffects;
            for (var i = 0; i < profiles.Count; i++)
            {
                var profile = profiles[i].TryCast<T>();
                if (profile != null)
                {
                    return profile;
                }
            }

            return null;
        }
    }

    extension(Il2CppObjectBase value)
    {
        public bool IsSame(Il2CppObjectBase other)
        {
            return (value == null ? IntPtr.Zero : value.Pointer) == (other == null ? IntPtr.Zero : other.Pointer);
        }

        private Il2CppSystem.Type ObjectClassType()
        {
            return Il2CppType.TypeFromPointer(IL2CPP.il2cpp_object_get_class(value.Pointer));
        }
    }
}
