# Troubleshooting
List of common issues and solutions with FaceToons. If any error persists, feel free to contact me.


## Shader Issues
#### FaceToon materials are pink after upgrade
Re-save or reimport the facetoons shadergraph file.

#### FaceToon materials are pink or fail to compile
Check that you are using a supported render-pipeline. If not, you may need to modify the ShaderGraph to add support by adding an RP target to the Master stack.

#### My Characters have weird iris positions or flipped eyes
Facetoon requires specific character setup. See the [Making Characters](./Making%20Characters/texturecreation.md) section of the documentation. Flipped eyes usually indicate wrong vertex colors, non-mirrored UVs. Alternatively check the [Eye Animator Troubleshooting Section](#my-character-iris-are-not-looking-at-the-lookat-position)

#### There are seams visible inbetween the eye layers (usually white jagged blocks between inner eye, emblem and cover textures)
Textures loose alpha precision when compressed or mip-mapped. This is normal and can be mitigated by using texture dillation (recommended, no quality loss) or changing filter mode to point. See more in the ["Authoring Textures"](https://gasimo.dev/FaceToons/manual/Making%20Characters/texturecreation.html) section of the documentation.

## Timeline Issues
#### LipSync window does not bake animations onto the track and throws null in console
Repeat the process but keep the Timeline window you are baking the animation for open (do not close it, change to a different timeline or make modifications while the LipSync window is open).

#### LipSync window shows an error dialog
Errors are usually thrown by the rhubarb process. Read the error and try to troubleshoot it. It usually revolves around unsupported or unreadable audio files. For reference and supported formats, see the [Rhubarb Documentation](https://github.com/DanielSWolf/rhubarb-lip-sync). If you believe the error is caused by FaceToons, please contact me and include the full error or project files. 
> Do note that audio files outside of the Assets/ folder may not be reachable.

## Components

### Eye Animator

#### My character iris are **not** looking at the **lookAt** position.
Ensure that the [EyeObjectReference](./Eyes/eyeanimator.md) was assigned and sits exactly between both eyes and it's Z-positive direction (blue arrow) is aligned with the face direction. The transform is used to calibrate the eye direction.