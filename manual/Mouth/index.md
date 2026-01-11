# Introduction
Different characters may have distinct requirements for rendering mouth shapes, so FaceToons separates the roles into the **Mouth Animator** and **Mouth Renderer** components. This is done to reduce code duplication between multiple Render Pipeline implementations. FaceToons includes several ready-to-use components designed to accommodate most character workflows. Mouth animations are driven either by the [Mouth Track](../Timeline/mouthtrack.md) or by scripts.

## Mouth Animator
The Mouth Animator translates animation requests from external sources (like the Mouth Track), caches them, and passes them to the Mouth Renderer(s) for final rendering. It may also process custom logic like blend-shape applying. For more details, refer to the [Mouth Animator documentation](#mouthanimator).

![Mouth Animator](../../images/MouthAnimatorReference.png)

## Mouth Renderer
The Mouth Renderer is the implementation responsible for rendering the final mouth shape, as directed by the Mouth Animator. In material-based workflows, the Mouth Renderer applies texture and index variables directly to the shader. In decal workflows it applies values to the decal system and so on. For more information refer to the [Mouth Renderer](../Mouth/mouthrenderer.md) page.
