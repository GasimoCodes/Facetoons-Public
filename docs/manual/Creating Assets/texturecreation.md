# Authoring Textures

The standard FaceToon eye rig consists of three main layers:

1. **Iris (Inner Eye)**:  
   The iris is the inner part of the eye. It can be as simple as a center dot with transparency (in which case, the background uses a solid color defined in the shader) or a full eye (in which case, the background uses the color from the texture).

2. **Emblem (Eye Surroundings)**:  
   This layer contains the skin and other features surrounding the eye. It overlays the iris and should leave transparent areas where the eye (color and iris) needs to remain visible.

3. **Cover (Eyelids & Accessories)**:  
   The cover layer is rendered on top of everything. It is primarily used for eyelids and accessories (like glasses), ensuring they stay visible above the eyes at all times.  
   
   **Reusability**: If you plan to reuse eyelids or accessories across multiple characters, consider storing them as separate textures, atlases, sheets, or geometry. This reduces the number of unique EyeCover textures required, though this is less of a concern if each character has its own set.

![Diagram](../../images/DiagramLayering.png)

### Recommended Practices: Dilation / edge padding

Some vector and image editors (e.g., Toon Boom Harmony, Illustrator, Photoshop) save alpha channels undilated. Compressing or mipmapping these textures can introduce unwanted (often white or black) seams between layers. This a common issue in videogames, since textures need to be compressed/aliased/mipmapped which leads to precision loss on the alpha channel, causing seams. 

![Texture Padding](../../images/DiagramPadding.png)

#### Solution
- To prevent this, allow the texture color to dilate (expand) into transparent areas. This eliminates seans and ensures smooth transitions between iris, emblem, and cover layers.
- Its not practical to create dillation manually as its likely you are going create new textures or author existing ones anytime in production. Most of major image editing applications (photoshop, photopea, krita, gimp etc.) have scripts which can do this for you automatically.
