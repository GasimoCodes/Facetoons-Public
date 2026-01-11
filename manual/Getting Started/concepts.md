# Basic Concepts
FaceToons is a tool that enables modular, procedural, and artist-driven facial animation for cartoony characters, directly within Unity’s Editor. It integrates with Unity Timeline or custom scripts for both gameplay and cutscenes.

## Timeline

![Timeline Image](../../images/EyeTrack.PNG)

- Animations can be layered and overridden. (Bottom layers override layers above)
- Procedural animations are driven by C# states, producing ambient behaviors such as automatic blinking, eye movements, and eye twitches.
- Manual animations can override procedural ones, allowing for control over specific actions like blinking, changing facial expressions, looking at positions etc.

![Timeline Image](../../images/Overrides.png)

## Components
### Eye Animator

The [Eye Animator](../Eyes/eyeanimator.md) handles the mapping of incoming values, such as look-at positions and appearance, directly to the shader.

![Eye Animator](../../images/EyeAnimatorReference.png)

### Mouth Animator / MouthRenderer

The [Mouth Animator](../Mouth/mouthanimator.md) manages the mapping and rendering of [mouth shapes](../Mouth/mouthshapes.md). The actual rendering method (e.g., projection, material properties) is controlled by the [MouthRenderer](../Mouth/mouthrenderer.md) component.

![Mouth Animator](../../images/MouthAnimatorReference.png)


## Assets

FaceToons operates through an abstraction layer, organizing textures into frames, collections, and sets, rather than working directly with textures.

### Frame
A frame represents a single pose for a particular layer, along with any associated values.

### Collection
A collection groups frames of the same type by expression (angry blinks, mouth shapes for whispering...). Since these frames are frequently switched, they are optimized by baking them into a single TextureArray.

![Diagram](../../images/DiagramLayering.png)

### Set
A set is a preset containing a combination of frames and collections for a particular mood. For example, an eye set might include frames for constructing the left and right eyes, along with a collection for blinks.

![EyeSet](../../images/EyeSetSample.png)