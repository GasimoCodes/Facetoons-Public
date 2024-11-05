# Extending FaceToons for Blend-shapes, Custom Frames, Logic or Shaders
Some workflows might require having more data associated with frames such as BlendShape values, more textures for custom shaders or any kind of data/logic. This is supported by FaceToons and is, in fact, the way **Multi-Angle Mouth** workflow was done.

## Extending Frames
1) Inherit from `FT_FrameMouth` (recommended), `FT_FrameMouthMA` or `FT_FrameBase` (super advanced).
2) Override the ``public Texture2D[] GetTextures()``. This method MUST return all textures used by the frame.
3) Include any additional data, variables or logic needed.
4) Ensure that textures which are solely used in a TextureArray are excluded from build using #if UNITY_EDITOR. 

> When in doubt, check the documented source code implementation of `FT_FrameMouthMA` to see a customized frame.

```csharp
    public class FT_EyeCoverFrame : FT_FrameBase
    {

        // Prevents this texture from being used in builds.
#if UNITY_EDITOR
        public Texture2D texture;
#endif
        
        public override Texture2D[] GetTextures()
        {

#if UNITY_EDITOR 
            return new Texture2D[] { texture };
#else
            return new Texture2D[] { };
#endif

        }
    }
```

## Creating Collections
1) Inherit from `FT_FrameCollectionBase<T>` where `T` is your Frame type.
2) Override  `public List<Texture2D> CollectFramesEditor()` (editor only!), which iterates over frames and collects textures to be used for the TextureArray.

## Customizing MouthAnimators/Renderers
1) Inherit from an existing MouthAnimator implementation or (advanced) ``MouthAnimatorBase<T>`` where `T` is your frame type.
2) Override and implement custom logic for Frame application. ``public void SetSpriteIndex(int index)``
2) If you opt to use a renderer, create renderer script which implements `IMouthRenderer`.

> When in doubt, check the documented source code implementation of `MouthAnimatorSingle` or `MouthAnimatorDouble`.

