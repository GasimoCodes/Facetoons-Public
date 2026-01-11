# Extending FaceToons for Blend-shapes, Custom Frames, Logic or Shaders
Some workflows might require having more data associated with frames such as BlendShape values, more textures for custom shaders or any kind of data/logic. This is supported by FaceToons and is, in fact, the way **Multi-Angle Mouth** workflow was done.

## Extending Frames
1) Inherit from `FT_FrameMouth`/`FT_FrameMouthMA`, or Eye Frame's equivalent (recommended) or inherit `FT_FrameBase` (super advanced).
2) Include any additional data, variables or logic needed.
3) Override the ``public Texture2D[] GetTextures()``. This method MUST return all textures used by the frame.
4) Ensure that textures which are solely used in a TextureArray are excluded from build using #if UNITY_EDITOR. 

> When in doubt, check the documented source code implementation of `FT_FrameMouthMA` to see a customized frame.

```csharp
    public class FT_EyeCoverFrame : FT_FrameBase
    {

        // Prevents this texture from being included in builds.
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

1. **Inherit from `FT_FrameCollectionBase<T>`**  
   Replace `T` with your Frame type.

2. **Override `CollectFramesEditor()`**  
   Implement `public List<Texture2D> CollectFramesEditor()` (Editor-only). This method should iterate over your frames and collect textures to be packed into a `TextureArray`.

> **Note:** The order of `CollectFramesEditor()` is crucial since it determines how textures are addressed during runtime. The first texture is used for generating asset previews in the Editor.

### Example Texture Packing for `MouthDoubleCollection`
Assuming `i` is the index of a frame in the collection:
- `[i * 2]` - Mouth Color Texture (Front)
- `[i * 2 + 1]` - Mouth Color Texture (Side)



## Customizing Mouth Animators/Renderers

1. **Extend an Existing Mouth Animator**  
   Inherit from a provided implementation like `MouthAnimatorSingle`, or create one from scratch using `MouthAnimatorBase<T>` where `T` is your Frame type.

2. **Implement Frame Application Logic**  
   Override and customize the `public void SetSpriteIndex(int index)` method for your use case.

3. **Optional: Create a Custom Renderer**  
   If additional rendering functionality is needed, create a script that implements `IMouthRenderer`.

> **Tip:** Refer to the source code of `MouthAnimatorSingle` or `MouthAnimatorDouble` as a starting point for understanding the implementation.



## Custom Eye Shaders

FaceToons’ Eye Shader is built using ShaderGraph subgraphs for flexibility and customization:

1. **EyeUVs Subgraph**  
   Handles UV mapping for the Iris layer, enabling features like iris movement, mirroring, and cross-eyed effects.

2. **FT_EyeShader Subgraph**  
   Manages the construction and blending process for the entire eye.

### Extending FT_EyeShader

The `FT_EyeShader` subgraph includes a eye mask map (**0:** Skin, **1:** Inner Eye)  
You can leverage this mask to apply custom effects like specular, occlusion, metallic, or other textures without modifying the base shader.

![Custom Shader Example](../images/CustomSG.PNG)  
*In this example, the Specular field was added using FT_EyeShader without altering the original graph.*

---

### Creating a Custom Eye Shader

FaceToons supports any shader that adheres to the expected input naming conventions. For convenience, you can integrate the **EyeUVs** subgraph to bypass manual handling of features like iris angling, looking around, mirroring, and cross-eyed effects.

![Iris Subgraph Example](../images/IrisSG.PNG)  
*The EyeUVs node simplifies iris transformations, saving time and reducing complexity.*
