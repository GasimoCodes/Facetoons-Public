# Frames and Collection Assets

Mouth poses in FaceToons are defined through **Frames** and organized into **Collections**. Frames represent individual mouth shapes, while Collections group these frames together and bake them into optimized TextureArrays for efficient rendering.

## Mouth Frame
A **Mouth Frame** contains a single texture for a specific mouth pose, typically viewed from the front angle. Each frame defines one discrete mouth shape.

## Mouth Collection
A **Mouth Collection** groups several Frames that are commonly used together, allowing for easy switching between related expressions. The first 9 frames in any Collection are reserved for the standard [Mouth Shapes](./mouthshapes.md), corresponding to indices 0-8, covering shapes Ⓐ through Ⓧ. Additional frames can be added beyond index 8 to support custom expressions.

## Multi-Angle Mouth Frames and Collections
Some characters require different mouth textures when viewed from various angles. For these cases, FaceToons offers **Multi-Angle Mouth Frames** and **Multi-Angle Mouth Collections**.

- A **Multi-Angle Frame** includes an additional texture field for a side-view (right-facing) version of the mouth pose.
- At runtime, the Mouth Animator mirrors the side-view texture for left-facing angles, achieving a consistent mouth appearance from multiple perspectives.

### Indexing and Compatibility
Multi-angle mouth frames and collections work the same as their single-angle counterparts, with identical indexing conventions. This compatibility allows animation and timeline data to be freely exchanged between single and multi-angle setups, making it easy to upgrade a character to multi-angle support at any point without losing previous work.
