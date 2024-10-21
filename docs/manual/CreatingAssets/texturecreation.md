# Authoring Textures

The standard FaceToon eye rig consists of three main layers:

1. **Iris (Inner Eye)**:  
   The iris is the inner part of the eye. It can be as simple as a center dot with transparency (in which case, the background uses a solid color defined in the shader) or a full eye (in which case, the background uses the color from the texture).

2. **Emblem (Eye Surroundings)**:  
   This layer contains the skin and other features surrounding the eye. It overlays the iris and should leave transparent areas where the eye (color and iris) needs to remain visible.

3. **Cover (Eyelids & Accessories)**:  
   The cover layer is rendered on top of everything. It is primarily used for eyelids and accessories (like glasses), ensuring they stay visible above the eyes at all times.  
   
   **Reusability**: If you plan to reuse eyelids or accessories across multiple characters, consider storing them as separate textures, atlases, sheets, or geometry. This reduces the number of unique EyeCover textures required, though this is less of a concern if each character has its own set.

### Recommended Practices: Dilation, Alpha Channels, and Image Editors

Some vector and image editors (e.g., Toon Boom Harmony, Illustrator, Photoshop) save alpha channels undilated, which may cause issues in games. Compressing or mipmapping these textures can introduce unwanted artifacts, such as tiny white seams near the texture edges where alpha is close to zero.

#### Problem
- These white seams become visible in the eye shader due to the way textures are handled in games, not a limitation of the FaceToons shader itself.
- While the shader provides an alpha cutoff property to mitigate the issue, it can result in jagged edges or pixelation.

#### Solution
- To prevent this, allow the texture color to dilate (expand) into fully transparent areas. This eliminates white outlines and ensures smooth transitions between iris, emblem, and cover layers.
- Tools like Substance Painter perform this dilation automatically. However, some programs do not. The solution varies by software, but tools are available to mass-dilate textures automatically.

### To-Do
- Add detailed guides and workflows for working with alpha channels and solving these issues across different programs.